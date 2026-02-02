using UnityEngine;

/// <summary>
/// 방법 A: Shader 기반 실루엣
/// - 거리에 따라 머티리얼을 교체
/// - 5청크 이내: 원본 머티리얼
/// - 5~7청크: 실루엣 머티리얼 + 알파 조정
/// - 7청크 이상: 렌더러 비활성화
/// </summary>
[RequireComponent(typeof(Renderer))]
public class SilhouetteMethodA_Shader : MonoBehaviour
{
    [Header("Distance Settings")]
    [Tooltip("5청크 = 500 거리 - 완전히 보이는 거리")]
    public float visibleDistance = 500f;
    
    [Tooltip("7청크 = 700 거리 - 실루엣이 시작되는 거리")]
    public float silhouetteDistance = 700f;
    
    [Header("Silhouette Settings")]
    [Tooltip("실루엣 머티리얼 (검은색 단색 셰이더)")]
    public Material silhouetteMaterial;
    
    [Tooltip("실루엣 색상")]
    public Color silhouetteColor = new Color(0.1f, 0.1f, 0.1f, 1f);
    
    [Range(0f, 1f)]
    [Tooltip("7청크 거리에서의 최소 불투명도")]
    public float minAlpha = 0.1f;
    
    [Range(0f, 1f)]
    [Tooltip("5청크 거리에서의 최대 실루엣 불투명도")]
    public float maxAlpha = 0.8f;
    
    [Header("Transition Settings")]
    [Tooltip("부드러운 전환 사용")]
    public bool useSmoothTransition = true;
    
    [Tooltip("전환 시간 (초)")]
    public float transitionDuration = 0.5f;
    
    [Header("Performance")]
    [Tooltip("거리 체크 주기 (초)")]
    public float updateInterval = 0.1f;
    
    [Tooltip("7청크 이상에서 렌더러 비활성화")]
    public bool disableWhenTooFar = true;
    
    private Renderer[] renderers;
    private Material[][] originalMaterials; // 원본 머티리얼 저장
    private Transform cameraTransform;
    private float lastUpdateTime;
    
    private enum RenderState { Original, Silhouette, Disabled }
    private RenderState currentState = RenderState.Original;
    
    private float transitionProgress = 0f;
    private RenderState targetState = RenderState.Original;
    
    private static readonly int AlphaProperty = Shader.PropertyToID("_Alpha");
    private static readonly int ColorProperty = Shader.PropertyToID("_SilhouetteColor");
    
    void Start()
    {
        InitializeRenderers();
        
        Camera mainCam = Camera.main;
        if (mainCam != null)
        {
            cameraTransform = mainCam.transform;
        }
        
        UpdateVisibility();
    }
    
    void InitializeRenderers()
    {
        renderers = GetComponentsInChildren<Renderer>();
        originalMaterials = new Material[renderers.Length][];
        
        for (int i = 0; i < renderers.Length; i++)
        {
            originalMaterials[i] = renderers[i].sharedMaterials;
        }
        
        // 실루엣 머티리얼이 없으면 생성
        if (silhouetteMaterial == null)
        {
            silhouetteMaterial = new Material(Shader.Find("Custom/SilhouetteShader"));
            if (silhouetteMaterial == null)
            {
                Debug.LogError("SilhouetteShader not found! Please import the shader file.");
            }
        }
    }
    
    void Update()
    {
        if (Time.time - lastUpdateTime > updateInterval)
        {
            UpdateVisibility();
            lastUpdateTime = Time.time;
        }
        
        // 부드러운 전환 처리
        if (useSmoothTransition && currentState != targetState)
        {
            transitionProgress += Time.deltaTime / transitionDuration;
            
            if (transitionProgress >= 1f)
            {
                ApplyState(targetState);
                currentState = targetState;
                transitionProgress = 0f;
            }
        }
    }
    
    void UpdateVisibility()
    {
        if (cameraTransform == null) return;
        
        float distance = Vector3.Distance(transform.position, cameraTransform.position);
        
        // 상태 결정
        RenderState newState;
        
        if (distance > silhouetteDistance && disableWhenTooFar)
        {
            newState = RenderState.Disabled;
        }
        else if (distance > visibleDistance)
        {
            newState = RenderState.Silhouette;
            
            // 실루엣 알파값 계산
            float alpha = CalculateSilhouetteAlpha(distance);
            UpdateSilhouetteAlpha(alpha);
        }
        else
        {
            newState = RenderState.Original;
        }
        
        // 상태 변경
        if (useSmoothTransition)
        {
            if (newState != targetState)
            {
                targetState = newState;
                transitionProgress = 0f;
            }
        }
        else
        {
            if (newState != currentState)
            {
                ApplyState(newState);
                currentState = newState;
            }
        }
    }
    
    float CalculateSilhouetteAlpha(float distance)
    {
        // 5청크(500) ~ 7청크(700) 사이에서 알파값 계산
        float t = (distance - visibleDistance) / (silhouetteDistance - visibleDistance);
        t = Mathf.Clamp01(t);
        
        // 부드러운 커브
        t = Mathf.SmoothStep(0f, 1f, t);
        
        // maxAlpha에서 minAlpha로 변화 (가까울수록 진함)
        return Mathf.Lerp(maxAlpha, minAlpha, t);
    }
    
    void UpdateSilhouetteAlpha(float alpha)
    {
        if (silhouetteMaterial != null)
        {
            silhouetteMaterial.SetFloat(AlphaProperty, alpha);
            silhouetteMaterial.SetColor(ColorProperty, silhouetteColor);
        }
    }
    
    void ApplyState(RenderState state)
    {
        switch (state)
        {
            case RenderState.Original:
                SetOriginalMaterials();
                SetRenderersEnabled(true);
                break;
                
            case RenderState.Silhouette:
                SetSilhouetteMaterials();
                SetRenderersEnabled(true);
                break;
                
            case RenderState.Disabled:
                SetRenderersEnabled(false);
                break;
        }
    }
    
    void SetOriginalMaterials()
    {
        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] != null)
            {
                renderers[i].sharedMaterials = originalMaterials[i];
            }
        }
    }
    
    void SetSilhouetteMaterials()
    {
        if (silhouetteMaterial == null) return;
        
        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] != null)
            {
                Material[] silhouetteMats = new Material[originalMaterials[i].Length];
                for (int j = 0; j < silhouetteMats.Length; j++)
                {
                    silhouetteMats[j] = silhouetteMaterial;
                }
                renderers[i].sharedMaterials = silhouetteMats;
            }
        }
    }
    
    void SetRenderersEnabled(bool enabled)
    {
        foreach (var renderer in renderers)
        {
            if (renderer != null)
            {
                renderer.enabled = enabled;
            }
        }
    }
    
    void OnDrawGizmosSelected()
    {
        if (cameraTransform == null)
        {
            Camera mainCam = Camera.main;
            if (mainCam != null)
            {
                cameraTransform = mainCam.transform;
            }
        }
        
        if (cameraTransform == null) return;
        
        float distance = Vector3.Distance(transform.position, cameraTransform.position);
        
        // 상태에 따른 색상
        if (distance <= visibleDistance)
        {
            Gizmos.color = Color.green; // 원본
        }
        else if (distance < silhouetteDistance)
        {
            Gizmos.color = Color.yellow; // 실루엣
        }
        else
        {
            Gizmos.color = Color.red; // 비활성화
        }
        
        Gizmos.DrawWireSphere(transform.position, 5f);
        
        #if UNITY_EDITOR
        UnityEditor.Handles.Label(transform.position + Vector3.up * 10f, 
            $"Method A\nDist: {distance:F1}\nState: {currentState}");
        #endif
    }
}
