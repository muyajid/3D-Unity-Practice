using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 7f;
    [SerializeField] private float jumpForce = 8f;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask groundLayer;

    private Rigidbody rb;
    private bool isGrounded;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // Cek apakah pemain berada di tanah
        isGrounded = Physics.CheckSphere(groundCheck.position, 0.2f, groundLayer);

        // Loncat saat tombol Space ditekan dan berada di tanah
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }

    void FixedUpdate()
    {
        // Ambil input dari keyboard (Horizontal = A/D atau Left/Right, Vertical = W/S atau Up/Down)
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        // Buat vektor gerakan
        Vector3 move = new Vector3(moveX, 0f, moveZ).normalized * moveSpeed;

        // Terapkan kecepatan ke Rigidbody
        rb.linearVelocity = new Vector3(move.x, rb.linearVelocity.y, move.z);
    }
}
