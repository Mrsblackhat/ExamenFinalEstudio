using UnityEngine;

public class Bullet : MonoBehaviour
{
    float lifetime = 2;
    [SerializeField] float speed = 5;
    Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        Destroy(gameObject, lifetime);
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = transform.forward * speed; 
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("enemigo"))
        {
            Destroy(gameObject);
            Destroy(collision.gameObject);
        }
    }
}
