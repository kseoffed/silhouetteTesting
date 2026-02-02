using System.Linq;
using UnityEngine;

/// <summary>
/// 방법 C: 하이브리드 (LOD + Shader)
/// - LOD로 기본 전환
/// - Shader로 실루엣 명암 조절
/// - 최적의 성능과 품질
/// </summary>
[RequireComponent(typeof(LODGroup))]
public class SilhouetteMethodC_Hybrid : MonoBehaviour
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
    [Tooltip("7청크 거리에서의 최소 불투명도")]
    public float minAlpha = 0.1f;
    
    [Range(0f, 1f)]
    [Tooltip("5청크 거리에서의 최대 불투명도")]
    public float maxAlpha = 0.8f;
    
    [Header("LOD Settings")]
    [Tooltip("CrossFade 사용")]
    public bool useCrossFade = true;
    
    [Header("Performance")]
    [Tooltip("알파 업데이트 주기 (초)")]
    public float updateInterval = 0.05f;
    
    private LODGroup lodGroup;
    private Renderer[] originalRenderers;
    private GameObject silhouetteClone;
    private Renderer[] silhouetteRenderers;
    private MaterialPropertyBlock propertyBlock;
    private Transform cameraTransform;
    private float lastUpdateTime;
    
    private static readonly int AlphaProperty = Shader.PropertyToID("_Alpha");
    private static readonly int ColorProperty = Shader.PropertyToID("_SilhouetteColor");
    
    void Start()
    {
        SetupLOD();
        
        propertyBlock = new MaterialPropertyBlock();
        
        Camera mainCam = Camera.main;
        if (mainCam != null)
        {
            cameraTransform = mainCam.transform;
        }
    }
    
    void Update()
    {
        // 실루엣 알파값 실시간 업데이트
        if (Time.time - lastUpdateTime > updateInterval)
        {
            UpdateSilhouetteAlpha();
            lastUpdateTime = Time.time;
        }
    }
    
    [ContextMenu("Setup LOD")]
    public void SetupLOD()
    {
        lodGroup = GetComponent<LODGroup>();
        originalRenderers = GetComponentsInChildren<Renderer>(true)
            .Where(r => !r.name.Contains("Silhouette")).ToArray();
        
        if (originalRenderers.Length == 0)
        {
            Debug.LogError("No renderers found!");
            return;
        }
        
        // 기존 클론 삭제
        if (silhouetteClone != null)
        {
            if (Application.isPlaying)
                Destroy(silhouetteClone);
            else
                DestroyImmediate(silhouetteClone);
        }
        
        // 실루엣 머티리얼 생성
        if (silhouetteMaterial == null)
        {
            silhouetteMaterial = new Material(Shader.Find("Custom/SilhouetteShader"));
            if (silhouetteMaterial != null)
            {
                silhouetteMaterial.SetColor(ColorProperty, silhouetteColor);
                silhouetteMaterial.SetFloat(AlphaProperty, maxAlpha);
            }
        }
        
        // 실루엣 클론 생성
        silhouetteClone = CreateSilhouetteClone();
        silhouetteRenderers = silhouetteClone.GetComponentsInChildren<Renderer>();
        
        // LOD 설정
        ConfigureLODs();
        
        Debug.Log($"Hybrid LOD Setup complete for {gameObject.name}");
    }
    
    GameObject CreateSilhouetteClone()
    {
        GameObject clone = new GameObject("Silhouette_Hybrid");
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
                rendererObj.transform.localPosition = renderer.transform.localPosition;
                rendererObj.transform.localRotation = renderer.transform.localRotation;
                rendererObj.transform.localScale = renderer.transform.localScale;
                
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
                rendererObj.transform.localPosition = renderer.transform.localPosition;
                rendererObj.transform.localRotation = renderer.transform.localRotation;
                rendererObj.transform.localScale = renderer.transform.localScale;
                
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
        if (silhouetteClone == null) return;
        
        LOD[] lods = new LOD[3];
        
        // LOD 0: 원본 (5청크 이내)
        lods[0] = new LOD(0.6f, originalRenderers);
        
        // LOD 1: 실루엣 + 거리 기반 알파 (5~7청크)
        lods[1] = new LOD(0.3f, silhouetteRenderers);
        
        // LOD 2: 비활성화 (7청크 이상)
        lods[2] = new LOD(0.01f, new Renderer[0]);
        
        lodGroup.SetLODs(lods);
        lodGroup.RecalculateBounds();
        
        lodGroup.fadeMode = useCrossFade ? LODFadeMode.CrossFade : LODFadeMode.None;
        lodGroup.animateCrossFading = useCrossFade;
    }
    
    void UpdateSilhouetteAlpha()
    {
        if (cameraTransform == null || silhouetteRenderers == null) return;
        
        float distance = Vector3.Distance(transform.position, cameraTransform.position);
        
        // 실루엣 영역에 있을 때만 알파 조정
        if (distance > visibleDistance && distance < silhouetteDistance)
        {
            float alpha = CalculateAlpha(distance);
            
            // MaterialPropertyBlock으로 개별 알파 설정
            foreach (var renderer in silhouetteRenderers)
            {
                if (renderer != null && renderer.enabled)
                {
                    renderer.GetPropertyBlock(propertyBlock);
                    propertyBlock.SetFloat(AlphaProperty, alpha);
                    propertyBlock.SetColor(ColorProperty, silhouetteColor);
                    renderer.SetPropertyBlock(propertyBlock);
                }
            }
        }
    }
    
    float CalculateAlpha(float distance)
    {
        // 5청크 ~ 7청크 사이 정규화
        float t = (distance - visibleDistance) / (silhouetteDistance - visibleDistance);
        t = Mathf.Clamp01(t);
        
        // 부드러운 커브
        t = Mathf.SmoothStep(0f, 1f, t);
        
        // 가까울수록 진함 (maxAlpha -> minAlpha)
        return Mathf.Lerp(maxAlpha, minAlpha, t);
    }
    
    void OnValidate()
    {
        if (Application.isPlaying)
        {
            // 실시간 설정 업데이트
            if (silhouetteMaterial != null)
            {
                silhouetteMaterial.SetColor(ColorProperty, silhouetteColor);
            }
            
            if (lodGroup != null)
            {
                lodGroup.fadeMode = useCrossFade ? LODFadeMode.CrossFade : LODFadeMode.None;
                lodGroup.animateCrossFading = useCrossFade;
            }
            
            UpdateSilhouetteAlpha();
        }
    }
    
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
        float alpha = 0f;

        if (lodGroup != null)
        {
            // activeLOD 프로퍼티가 없으므로, 카메라 거리로 LOD 인덱스 추정
            int activeLOD = -1;
            var lods = lodGroup.GetLODs();
            // 상대적 높이 계산 직접 구현
            float distanceToCamera = Vector3.Distance(mainCam.transform.position, transform.position);
            float relativeHeight = mainCam.pixelHeight / (2.0f * distanceToCamera * Mathf.Tan(0.5f * mainCam.fieldOfView * Mathf.Deg2Rad));
            for (int i = 0; i < lods.Length; i++)
            {
                if (relativeHeight >= lods[i].screenRelativeTransitionHeight)
                {
                    activeLOD = i;
                    break;
                }
            }
            lodLevel = activeLOD >= 0 ? $"LOD {activeLOD}" : "Culled";

            if (activeLOD == 1)
            {
                alpha = CalculateAlpha(distance);
            }
        }

        UnityEditor.Handles.Label(transform.position + Vector3.up * 10f, 
            $"Method C\nDist: {distance:F1}\n{lodLevel}\nAlpha: {alpha:F2}");
#endif
    }
}

// LINQ 사용을 위한 확장
static class RendererExtensions
{
    public static T[] Where<T>(this T[] array, System.Func<T, bool> predicate)
    {
        System.Collections.Generic.List<T> result = new System.Collections.Generic.List<T>();
        foreach (T item in array)
        {
            if (predicate(item))
            {
                result.Add(item);
            }
        }
        return result.ToArray();
    }
}
