using UnityEngine;

public class BatBehaviour : MonoBehaviour
{
    float speed = 5f;
    int score = 0;

    void Start()
    {

    }

    void Update()
    {
        Vector3 position = transform.localPosition;

        if ((Input.GetKey(KeyCode.A) && gameObject.name == "Bat"))
        {
            transform.localPosition += Vector3.left * speed * Time.deltaTime;
        }
        else if ((Input.GetKey(KeyCode.D) && gameObject.name == "Bat"))
        {
            transform.localPosition += Vector3.right * speed * Time.deltaTime;
        }
    }
}





