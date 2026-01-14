using UnityEngine;

public class MoveObject : MonoBehaviour
{
    [Header("Cài đặt di chuyển")]
    [SerializeField] private float speed = 10.0f;
    [SerializeField] private float jumpForce = 7.0f;

    [Header("Cài đặt Camera")]
    [SerializeField] private float mouseSensitivity = 300f; // Độ nhạy chuột
    [SerializeField] private Transform playerCamera;        // Kéo Main Camera vào đây

    private Rigidbody rb;
    private bool isGrounded = true;
    private float xRotation = 0f; // Biến lưu góc nhìn lên/xuống

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        // Ẩn con trỏ chuột đi để xoay cho mượt (Bấm ESC để hiện lại chuột)
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        // --- 1. XỬ LÝ XOAY NHÌN (MOUSE LOOK) ---
        // Lấy tín hiệu chuột
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        // Xoay NGANG: Xoay cả người nhân vật (trục Y)
        transform.Rotate(Vector3.up * mouseX);

        // Xoay DỌC: Chỉ xoay Camera (trục X) và giới hạn góc nhìn
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f); // Không cho ngửa cổ quá 90 độ (gãy cổ)

        // Áp dụng góc xoay cho Camera (nếu đã gắn camera)
        if (playerCamera != null)
        {
            playerCamera.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        }

        // --- 2. DI CHUYỂN ---
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        // Tạo hướng di chuyển luôn theo hướng mặt nhân vật đang nhìn
        Vector3 move = transform.right * x + transform.forward * z;

        // Di chuyển
        transform.Translate(move * speed * Time.deltaTime, Space.World);

        // --- 3. NHẢY ---
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }
}