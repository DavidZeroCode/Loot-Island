using UnityEngine;

public class Lever : MonoBehaviour
{
    public Pedestal pedestal;
    static int active;
    bool used;

    void Awake() { active = 0; }

    public void Interact()
    {
        if (used) return;
        used = true;
        GetComponentInChildren<Collider>().gameObject.tag = "Untagged";
        GetComponent<Animator>().SetTrigger("Pull");
        active++;
        if (active == 3) pedestal.Rise();
    }
}