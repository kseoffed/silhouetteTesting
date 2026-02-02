using UnityEngine;

/// <summary>
/// 세 가지 실루엣 방법을 테스트하기 위한 오브젝트 생성기
/// </summary>
public class SilhouetteTestSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    public GameObject prefab;
    public int objectCount = 30;
    public float spawnRadius = 1000f;
    public float minDistance = 100f;
    
    [Header("Spawn Layout")]
    public bool useGrid = false;
    public int gridSize = 10;
    public float gridSpacing = 100f;
    
    [Header("Method Selection")]
    public SpawnMethod spawnMethod = SpawnMethod.MethodA;
    
    [Header("Silhouette Material")]
    [Tooltip("실루엣 셰이더 머티리얼 (Custom/SilhouetteShader)")]
    public Material silhouetteMaterial;
    
    public enum SpawnMethod
    {
        MethodA,  // Shader 기반
        MethodB,  // LOD 기반
        MethodC   // Hybrid
    }
    
    [ContextMenu("Spawn Objects")]
    public void SpawnObjects()
    {
        ClearChildren();
        
        if (prefab == null)
        {
            Debug.LogError("Prefab is not assigned!");
            return;
        }
        
        if (useGrid)
        {
            SpawnGrid();
        }
        else
        {
            SpawnRandom();
        }
        
        Debug.Log($"Spawned {objectCount} objects using {spawnMethod}");
    }
    
    void SpawnRandom()
    {
        Camera mainCam = Camera.main;
        Vector3 centerPos = mainCam != null ? mainCam.transform.position : Vector3.zero;
        
        for (int i = 0; i < objectCount; i++)
        {
            Vector3 randomPos;
            int attempts = 0;
            
            do
            {
                randomPos = centerPos + Random.insideUnitSphere * spawnRadius;
                randomPos.y = 0;
                attempts++;
                
                if (attempts > 100) break;
            }
            while (Vector3.Distance(randomPos, centerPos) < minDistance);
            
            Quaternion randomRot = Quaternion.Euler(0, Random.Range(0f, 360f), 0);
            
            GameObject obj = Instantiate(prefab, randomPos, randomRot, transform);
            obj.name = $"{spawnMethod}_Object_{i}";
            
            SetupMethod(obj);
        }
    }
    
    void SpawnGrid()
    {
        Camera mainCam = Camera.main;
        Vector3 centerPos = mainCam != null ? mainCam.transform.position : Vector3.zero;
        
        int halfGrid = gridSize / 2;
        int spawnedCount = 0;
        
        for (int x = -halfGrid; x < halfGrid && spawnedCount < objectCount; x++)
        {
            for (int z = -halfGrid; z < halfGrid && spawnedCount < objectCount; z++)
            {
                Vector3 gridPos = centerPos + new Vector3(x * gridSpacing, 0, z * gridSpacing);
                
                if (Vector3.Distance(gridPos, centerPos) < minDistance)
                    continue;
                
                GameObject obj = Instantiate(prefab, gridPos, Quaternion.identity, transform);
                obj.name = $"{spawnMethod}_Object_{x}_{z}";
                
                SetupMethod(obj);
                spawnedCount++;
            }
        }
    }
    
    void SetupMethod(GameObject obj)
    {
        // 실루엣 머티리얼 확인
        if (silhouetteMaterial == null)
        {
            silhouetteMaterial = new Material(Shader.Find("Custom/SilhouetteShader"));
            if (silhouetteMaterial == null)
            {
                Debug.LogWarning("SilhouetteShader not found! Using default material.");
            }
        }
        
        switch (spawnMethod)
        {
            case SpawnMethod.MethodA:
                SetupMethodA(obj);
                break;
                
            case SpawnMethod.MethodB:
                SetupMethodB(obj);
                break;
                
            case SpawnMethod.MethodC:
                SetupMethodC(obj);
                break;
        }
    }
    
    void SetupMethodA(GameObject obj)
    {
        // Method A: Shader 기반
        var component = obj.GetComponent<SilhouetteMethodA_Shader>();
        if (component == null)
        {
            component = obj.AddComponent<SilhouetteMethodA_Shader>();
        }
        
        component.visibleDistance = 500f;
        component.silhouetteDistance = 700f;
        component.silhouetteMaterial = silhouetteMaterial;
        component.minAlpha = 0.1f;
        component.maxAlpha = 0.8f;
    }
    
    void SetupMethodB(GameObject obj)
    {
        // Method B: LOD 기반
        var lodGroup = obj.GetComponent<LODGroup>();
        if (lodGroup == null)
        {
            lodGroup = obj.AddComponent<LODGroup>();
        }
        
        var component = obj.GetComponent<SilhouetteMethodB_LOD>();
        if (component == null)
        {
            component = obj.AddComponent<SilhouetteMethodB_LOD>();
        }
        
        component.visibleDistance = 500f;
        component.silhouetteDistance = 700f;
        component.silhouetteMaterial = silhouetteMaterial;
        component.silhouetteAlpha = 0.5f;
        
        // LOD 자동 설정
        component.SetupLOD();
    }
    
    void SetupMethodC(GameObject obj)
    {
        // Method C: Hybrid
        var lodGroup = obj.GetComponent<LODGroup>();
        if (lodGroup == null)
        {
            lodGroup = obj.AddComponent<LODGroup>();
        }
        
        var component = obj.GetComponent<SilhouetteMethodC_Hybrid>();
        if (component == null)
        {
            component = obj.AddComponent<SilhouetteMethodC_Hybrid>();
        }
        
        component.visibleDistance = 500f;
        component.silhouetteDistance = 700f;
        component.silhouetteMaterial = silhouetteMaterial;
        component.minAlpha = 0.1f;
        component.maxAlpha = 0.8f;
        
        // LOD 자동 설정
        component.SetupLOD();
    }
    
    [ContextMenu("Clear All Objects")]
    public void ClearChildren()
    {
        while (transform.childCount > 0)
        {
            DestroyImmediate(transform.GetChild(0).gameObject);
        }
    }
    
    void OnDrawGizmosSelected()
    {
        Camera mainCam = Camera.main;
        Vector3 centerPos = mainCam != null ? mainCam.transform.position : transform.position;
        
        // 최소 거리
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(centerPos, minDistance);
        
        // 최대 거리
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(centerPos, spawnRadius);
        
        // 5청크 (완전히 보이는 거리)
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(centerPos, 500f);
        
        // 7청크 (실루엣 시작)
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(centerPos, 700f);
    }
}
