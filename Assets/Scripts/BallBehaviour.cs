using UnityEngine;

public class BallBehaviour : MonoBehaviour
{

    public float size = 1.0f;
    float speed;

    Vector3 direction;
    bool isPlaying = true;
    private Rigidbody2D rb;

    void Start()
    {
        speed = GameManager.instance.ballSpeed;
        //randomises the inital launch angle of ball
        float launchAngle = UnityEngine.Random.Range(-20f, 20f);
        Vector3 initialDirection = Quaternion.Euler(0f, 0f, launchAngle) * Vector3.down;
        rb.AddForce(initialDirection.normalized * speed, ForceMode2D.Impulse);
    }

    void FixedUpdate()
    {
        if (isPlaying)
        {
            rb.linearVelocity = rb.linearVelocity.normalized * speed;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!isPlaying) return;
        
        switch (collision.gameObject.name)
        {
            case "Bat":
                //calculates where on bat the ball hits and determan the angle to launch ball
                ContactPoint2D contact = collision.GetContact(0);
                float offset = contact.point.x - collision.transform.position.x;
                float batWidth = collision.collider.bounds.size.x / 2f;
                float normalizedOffset = offset / batWidth;
                float xDir = normalizedOffset;
                float yDir = 1f;
                Vector2 newDir = new Vector2(xDir, yDir).normalized;
                rb.linearVelocity = newDir * speed;
                break;
            
            case "Bot":
                StopBall();
                LoseLife();
            break;
        }
    }

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void StopBall()
    {
        isPlaying = false;
        rb.linearVelocity = Vector3.zero;
    }

    //when stopball is used calls loseLife and chaecks if player has lives remaining
    private void LoseLife()
    {
        StopBall();

        GameManager.instance.LoseLife();

        if (GameManager.instance.lives > 0)
        {
            transform.position = Vector3.zero;
        }
    }
}
