using UnityEditor;
using UnityEngine;

/// <summary>
/// 방법 B: LOD 기반 실루엣
/// - Unity LODGroup을 사용한 자동 전환
/// - LOD 0: 원본 (5청크 이내)
/// - LOD 1: 실루엣 (5~7청크)
/// - LOD 2: 비활성화 (7청크 이상)
/// </summary>
[RequireComponent(typeof(LODGroup))]
public class SilhouetteMethodB_LOD : MonoBehaviour
{
    [Header("Distance Settings")]
    public float visibleDistance = 500f;
    public float silhouetteDistance = 700f;
    
    [Header("Silhouette Settings")]
    [Tooltip("실루엣 머티리얼")]
    public Material silhouetteMaterial;
    
    [Tooltip("실루엣 색상")]
    public Color silhouetteColor = new Color(0.1f, 0.1f, 0.1f, 1f);
    
    [Range(0f, 1f)]
    public float silhouetteAlpha = 0.5f;
    
    [Header("LOD Settings")]
    [Tooltip("CrossFade 사용 (부드러운 전환)")]
    public bool useCrossFade = true;
    
    private LODGroup lodGroup;
    private Renderer[] originalRenderers;
    private GameObject silhouetteClone;
    
    void Start()
    {
        SetupLOD();
    }
    
    [ContextMenu("Setup LOD")]
    public void SetupLOD()
    {
        lodGroup = GetComponent<LODGroup>();
        originalRenderers = GetComponentsInChildren<Renderer>(true);
        
        if (originalRenderers.Length == 0)
        {
            Debug.LogError("No renderers found!");
            return;
        }
        
        // 기존 실루엣 클론 삭제
        if (silhouetteClone != null)
        {
            if (Application.isPlaying)
                Destroy(silhouetteClone);
            else
                DestroyImmediate(silhouetteClone);
        }
        
        // 실루엣 머티리얼 생성 또는 확인
        if (silhouetteMaterial == null)
        {
            silhouetteMaterial = new Material(Shader.Find("Custom/SilhouetteShader"));
            if (silhouetteMaterial != null)
            {
                silhouetteMaterial.SetColor("_SilhouetteColor", silhouetteColor);
                silhouetteMaterial.SetFloat("_Alpha", silhouetteAlpha);
            }
        }
        
        // 실루엣 클론 생성
        silhouetteClone = CreateSilhouetteClone();
        
        // LOD 설정
        ConfigureLODs();
        
        Debug.Log($"LOD Setup complete for {gameObject.name}");
    }
    
    GameObject CreateSilhouetteClone()
    {
        GameObject clone = new GameObject("Silhouette_LOD1");
        clone.transform.SetParent(transform);
        clone.transform.localPosition = Vector3.zero;
        clone.transform.localRotation = Quaternion.identity;
        clone.transform.localScale = Vector3.one;
        
        foreach (Renderer renderer in originalRenderers)
        {
            if (renderer is MeshRenderer)
            {
                MeshFilter originalMeshFilter = renderer.GetComponent<MeshFilter>();
                if (originalMeshFilter == null) continue;
                
                GameObject rendererObj = new GameObject(renderer.name + "_Silhouette");
                rendererObj.transform.SetParent(clone.transform);
                rendererObj.transform.localPosition = Vector3.zero;
                rendererObj.transform.localRotation = Quaternion.identity;
                rendererObj.transform.localScale = Vector3.one;
                
                MeshFilter meshFilter = rendererObj.AddComponent<MeshFilter>();
                meshFilter.sharedMesh = originalMeshFilter.sharedMesh;
                
                MeshRenderer meshRenderer = rendererObj.AddComponent<MeshRenderer>();
                meshRenderer.sharedMaterial = silhouetteMaterial;
            }
            else if (renderer is SkinnedMeshRenderer)
            {
                SkinnedMeshRenderer originalSkinned = renderer as SkinnedMeshRenderer;
                
                GameObject rendererObj = new GameObject(renderer.name + "_Silhouette");
                rendererObj.transform.SetParent(clone.transform);
                rendererObj.transform.localPosition = Vector3.zero;
                rendererObj.transform.localRotation = Quaternion.identity;
                rendererObj.transform.localScale = Vector3.one;
                
                SkinnedMeshRenderer skinnedRenderer = rendererObj.AddComponent<SkinnedMeshRenderer>();
                skinnedRenderer.sharedMesh = originalSkinned.sharedMesh;
                skinnedRenderer.bones = originalSkinned.bones;
                skinnedRenderer.rootBone = originalSkinned.rootBone;
                skinnedRenderer.sharedMaterial = silhouetteMaterial;
            }
        }
        
        return clone;
    }
    
    void ConfigureLODs()
    {
        if (silhouetteClone == null)
        {
            Debug.LogError("Silhouette clone is null!");
            return;
        }
        
        Renderer[] silhouetteRenderers = silhouetteClone.GetComponentsInChildren<Renderer>();
        
        LOD[] lods = new LOD[3];
        
        // LOD 0: 원본 (가까움 - 5청크 이내)
        lods[0] = new LOD(0.6f, originalRenderers);
        
        // LOD 1: 실루엣 (중간 - 5~7청크)
        lods[1] = new LOD(0.3f, silhouetteRenderers);
        
        // LOD 2: 비활성화 (멀음 - 7청크 이상)
        lods[2] = new LOD(0.01f, new Renderer[0]);
        
        lodGroup.SetLODs(lods);
        lodGroup.RecalculateBounds();
        
        // CrossFade 설정
        lodGroup.fadeMode = useCrossFade ? LODFadeMode.CrossFade : LODFadeMode.None;
        lodGroup.animateCrossFading = useCrossFade;
        
        Debug.Log($"LOD Levels configured: 0 (0.6) > 1 (0.3) > 2 (0.01)");
    }
    
    void OnValidate()
    {
        if (Application.isPlaying && lodGroup != null)
        {
            // 실시간 업데이트
            if (silhouetteMaterial != null)
            {
                silhouetteMaterial.SetColor("_SilhouetteColor", silhouetteColor);
                silhouetteMaterial.SetFloat("_Alpha", silhouetteAlpha);
            }
            
            // CrossFade 설정 업데이트
            lodGroup.fadeMode = useCrossFade ? LODFadeMode.CrossFade : LODFadeMode.None;
            lodGroup.animateCrossFading = useCrossFade;
        }
    }
    
#if UNITY_EDITOR
    // LODUtility.CalculateRelativeScreenHeight 대체 함수 추가
    private float CalculateRelativeScreenHeight(Camera camera, LODGroup lodGroup)
    {
        if (camera == null || lodGroup == null)
            return 0f;

        // LODGroup의 월드 바운드 계산
        var bounds = new Bounds(lodGroup.transform.position, Vector3.zero);
        foreach (var renderer in lodGroup.GetComponentsInChildren<Renderer>())
        {
            bounds.Encapsulate(renderer.bounds);
        }

        // 카메라에서 바운드까지의 거리
        float distance = Vector3.Distance(camera.transform.position, bounds.center);

        // 카메라의 FOV와 해상도 기준 상대적 화면 높이 계산
        float halfAngle = Mathf.Tan(0.5f * camera.fieldOfView * Mathf.Deg2Rad);
        float screenHeight = 2.0f * halfAngle * distance;
        float relativeHeight = bounds.size.magnitude / screenHeight;

        return relativeHeight;
    }
#endif

    void OnDrawGizmosSelected()
    {
        Camera mainCam = Camera.main;
        if (mainCam == null) return;
        
        float distance = Vector3.Distance(transform.position, mainCam.transform.position);
        
        if (distance <= visibleDistance)
        {
            Gizmos.color = Color.green;
        }
        else if (distance < silhouetteDistance)
        {
            Gizmos.color = Color.yellow;
        }
        else
        {
            Gizmos.color = Color.red;
        }
        
        Gizmos.DrawWireSphere(transform.position, 5f);
        
        #if UNITY_EDITOR
        string lodLevel = "Unknown";
        if (lodGroup != null)
        {
            // 기존 LODUtility.CalculateRelativeScreenHeight 대신 직접 구현한 함수 사용
            float relativeHeight = CalculateRelativeScreenHeight(Camera.main, lodGroup);
            LOD[] lods = lodGroup.GetLODs();
            int activeLOD = -1;
            for (int i = 0; i < lods.Length; i++)
            {
                if (relativeHeight >= lods[i].screenRelativeTransitionHeight)
                {
                    activeLOD = i;
                    break;
                }
            }
            lodLevel = activeLOD >= 0 ? $"LOD {activeLOD}" : "Culled";
        }

        UnityEditor.Handles.Label(transform.position + Vector3.up * 10f, 
            $"Method B\nDist: {distance:F1}\n{lodLevel}");
        #endif
    }
}
