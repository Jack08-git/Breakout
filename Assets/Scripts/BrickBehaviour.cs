using UnityEngine;

public class BrickBehaviour : MonoBehaviour
{
    public GameObject brickPrefab;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("Something hit the brick!");

        if (collision.gameObject.CompareTag("Ball"))
        {
            Debug.Log("The ball hit the brick!");
            Destroy(gameObject);
        }
    }
}