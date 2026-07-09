using UnityEngine;

public class spawnLogic : MonoBehaviour
{
    [SerializeField] Vector3 maxlimit;
    [SerializeField] Vector3 minlimit;
    [SerializeField] Transform[] objects;
    public int nObjects = 5;

    private void Start()
    {
        for (int i = 0; i < nObjects; i++)
        {
            Vector3 randomPosition = new Vector3(Random.Range(minlimit.x,maxlimit.x),1,Random.Range(minlimit.z,maxlimit.z));
            Instantiate(objects[Random.Range(0, objects.Length)], randomPosition, Quaternion.identity);
        }
    }
}
