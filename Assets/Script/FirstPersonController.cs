using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class FirstPersonController : MonoBehaviour
{
    [Header("移动设置")]
    public float walkSpeed = 5f;
    public float sprintSpeed = 10f;
    public float jumpHeight = 2f;
    public float gravity = -9.81f;
    
    [Header("视角设置")]
    public float mouseSensitivity = 2f;
    public float maxLookAngle = 80f;
    public Camera playerCamera;
    
    [Header("鼠标设置")]
    public bool showMouseCursor = true; // 游戏场景中鼠标一直显示
    
    // 私有变量
    private CharacterController controller;
    private Vector3 velocity;
    private float rotationX = 0;
    private bool isGrounded;
    
    void Start()
    {
        // 获取组件
        controller = GetComponent<CharacterController>();
        
        if (playerCamera == null)
            playerCamera = GetComponentInChildren<Camera>();
        
        // 🖱️ 设置鼠标：游戏场景中鼠标一直显示
        Cursor.lockState = CursorLockMode.None; // 不锁定鼠标
        Cursor.visible = showMouseCursor;       // 显示鼠标
    }
    
    void Update()
    {
        // 检查鼠标是否显示，如果是才允许视角旋转
        if (Cursor.visible)
        {
            HandleMouseLook();  // 处理视角旋转
            HandleMovement();   // 处理移动
            HandleJump();       // 处理跳跃
            ApplyGravity();     // 应用重力
        }
    }
    
    void HandleMouseLook()
    {
        // 获取鼠标输入
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;
        
        // 水平旋转（身体）
        transform.Rotate(Vector3.up * mouseX);
        
        // 垂直旋转（相机）
        rotationX -= mouseY;
        rotationX = Mathf.Clamp(rotationX, -maxLookAngle, maxLookAngle);
        playerCamera.transform.localRotation = Quaternion.Euler(rotationX, 0, 0);
    }
    
    void HandleMovement()
    {
        // 检查是否在地面
        isGrounded = controller.isGrounded;
        
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f; // 轻微向下力
        }
        
        // 获取键盘输入
        float horizontal = Input.GetAxis("Horizontal"); // A/D
        float vertical = Input.GetAxis("Vertical");     // W/S
        
        // 计算移动方向（相对相机的方向）
        Vector3 moveDirection = transform.right * horizontal + transform.forward * vertical;
        moveDirection.Normalize();
        
        // 判断是否冲刺
        float currentSpeed = Input.GetKey(KeyCode.LeftShift) ? sprintSpeed : walkSpeed;
        
        // 移动
        controller.Move(moveDirection * currentSpeed * Time.deltaTime);
    }
    
    void HandleJump()
    {
        // 空格键跳跃
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
    }
    
    void ApplyGravity()
    {
        // 应用重力
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }
    
    // 调试信息
    void OnGUI()
    {
        // 显示当前状态
        GUI.Label(new Rect(10, 10, 300, 20), $"鼠标状态: {(Cursor.visible ? "显示" : "隐藏")}");
        GUI.Label(new Rect(10, 30, 300, 20), $"移动速度: {controller.velocity.magnitude:F2}");
        GUI.Label(new Rect(10, 50, 300, 20), $"在地面: {isGrounded}");
        GUI.Label(new Rect(10, 70, 400, 20), "提示：鼠标一直显示，可以点击UI按钮");
    }
}