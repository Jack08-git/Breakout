using UnityEngine;

public class BrickBehaviour : MonoBehaviour
{
    void OnCollisionEnter2D(Collision2D collision)
    {
        switch (collision.gameObject.name)
        {
            case "ball":
                if (collision.gameObject.tag == "ball") ;
                {
                    Destroy(gameObject);
                }
                break;
        }
    }
}
