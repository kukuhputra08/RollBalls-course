using UnityEngine;
using UnityEngine.InputSystem;

// Menggerakkan bola dan mendeteksi sentuhan dengan pickup / rintangan.
[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private float speed = 10f;
    [SerializeField] private GameManager gameManager;

    private Rigidbody rb;
    private Vector2 movement;
    private Vector3 startPosition;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        startPosition = transform.position;
    }

    // Dipanggil otomatis oleh komponen Player Input (WASD / tombol panah).
    private void OnMove(InputValue value)
    {
        movement = value.Get<Vector2>();
    }

    private void FixedUpdate()
    {
        if (gameManager.IsGameOver) return;

        rb.AddForce(new Vector3(movement.x, 0f, movement.y) * speed);

        // Jaga-jaga kalau bola terlempar keluar arena.
        if (transform.position.y < -5f) HitHazard();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (gameManager.IsGameOver) return;

        if (other.CompareTag("PickUp"))
        {
            other.gameObject.SetActive(false);
            gameManager.AddPoint();
        }
        else if (other.CompareTag("Hazard"))
        {
            HitHazard();
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (gameManager.IsGameOver) return;

        if (collision.gameObject.CompareTag("Hazard")) HitHazard();
    }

    private void HitHazard()
    {
        gameManager.LoseLife();

        // Kembali ke titik awal dan berhenti total.
        rb.position = startPosition;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
    }
}
