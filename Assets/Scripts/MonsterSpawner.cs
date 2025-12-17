using UnityEngine;

public class MonsterSpawner : MonoBehaviour
{
    [Header("Monster Prefabs")]
    public GameObject[] normalMonsters;

    [Header("Spawn Settings")]
    public int monstersToSpawn = 5;
    public float heightOffset = 1.5f;

    [Header("Spawn Points")]
    public Transform[] spawnPoints;

    void Start()
    {
        SpawnMonsters();
    }

    void SpawnMonsters()
    {
        for (int i = 0; i < monstersToSpawn; i++)
        {
            int monsterIndex = Random.Range(0, normalMonsters.Length);
            GameObject monsterPrefab = normalMonsters[monsterIndex];

            int spawnIndex = Random.Range(0, spawnPoints.Length);
            Transform spawnPoint = spawnPoints[spawnIndex];

            Vector3 rayStart = spawnPoint.position + Vector3.up * 50f;
            RaycastHit hit;

            Vector3 finalPos = spawnPoint.position;

            if (Physics.Raycast(rayStart, Vector3.down, out hit, 200f))
            {
                finalPos = hit.point;
            }

            Instantiate(monsterPrefab, finalPos, spawnPoint.rotation);
        }
    }

}
