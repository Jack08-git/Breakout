using UnityEngine;

public enum PowerUpType
{
    ExtraLife,
    Shield,
    ReduceBat
}

public class PowerUps : MonoBehaviour
{
    public PowerUpType type;

    public float fallSpeed = 3f;

    void Update()
    {
        transform.Translate(Vector2.down * fallSpeed * Time.deltaTime);

        if (transform.position.y < -6f)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Bat"))
        {
            GameManager manager =
                FindFirstObjectByType<GameManager>();

            if (manager != null)
            {
                GameManager.instance.ActivatePowerUp(type);
            }

            Destroy(gameObject);
        }
    }
}