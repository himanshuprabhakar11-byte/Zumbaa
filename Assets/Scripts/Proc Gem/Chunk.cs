// using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class Chunk : MonoBehaviour
{
    [SerializeField] GameObject fencePrefab;
    [SerializeField] GameObject applePrefab;
    [SerializeField] GameObject coinPrefab;

    [SerializeField] float appleSpwanChance = 0.5f;
    [SerializeField] float coinSpwanChance = 0.3f;
    [SerializeField] float coinSpacing = 1.5f;
    [SerializeField] float[] lanes = { -3f, 0f, 3f };

    LevelGenerator levelGenerator;
    ScoreManager scoreManager;
    List<int> availableLanes = new List<int> { 0, 1, 2 };

    void Start()
    {
        SpawnFences();
        SpawnApple();
        SpawnCoin();
    }

    public void Init(LevelGenerator levelGenerator, ScoreManager scoreManager)
    {
        this.levelGenerator = levelGenerator;
        this.scoreManager = scoreManager;
    }

    

    void SpawnFences()
    {
        int fencesToSpawn = Random.Range(0, 3);
        for (int i = 0; i < fencesToSpawn; i++)
        {
            if (availableLanes.Count <= 0) break;

            int selectedLane = SelectedLane();
            Vector3 spawnPosition = new Vector3(lanes[selectedLane], transform.position.y, transform.position.z);
            Instantiate(fencePrefab, spawnPosition, Quaternion.identity, this.transform);
        }
    }
    void SpawnApple()
    {
        if (Random.value > appleSpwanChance || availableLanes.Count < 0) return;
        if (availableLanes.Count <= 0) return;

        int selectedLane = SelectedLane();
        Vector3 spawnPosition = new Vector3(lanes[selectedLane], transform.position.y, transform.position.z);
        Apple newApple = Instantiate(applePrefab, spawnPosition, Quaternion.identity, this.transform).GetComponent<Apple>();
        newApple.Init(levelGenerator);
    }

    void SpawnCoin()
    {
        if (Random.value > coinSpwanChance || availableLanes.Count <= 0) return;
        int selectedLane = SelectedLane();
        int coinCount = Random.Range(1, 6);
        float topOfChunkZPos = transform.position.z + (coinSpacing * 2f);

        for (int i = 0; i < coinCount; i++)
        {
            float spawnPositionZ = topOfChunkZPos - (i * coinSpacing);
            Vector3 spawnPosition = new Vector3(
                lanes[selectedLane],
                transform.position.y,
                spawnPositionZ); // line them up along the track

            Coin newCoin = Instantiate(coinPrefab, spawnPosition, Quaternion.identity, this.transform).GetComponent<Coin>();
            newCoin.Init(scoreManager);
        }

    }

    int SelectedLane()
    {
        int randomLaneIndex = Random.Range(0, availableLanes.Count);
        int selectedLane = availableLanes[randomLaneIndex];
        availableLanes.RemoveAt(randomLaneIndex);
        return selectedLane;
    }
}



