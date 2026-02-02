using UnityEngine;
using UnityEngine.UI;
using TMPro;
/// <summary>
/// 세 가지 실루엣 방법을 비교 테스트하는 매니저
/// - Method A: Shader 기반 (머티리얼 교체)
/// - Method B: LOD 기반
/// - Method C: Hybrid (LOD + Shader 알파)
/// </summary>
public class SilhouetteComparisonManager : MonoBehaviour
{
    [Header("Test Mode")]
    public TestMethod currentMethod = TestMethod.MethodA;
    
    [Header("Test Groups")]
    public GameObject methodA_Group;
    public GameObject methodB_Group;
    public GameObject methodC_Group;
    
    [Header("Shared Distance Settings")]
    [Tooltip("5청크 = 500")]
    public float visibleDistance = 500f;
    
    [Tooltip("7청크 = 700")]
    public float silhouetteDistance = 700f;
    
    [Header("Shared Silhouette Settings")]
    public Color silhouetteColor = new Color(0.1f, 0.1f, 0.1f, 1f);
    
    [Range(0f, 1f)]
    public float minAlpha = 0.1f;
    
    [Range(0f, 1f)]
    public float maxAlpha = 0.8f;
    
    [Header("UI")]
    public TextMeshProUGUI methodText;
    public TextMeshProUGUI fpsText;
    public TextMeshProUGUI infoText;
    
    private float deltaTime;
    
    public enum TestMethod
    {
        MethodA,  // Shader 기반
        MethodB,  // LOD 기반
        MethodC,  // Hybrid
        All       // 모두 표시 (비교용)
    }
    
    void Start()
    {
        SwitchMethod(currentMethod);
        UpdateAllSettings();
    }
    
    void Update()
    {
        HandleInput();
        CalculateFPS();
        UpdateUI();
    }
    
    void HandleInput()
    {
        // 키보드로 방법 전환
        if (Input.GetKeyDown(KeyCode.Alpha1))
            SwitchMethod(TestMethod.MethodA);
        
        if (Input.GetKeyDown(KeyCode.Alpha2))
            SwitchMethod(TestMethod.MethodB);
        
        if (Input.GetKeyDown(KeyCode.Alpha3))
            SwitchMethod(TestMethod.MethodC);
        
        if (Input.GetKeyDown(KeyCode.Alpha4))
            SwitchMethod(TestMethod.All);
        
        // 실시간 설정 업데이트
        if (Input.GetKey(KeyCode.U))
        {
            UpdateAllSettings();
        }
    }
    
    public void SwitchMethod(TestMethod method)
    {
        currentMethod = method;
        
        bool showA = (method == TestMethod.MethodA || method == TestMethod.All);
        bool showB = (method == TestMethod.MethodB || method == TestMethod.All);
        bool showC = (method == TestMethod.MethodC || method == TestMethod.All);
        
        if (methodA_Group != null) methodA_Group.SetActive(showA);
        if (methodB_Group != null) methodB_Group.SetActive(showB);
        if (methodC_Group != null) methodC_Group.SetActive(showC);
        
        Debug.Log($"Switched to {method}");
    }
    
    public void UpdateAllSettings()
    {
        UpdateMethodA();
        UpdateMethodB();
        UpdateMethodC();
        
        Debug.Log("All settings updated");
    }
    
    void UpdateMethodA()
    {
        if (methodA_Group == null) return;
        
        var objects = methodA_Group.GetComponentsInChildren<SilhouetteMethodA_Shader>(true);
        foreach (var obj in objects)
        {
            obj.visibleDistance = visibleDistance;
            obj.silhouetteDistance = silhouetteDistance;
            obj.silhouetteColor = silhouetteColor;
            obj.minAlpha = minAlpha;
            obj.maxAlpha = maxAlpha;
        }
    }
    
    void UpdateMethodB()
    {
        if (methodB_Group == null) return;
        
        var objects = methodB_Group.GetComponentsInChildren<SilhouetteMethodB_LOD>(true);
        foreach (var obj in objects)
        {
            obj.visibleDistance = visibleDistance;
            obj.silhouetteDistance = silhouetteDistance;
            obj.silhouetteColor = silhouetteColor;
            obj.silhouetteAlpha = (minAlpha + maxAlpha) / 2f; // 평균값 사용
        }
    }
    
    void UpdateMethodC()
    {
        if (methodC_Group == null) return;
        
        var objects = methodC_Group.GetComponentsInChildren<SilhouetteMethodC_Hybrid>(true);
        foreach (var obj in objects)
        {
            obj.visibleDistance = visibleDistance;
            obj.silhouetteDistance = silhouetteDistance;
            obj.silhouetteColor = silhouetteColor;
            obj.minAlpha = minAlpha;
            obj.maxAlpha = maxAlpha;
        }
    }
    
    void CalculateFPS()
    {
        deltaTime += (Time.unscaledDeltaTime - deltaTime) * 0.1f;
    }
    
    void UpdateUI()
    {
        if (methodText != null)
        {
            string methodName = currentMethod switch
            {
                TestMethod.MethodA => "Method A: Shader (Material Swap)",
                TestMethod.MethodB => "Method B: LOD",
                TestMethod.MethodC => "Method C: Hybrid (LOD + Shader)",
                TestMethod.All => "All Methods (Comparison)",
                _ => "Unknown"
            };
            
            methodText.text = $"{methodName}\n" +
                            $"1: Method A | 2: Method B | 3: Method C | 4: All\n" +
                            $"U: Update Settings";
        }
        
        if (fpsText != null)
        {
            float fps = 1.0f / deltaTime;
            fpsText.text = $"FPS: {fps:F1}";
        }
        
        if (infoText != null)
        {
            int activeCount = GetActiveObjectCount();
            infoText.text = $"Active Objects: {activeCount}\n" +
                          $"Visible Distance: {visibleDistance}\n" +
                          $"Silhouette Distance: {silhouetteDistance}\n" +
                          $"Alpha Range: {minAlpha:F2} - {maxAlpha:F2}";
        }
    }
    
    int GetActiveObjectCount()
    {
        int count = 0;
        
        if (methodA_Group != null && methodA_Group.activeSelf)
            count += methodA_Group.transform.childCount;
        
        if (methodB_Group != null && methodB_Group.activeSelf)
            count += methodB_Group.transform.childCount;
        
        if (methodC_Group != null && methodC_Group.activeSelf)
            count += methodC_Group.transform.childCount;
        
        return count;
    }
    
    void OnGUI()
    {
        if (methodText == null) // UI가 없으면 간단한 텍스트 표시
        {
            GUIStyle style = new GUIStyle();
            style.fontSize = 16;
            style.normal.textColor = Color.white;
            
            string methodName = currentMethod switch
            {
                TestMethod.MethodA => "Method A (Shader)",
                TestMethod.MethodB => "Method B (LOD)",
                TestMethod.MethodC => "Method C (Hybrid)",
                TestMethod.All => "All Methods",
                _ => "Unknown"
            };
            
            float fps = 1.0f / deltaTime;
            
            string info = $"Current Method: {methodName}\n" +
                        $"FPS: {fps:F1}\n\n" +
                        $"Controls:\n" +
                        $"1 - Method A (Shader)\n" +
                        $"2 - Method B (LOD)\n" +
                        $"3 - Method C (Hybrid)\n" +
                        $"4 - All Methods\n" +
                        $"U - Update Settings\n\n" +
                        $"Settings:\n" +
                        $"Visible: {visibleDistance}m\n" +
                        $"Silhouette: {silhouetteDistance}m\n" +
                        $"Alpha: {minAlpha:F2} - {maxAlpha:F2}";
            
            GUI.Label(new Rect(10, 10, 400, 500), info, style);
        }
    }
}
