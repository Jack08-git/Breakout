using UnityEngine;

//stores information on power up prefabs and chance of spawning
[System.Serializable]
public class PowerUpData
{
    public GameObject prefab;

    [Range(0f, 1f)]
    public float spawnChance = 0.25f;
}

//spawns power ups based on proability selected in inspector
public class PowerUpSp : MonoBehaviour
{
    public PowerUpData[] powerUps;

    public void SpawnPowerUp(Vector3 spawnPosition)
    {
        foreach (PowerUpData powerUp in powerUps)
        {
            if (Random.value <= powerUp.spawnChance)
            {
                Instantiate(powerUp.prefab,spawnPosition,Quaternion.identity);
                return;
            }
        }
    }
}