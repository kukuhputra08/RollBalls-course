using UnityEngine;

// Rintangan yang bergerak bolak-balik di sekitar posisi awalnya.
[RequireComponent(typeof(Rigidbody))]
public class MovingObstacle : MonoBehaviour
{
    [SerializeField] private Vector3 distance = new Vector3(5f, 0f, 0f);
    [SerializeField] private float speed = 1f;

    private Rigidbody rb;
    private Vector3 center;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        center = transform.position;
    }

    private void FixedUpdate()
    {
        rb.MovePosition(center + distance * Mathf.Sin(Time.timeSinceLevelLoad * speed));
    }
}
