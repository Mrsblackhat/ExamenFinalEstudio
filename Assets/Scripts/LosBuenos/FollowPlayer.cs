using UnityEngine;
using UnityEngine.AdaptivePerformance;
using UnityEngine.AI;

public class FollowPlayer : MonoBehaviour
{
    [SerializeField] public float radiusDetetion = 50;
    [SerializeField] public float visionDistance = 50;

    Transform target;
    NavMeshAgent agent;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        target = GameObject.FindGameObjectWithTag("Jugador").transform;
    }

    private void Update()
    {
        CheckPlayer();
        if (agent.remainingDistance<=2) {
            Attack();
        }
    }

    private void Followplayer()
    {
        if (target != null) 
        { 
            agent.SetDestination(target.position);
        }
    }

    private void CheckPlayer()
    {
        Vector3 directionToPlayer = Vector3.zero;
        Collider[] colliders = Physics.OverlapSphere(transform.position, radiusDetetion);

        foreach (Collider collider in colliders)
        {
            if (collider.CompareTag("Jugador"))
            {
                directionToPlayer = (collider.transform.position - transform.position).normalized;
            }
        }

        if (directionToPlayer != Vector3.zero)
        {
            Physics.Raycast(transform.position, directionToPlayer, out RaycastHit hit, visionDistance);
            if (hit.collider.CompareTag("Jugador"))
            {
                Followplayer();
            }
        }
    }

    [SerializeField] protected Transform attackPoint;
    [SerializeField] protected float attackRadius = 3f;
    private void Attack()
    {
        Debug.Log("Enemigo atacando");

        Collider[] colliders = Physics.OverlapSphere(attackPoint.position, attackRadius);
        foreach (Collider collider in colliders)
        {
            if (collider.CompareTag("Jugador"))
            {
                Debug.Log("Dañando jugador");
                collider.GetComponent<EstudioMovimiento>().TakeDamage();
            }
        }
    }
}
