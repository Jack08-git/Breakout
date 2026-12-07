using UnityEngine;

public class PowerUpSp : MonoBehaviour
{
    public GameObject[] powerUpPrefabs;

    [Range(0f, 1f)]
    public float spawnChance = 0.25f;

    public void SpawnPowerUp(Vector3 spawnPosition)
    {
        if (Random.value > spawnChance)
            return;

        if (powerUpPrefabs.Length == 0)
            return;

        int randomIndex = Random.Range(0, powerUpPrefabs.Length);

        Instantiate(powerUpPrefabs[randomIndex],spawnPosition,Quaternion.identity);
    }
}