using System.Collections.Generic;
using UnityEngine;

public class LevelGenerator : MonoBehaviour
{
    [Header("Refrences")]
    [SerializeField] CameraController cameraController;
    [SerializeField] GameObject[] chunkPrefab;
    [SerializeField] GameObject checkpointChunkPrefab;

    [SerializeField] Transform chunkParent;
    [SerializeField] ScoreManager scoreManager;

    [Header("Level Settings")]

    [Tooltip("Do not change")]
    [SerializeField] int startingChunkAmount = 12;
    [SerializeField] float checkpointInterval = 8;
    [SerializeField] float chunkLenght = 10f;
    [Tooltip("Do not change")]
    [SerializeField] float moveSpeed = 8f;
    [Tooltip("Do not change")]
    [SerializeField] float minMoveSpeed = 2f;
    [SerializeField] float maxMoveSpeed = 20f;

    List<GameObject> chunks = new List<GameObject>();

    int chunkAmountSpwaned = 0;

    void Start()
    {
        SpwanStartingChunks();
    }

    void Update()
    {
        MoveChunks();
    }

    public void ChangeChunkMoveSpeed(float speedAmount)
    {

        moveSpeed += speedAmount;
        if (moveSpeed < minMoveSpeed)
        {
            moveSpeed = minMoveSpeed;
        }
        if (moveSpeed > maxMoveSpeed)
        {
            moveSpeed = maxMoveSpeed;
        }

        cameraController.ChangeCameraFOV(speedAmount);
    }




    void SpwanStartingChunks()
    {
        for (int i = 0; i < startingChunkAmount; i++)
        {
            SpawnChunk();

        }
    }

    private void SpawnChunk()
    {
        float spawnPositionZ = CalculateSpwanPositionZ();
        GameObject ChunksToSpawn;
        Vector3 chunkSpawnPos = new Vector3(transform.position.x, transform.position.y, spawnPositionZ);
        ChunksToSpawn = ChooseChunkToSpwan();
        GameObject newChunkGO = Instantiate(ChunksToSpawn, chunkSpawnPos, Quaternion.identity, chunkParent);
        chunkAmountSpwaned++;
        chunks.Add(newChunkGO);
        Chunk newChunk = newChunkGO.GetComponent<Chunk>();
        newChunk.Init(this, scoreManager);
    }

    private GameObject ChooseChunkToSpwan()
    {
        GameObject ChunksToSpawn;
        if (chunkAmountSpwaned % checkpointInterval == 0 && chunkAmountSpwaned!= 0)
        {
            ChunksToSpawn = checkpointChunkPrefab;
        }

        else
        {
            ChunksToSpawn = chunkPrefab[Random.Range(0, chunkPrefab.Length)];
        }

        return ChunksToSpawn;
    }

    float CalculateSpwanPositionZ()
    {
        float spawnPositionZ;
        if (chunks.Count == 0)
        {
            spawnPositionZ = transform.position.z;
        }

        else
        {

            spawnPositionZ = chunks[chunks.Count - 1].transform.position.z + chunkLenght;
        }

        return spawnPositionZ;
    }

    void MoveChunks()
    {
        for (int i = 0; i < chunks.Count; i++)
        {
            GameObject chunk = chunks[i];
            chunk.transform.Translate(-transform.forward * (moveSpeed * Time.deltaTime));

            if (chunk.transform.position.z <= Camera.main.transform.position.z - chunkLenght)
            {
                chunks.Remove(chunk);
                Destroy(chunk);
                SpawnChunk();
            }
        }
    }
}
