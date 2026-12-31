using System.Collections;
using UnityEngine;

public class ObstacleSpwaner : MonoBehaviour
{
    [SerializeField] GameObject[] obstaclePrefabs;
    [SerializeField] float obstacleSpwanTime = 1f;
    [SerializeField] Transform obstacleParent;
    [SerializeField] float spwanWidth = 4f;
    [SerializeField] float gravityZ = -9.8f;

    void Start()
    {
        StartCoroutine(ObstacleSpawner());
    }

    IEnumerator ObstacleSpawner()
    {
        while (true)
        {
            GameObject obstaclePrefab = obstaclePrefabs[Random.Range(0, obstaclePrefabs.Length)];
            Vector3 spwanPosition = new Vector3(Random.Range(-spwanWidth, spwanWidth), transform.position.y, transform.position.z);
            yield return new WaitForSeconds(obstacleSpwanTime);

            GameObject obstacle = Instantiate(obstaclePrefab, spwanPosition, Random.rotation, obstacleParent);

            Rigidbody rb = obstacle.GetComponent<Rigidbody>();
            if (rb == null) rb = obstacle.AddComponent<Rigidbody>();
            rb.useGravity = false;

            ZGravity zg = obstacle.AddComponent<ZGravity>();
            zg.gravityZ = gravityZ;
        }
    }
}          

        
        



