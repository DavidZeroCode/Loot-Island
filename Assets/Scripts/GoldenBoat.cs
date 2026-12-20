using System.Collections;
using UnityEngine;
using StarterAssets;

public class GoldenBoat : MonoBehaviour
{
    public Animator fade;
    public GameObject victoryScreen;
    public StarterAssetsInputs inputs;

    public void Appear()
    {
        gameObject.SetActive(true);
        StartCoroutine(Rise());
    }

    IEnumerator Rise()
    {
        Vector3 end = transform.position;
        transform.position = end - new Vector3(0, 3f, 0);
        while (transform.position.y < end.y)
        {
            transform.position = Vector3.MoveTowards(transform.position, end, 1.5f * Time.deltaTime);
            yield return null;
        }
        gameObject.tag = "Interactable";
    }

    public void Interact()
    {
        gameObject.tag = "Untagged";
        StartCoroutine(Win());
    }

    IEnumerator Win()
    {
        fade.SetTrigger("FadeOut");
        yield return new WaitForSeconds(1f);
        victoryScreen.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        inputs.cursorInputForLook = false;
    }
}