using UnityEngine;

/// <summary>
/// Unity 6용 간단한 카메라 컨트롤러
/// 구 Input System 사용 (호환성)
/// </summary>
public class SimpleCameraController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 50f;
    public float fastSpeed = 150f;
    public float slowSpeed = 15f;
    
    [Header("Look")]
    public float lookSpeed = 2f;
    public float lookXLimit = 80f;
    
    [Header("Teleport Points")]
    public Transform[] teleportPoints;
    
    private float rotationX = 0f;
    private float rotationY = 0f;
    private bool cursorLocked = true;
    private bool inputAvailable = true;

    [Header("Deubg")]
    public GameObject objectInRuntime = null;
    public float distance = 0;
    
    void Start()
    {
        CheckInputSystem();
        
        if (inputAvailable)
        {
            LockCursor();
        }
    }
    
    void CheckInputSystem()
    {
        try
        {
            bool test = Input.GetKey(KeyCode.A);
            inputAvailable = true;
        }
        catch (System.InvalidOperationException)
        {
            inputAvailable = false;
            Debug.LogError("Old Input System not available! Change Player Settings > Active Input Handling to 'Both'");
        }
    }
    
    void Update()
    {
        if (!inputAvailable) return;
        
        try
        {
            HandleMovement();
            HandleLook();
            HandleTeleport();
            HandleCursor();
        }
        catch (System.InvalidOperationException)
        {
            inputAvailable = false;
        }

        if(objectInRuntime != null)
        {
            distance = Vector3.Distance(objectInRuntime.transform.position, transform.position);
        }
    }
    
    void HandleMovement()
    {
        float speed = moveSpeed;
        
        if (Input.GetKey(KeyCode.LeftShift))
            speed = fastSpeed;
        else if (Input.GetKey(KeyCode.LeftControl))
            speed = slowSpeed;
        
        Vector3 forward = transform.forward;
        Vector3 right = transform.right;
        
        float moveX = Input.GetAxis("Vertical") * speed * Time.deltaTime;
        float moveZ = Input.GetAxis("Horizontal") * speed * Time.deltaTime;
        
        Vector3 movement = forward * moveX + right * moveZ;
        
        // 상하 이동
        if (Input.GetKey(KeyCode.E))
            movement += Vector3.up * speed * Time.deltaTime;
        if (Input.GetKey(KeyCode.Q))
            movement += Vector3.down * speed * Time.deltaTime;
        
        transform.position += movement;
    }
    
    void HandleLook()
    {
        if (!cursorLocked) return;
        
        float mouseX = Input.GetAxis("Mouse X") * lookSpeed;
        float mouseY = Input.GetAxis("Mouse Y") * lookSpeed;
        
        rotationX -= mouseY;
        rotationX = Mathf.Clamp(rotationX, -lookXLimit, lookXLimit);

        // Y축 (좌우) - 이제 제대로 추적됨!
        rotationY += mouseX;

        transform.localRotation = Quaternion.Euler(rotationX, rotationY, 0);
        transform.rotation *= Quaternion.Euler(0, mouseX, 0);
    }
    
    void HandleTeleport()
    {
        if (teleportPoints == null || teleportPoints.Length == 0)
            return;
        
        // T키로 순차 이동
        if (Input.GetKeyDown(KeyCode.T))
        {
            int nearest = FindNearestTeleportPoint();
            int next = (nearest + 1) % teleportPoints.Length;
            
            if (teleportPoints[next] != null)
            {
                transform.position = teleportPoints[next].position;
                transform.rotation = teleportPoints[next].rotation;
                rotationX = teleportPoints[next].rotation.eulerAngles.x;
            }
        }
        
        // F1~F12로 직접 이동
        for (int i = 0; i < Mathf.Min(teleportPoints.Length, 12); i++)
        {
            if (Input.GetKeyDown(KeyCode.F1 + i))
            {
                if (teleportPoints[i] != null)
                {
                    transform.position = teleportPoints[i].position;
                    transform.rotation = teleportPoints[i].rotation;
                    rotationX = teleportPoints[i].rotation.eulerAngles.x;
                }
            }
        }
    }
    
    int FindNearestTeleportPoint()
    {
        int nearest = 0;
        float minDist = float.MaxValue;
        
        for (int i = 0; i < teleportPoints.Length; i++)
        {
            if (teleportPoints[i] == null) continue;
            
            float dist = Vector3.Distance(transform.position, teleportPoints[i].position);
            if (dist < minDist)
            {
                minDist = dist;
                nearest = i;
            }
        }
        
        return nearest;
    }
    
    void HandleCursor()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            cursorLocked = !cursorLocked;
            
            if (cursorLocked)
                LockCursor();
            else
                UnlockCursor();
        }
    }
    
    void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    
    void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
    
    void OnGUI()
    {
        if (!inputAvailable)
        {
            GUIStyle errorStyle = new GUIStyle();
            errorStyle.fontSize = 18;
            errorStyle.normal.textColor = Color.red;
            
            GUI.Label(new Rect(10, 10, 800, 100),
                "⚠ Input System Error!\n" +
                "Edit > Project Settings > Player > Active Input Handling > 'Both'",
                errorStyle);
        }
    }
}
