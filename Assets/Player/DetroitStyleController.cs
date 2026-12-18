using UnityEngine;
using UnityEngine.InputSystem;
using PlayerControls;

[RequireComponent(typeof(CharacterController))]
public class DetroitStyleController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 3f;
    public float turnSpeed = 150f; 

    [Header("Cinematic Settings")]
    [Tooltip("Если выключено, игрок не может ходить (WASD)")]
    public bool CanMove = true; 
    
    [Tooltip("Если выключено, игрок не может вращать камеру (мышью/стиком)")]
    public bool CanLook = true; // <-- НОВАЯ ПЕРЕМЕННАЯ

    [Header("Camera Settings")]
    public Transform cameraTarget; 
    public float cameraSmoothness = 10f; 
    
    [Header("Vertical Camera Limits")]
    public float minPitch = -30f; 
    public float maxPitch = 60f;  

    private CharacterController controller;
    private PlayerInputActions inputActions;
    private Vector2 moveInput;
    private Vector2 lookInput;

    private float cameraYaw = 0f; 
    private float cameraPitch = 0f; 

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        inputActions = new PlayerInputActions();
    }

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (cameraTarget == null)
        {
            GameObject targetObj = GameObject.Find("CameraTarget");
            if (targetObj != null) cameraTarget = targetObj.transform;
        }
    }

    void OnEnable() => inputActions.Player.Enable();
    
    void OnDisable() 
    {
        inputActions.Player.Disable();
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void Update()
    {
        // 1. Читаем ввод
        moveInput = inputActions.Player.Move.ReadValue<Vector2>();
        lookInput = inputActions.Player.Look.ReadValue<Vector2>();

        // Если ходить нельзя — обнуляем ввод движения
        if (!CanMove)
        {
            moveInput = Vector2.zero;
        }

        // Если нельзя вращать камеру — обнуляем ввод мыши
        if (!CanLook)
        {
            lookInput = Vector2.zero;
        }

        // 2. ПОВОРОТ КАМЕРЫ
        if (cameraTarget != null)
        {
            // Даже если CanLook = false, мы продолжаем применять Slerp, 
            // чтобы камера плавно остановилась, а не застыла как вкопанная.
            cameraYaw += lookInput.x * turnSpeed * Time.deltaTime;
            cameraPitch -= lookInput.y * turnSpeed * Time.deltaTime;
            cameraPitch = Mathf.Clamp(cameraPitch, minPitch, maxPitch);

            Quaternion targetCamRot = Quaternion.Euler(cameraPitch, cameraYaw, 0);
            cameraTarget.rotation = Quaternion.Slerp(cameraTarget.rotation, targetCamRot, cameraSmoothness * Time.deltaTime);
            
            // Позиция камеры всегда следует за персонажем (даже во время катсцены)
            cameraTarget.position = new Vector3(transform.position.x, transform.position.y + 1.5f, transform.position.z);
        }

        // 3. ДВИЖЕНИЕ ПЕРСОНАЖА
        if (cameraTarget != null)
        {
            if (moveInput.magnitude < 0.1f)
            {
                // Применяем гравитацию, если персонаж стоит
                controller.Move(new Vector3(0, -9.81f * Time.deltaTime, 0));
                return; 
            }

            Vector3 forward = cameraTarget.forward;
            Vector3 right = cameraTarget.right;
            
            forward.y = 0; right.y = 0;
            forward.Normalize(); right.Normalize();

            Vector3 moveDir = (forward * moveInput.y + right * moveInput.x).normalized;
            
            // Поворачиваем персонажа
            Quaternion targetPlayerRot = Quaternion.LookRotation(moveDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetPlayerRot, 10f * Time.deltaTime);

            // Двигаем
            Vector3 move = moveDir * moveSpeed * Time.deltaTime;
            move.y -= 9.81f;
            controller.Move(move);
        }
    }
}