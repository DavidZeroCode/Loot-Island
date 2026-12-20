using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerInteract : MonoBehaviour
{
    public float range = 3f;
    public TextMeshProUGUI prompt;

    void Update()
    {
        Transform cam = Camera.main.transform;
        bool interactable = Physics.Raycast(cam.position, cam.forward, out RaycastHit hit, range)
                            && hit.collider.CompareTag("Interactable");

        prompt.gameObject.SetActive(interactable);
        if (!interactable) return;

        prompt.text = "Press E (" + hit.distance.ToString("F1") + " m)";
        if (Keyboard.current.eKey.wasPressedThisFrame) hit.collider.SendMessageUpwards("Interact");
    }
}