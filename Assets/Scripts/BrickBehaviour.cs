using UnityEngine;

public class BrickBehaviour : MonoBehaviour
{
    public GameObject brickPrefab;
    public int brickValue = 1;
    private PowerUpSp powerUpSpawner;

    private void Start()
    {
        powerUpSpawner = FindFirstObjectByType<PowerUpSp>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ball"))
        {
            GameManager.instance.BrickDestroyed();
            Destroy(gameObject);

            GameManager.instance.IncreaseScore(brickValue);

            powerUpSpawner.SpawnPowerUp(transform.position);
        }
    }
}