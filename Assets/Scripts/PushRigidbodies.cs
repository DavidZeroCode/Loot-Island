using UnityEngine;

public class PushRigidbodies : MonoBehaviour
{
    public float force = 2f;

    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        Rigidbody body = hit.collider.attachedRigidbody;
        if (body == null || body.isKinematic) return;

        Vector3 direction = new Vector3(hit.moveDirection.x, 0, hit.moveDirection.z);
        body.AddForce(direction * force, ForceMode.Impulse);
    }
}