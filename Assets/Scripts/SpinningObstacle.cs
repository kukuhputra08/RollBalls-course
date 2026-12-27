using UnityEngine;

// Palang yang berputar pada sumbu Y.
[RequireComponent(typeof(Rigidbody))]
public class SpinningObstacle : MonoBehaviour
{
    [SerializeField] private float degreesPerSecond = 60f;

    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        Quaternion turn = Quaternion.Euler(0f, degreesPerSecond * Time.fixedDeltaTime, 0f);
        rb.MoveRotation(rb.rotation * turn);
    }
}
