using UnityEngine;
using System.Collections;

public class ShieldWallBehavior : MonoBehaviour
{
    public float duration = 10f;

    public void Activate()
    {
        gameObject.SetActive(true);

        StopAllCoroutines();
        StartCoroutine(ShieldTimer());
    }

    IEnumerator ShieldTimer()
    {
        yield return new WaitForSeconds(duration);

        gameObject.SetActive(false);
    }
}
