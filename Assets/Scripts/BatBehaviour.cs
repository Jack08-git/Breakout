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

    public void ActivateReduceBat()
    {
        StopCoroutine(nameof(ReduceBatEffect));

        StartCoroutine(ReduceBatEffect());
    }

    IEnumerator ReduceBatEffect()
    {
        transform.localScale = new Vector3(originalScale.x * 0.6f,originalScale.y,originalScale.z);

        yield return new WaitForSeconds(10f);

        transform.localScale = originalScale;
    }
}





