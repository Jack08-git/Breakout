using UnityEngine;

public class BrickBehaviour : MonoBehaviour
{
    public GameObject brickPrefab;
    public int brickValue = 1;
    private PowerUpSp powerUpSpawner;

    //searches scene for game object with PowerUpSp and returns it
    private void Start()
    {
        powerUpSpawner = FindFirstObjectByType<PowerUpSp>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ball"))
        {
            //destroies brick on contact with ball
            GameManager.instance.BrickDestroyed();
            Destroy(gameObject);

            //then increases score
            GameManager.instance.IncreaseScore(brickValue);

            //and spawns power up
            powerUpSpawner.SpawnPowerUp(transform.position);
        }
    }
}