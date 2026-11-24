using UnityEngine;

public class BrickBehaviour : MonoBehaviour
    {
        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.gameObject.CompareTag("Ball"))
            {
                if (collision.gameObject.tag == "Brick")
                {
                    Destroy(gameObject);
                }            
            }
        }
    }
}