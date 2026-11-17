using UnityEngine;

public class BallBehaviour : MonoBehaviour
{

    public float size = 1.0f;
    float speed = 5f;
    Vector3 direction;
    bool isPlaying = true;
    private Rigidbody2D rb;

    void Start()
    {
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
                ContactPoint2D contact = collision.GetContact(0);
                float offset = contact.point.y - collision.transform.position.y;
                float batHeight = collision.collider.bounds.size.y / 2f;
                float normalizedOffset = offset / batHeight;
                float xDir = (collision.gameObject.name == "Bat") ? 1f : -1f;
                Vector2 newDir = new Vector2(xDir, normalizedOffset).normalized;
                rb.linearVelocity = newDir * speed;
                speed += 0.5f;
                break;
            case "Bot":
                StopBall();
                break;
            case "Brick":
                ContactPoint2D contact = collision.GetContact(0);
                Destroy(gameObject);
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
}
