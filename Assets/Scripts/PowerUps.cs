using UnityEngine;

//array of power ups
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

    //mkaes power ups fall and destroies them at botton
    void Update()
    {
        transform.Translate(Vector2.down * fallSpeed * Time.deltaTime);

        if (transform.position.y < -6f)
        {
            Destroy(gameObject);
        }
    }

    //checks if power up has been collected and then activte and destroys it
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