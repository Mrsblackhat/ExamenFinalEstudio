using UnityEngine;

public class Healing : MonoBehaviour
{
    Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Jugador"))
        {
            other.GetComponent<EstudioMovimiento>().Heal();
            Destroy(gameObject);
        }
    }
}
