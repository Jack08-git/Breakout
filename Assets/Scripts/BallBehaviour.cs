using UnityEngine;

public class BallBehaviour : MonoBehaviour
{

    public float size = 1.0f;
    float speed = 5f;
    Vector3 direction;
    bool isPlaying = true;
   
    void Start()
    {
        direction = Vector3.down;
    }

    void Update()
    {
        if (isPlaying)
        {
            Vector3 position = transform.localPosition;
            transform.localPosition += direction * speed * Time.deltaTime;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (isPlaying)
        {
            switch (collision.gameObject.name)
            {
                case "Bat":
                    ChangeDirection();
                    break;
                case "Lwall":
                    ChangeDirection();
                    break;
                case "Rwall":
                    ChangeDirection();
                    break;
            }
        }
    }

    void ChangeDirection()
    {
        if (direction == Vector3.right)
            direction = Vector3.left;
        else
            direction = Vector3.right;
       }
}