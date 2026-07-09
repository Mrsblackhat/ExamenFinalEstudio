using UnityEngine;
using System.Collections;
using UnityEngine.AI;

public class Patrulla : MonoBehaviour
{
    [SerializeField] Transform[] patrolPoints;
    public float waitTime = 2;

    NavMeshAgent agent;
    int currentPointIndex = -1;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    private void Update()
    {
        if (agent.remainingDistance == 0)
        {
            if (!isWaiting)
            {
                StartCoroutine(Waiting());
            }
        }
    }

    void GetSequentialPoint()
    {
        if (currentPointIndex > patrolPoints.Length-1)
        {
            currentPointIndex = 0;
        }
        else
        {
            currentPointIndex++;
        }

        agent.SetDestination(patrolPoints[currentPointIndex].position);
    }

    bool isWaiting = false;
    IEnumerator Waiting()
    {
        isWaiting = true;

        yield return new WaitForSeconds(waitTime);

        isWaiting = false;
        GetSequentialPoint();
    }

    void GetRandomPoint()
    {
        int index = Random.Range(0, patrolPoints.Length);
        agent.SetDestination(patrolPoints[index].position);
    }
}
