using UnityEngine;

public class CheckAttack : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log(other.name);
        if (other.CompareTag("Enemy"))
        {
            Destroy(other.gameObject);
        }
    }
}
