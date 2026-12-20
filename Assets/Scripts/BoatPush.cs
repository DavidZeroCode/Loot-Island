using System.Collections;
using UnityEngine;

public class BoatPush : MonoBehaviour
{
    public Transform target;
    public GameObject key;

    public void Interact()
    {
        gameObject.tag = "Untagged";
        StartCoroutine(Slide());
    }

    IEnumerator Slide()
    {
        while (Vector3.Distance(transform.position, target.position) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(transform.position, target.position, 2f * Time.deltaTime);
            yield return null;
        }
        key.SetActive(true);
    }
}