using UnityEngine;

/// <summary>
/// LOD를 화면 크기가 아닌 거리 기반으로 작동하게 하는 헬퍼
/// Method B/C 오브젝트에 추가로 붙이세요
/// </summary>
[RequireComponent(typeof(LODGroup))]
public class DistanceBasedLOD : MonoBehaviour
{
    [Header("Distance Settings")]
    [Tooltip("5청크 = 500 - 원본이 보이는 거리")]
    public float visibleDistance = 500f;
    
    [Tooltip("7청크 = 700 - 실루엣이 시작되는 거리")]
    public float silhouetteDistance = 700f;
    
    [Tooltip("안보이는 거리")]
    public float cullDistance = 1000f;
    
    [Header("Auto Update")]
    [Tooltip("매 프레임 거리 체크 (성능 주의)")]
    public bool updateEveryFrame = false;
    
    [Tooltip("업데이트 주기 (초)")]
    public float updateInterval = 0.1f;
    
    private LODGroup lodGroup;
    private Transform cameraTransform;
    private float lastUpdateTime;
    
    void Start()
    {
        lodGroup = GetComponent<LODGroup>();
        Camera mainCam = Camera.main;
        if (mainCam != null)
        {
            cameraTransform = mainCam.transform;
        }
        
        UpdateLODByDistance();
    }
    
    void Update()
    {
        if (!updateEveryFrame && Time.time - lastUpdateTime < updateInterval)
            return;
        
        UpdateLODByDistance();
        lastUpdateTime = Time.time;
    }
    
    void UpdateLODByDistance()
    {
        if (cameraTransform == null || lodGroup == null) return;
        
        float distance = Vector3.Distance(transform.position, cameraTransform.position);
        
        // 거리에 따라 강제로 LOD 레벨 설정
        if (distance < visibleDistance)
        {
            // LOD 0: 원본
            lodGroup.ForceLOD(0);
        }
        else if (distance < silhouetteDistance)
        {
            // LOD 1: 실루엣
            lodGroup.ForceLOD(1);
        }
        else if (distance < cullDistance)
        {
            // LOD 2: 비활성화
            lodGroup.ForceLOD(2);
        }
        else
        {
            // 완전히 컬링
            lodGroup.ForceLOD(-1);
        }
    }
    
    void OnDrawGizmosSelected()
    {
        // 거리 시각화
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, visibleDistance);
        
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, silhouetteDistance);
        
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, cullDistance);
    }
}
