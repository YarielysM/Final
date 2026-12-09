using UnityEngine;
using System.Collections;

public class CoinSpawner : MonoBehaviour
{
    public GameObject CoinPrefab;
    public float spawnRangeX;
    public float spawnRangeY;
    public bool isSpawning = true;

    void Start()
    {
        StartCoroutine(SpawnCoinNow());
    }

    IEnumerator SpawnCoinNow()
    {
        while (isSpawning)
        {
            Spawn();
            yield return new WaitForSeconds(3f);
        }
    }

    void Spawn()
    {
        float randomX = Random.Range(-spawnRangeX, spawnRangeX);
        float randomY = Random.Range(-spawnRangeY, spawnRangeY);

        Vector3 spawnPosition = transform.position +
            new Vector3(randomX, randomY, 0f);

        Instantiate(CoinPrefab, spawnPosition, Quaternion.identity);
    }
}
