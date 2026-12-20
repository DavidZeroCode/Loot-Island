using UnityEngine;

public class KeyPickup : MonoBehaviour
{
    void Update() { transform.Rotate(0, 90 * Time.deltaTime, 0); }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.instance.AddKey();
            Destroy(gameObject);
        }
    }
}