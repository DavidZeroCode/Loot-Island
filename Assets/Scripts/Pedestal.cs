using System.Collections;
using UnityEngine;

public class Pedestal : MonoBehaviour
{
    public GameObject key;
    public float height = 1.8f;

    public void Rise()
    {
        key.SetActive(true);
        StartCoroutine(Up());
    }

    IEnumerator Up()
    {
        Vector3 end = transform.position + new Vector3(0, height, 0);
        while (transform.position.y < end.y)
        {
            transform.position = Vector3.MoveTowards(transform.position, end, 1f * Time.deltaTime);
            yield return null;
        }
    }
}