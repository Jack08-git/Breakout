using UnityEngine;
using System.Collections;

public class BatBehaviour : MonoBehaviour
{
    float speed = 10f;

    private Vector3 originalScale;

    void Start()
    {
        originalScale = transform.localScale;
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

    //stopes currently running ReduceBat Routine and starts it again
    public void ActivateReduceBat()
    {
        StopCoroutine(nameof(ReduceBat));
        StartCoroutine(ReduceBat());
    }

    //changes the size of the bat
    IEnumerator ReduceBat()
    {
        transform.localScale = new Vector3(originalScale.x * 0.4f,originalScale.y,originalScale.z);
        yield return new WaitForSeconds(10f);
        transform.localScale = originalScale;
    }
}





