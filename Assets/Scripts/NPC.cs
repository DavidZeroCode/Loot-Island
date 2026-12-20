using System.Collections;
using UnityEngine;
using TMPro;

public class NPC : MonoBehaviour
{
    public GameObject dialogueBox;
    public TextMeshProUGUI dialogueText;
    public GameObject indicator;
    public GameObject boat;
    bool hinted;

    void Update()
    {
        if (GameManager.instance.keys >= 4) indicator.SetActive(!hinted);
    }

    public void Interact()
    {
        if (GameManager.instance.keys >= 4 && !hinted)
        {
            hinted = true;
            boat.tag = "Interactable";
        }

        string line = GameManager.instance.chestOpened
            ? "I can't believe it, you did it!"
            : GameManager.instance.keys < 4
                ? "You will never find the treasure..."
                : "The last key... it is somewhere near where you started.";
        StopAllCoroutines();
        StartCoroutine(Say(line));
    }

    IEnumerator Say(string line)
    {
        dialogueBox.SetActive(true);
        dialogueText.text = line;
        yield return new WaitForSeconds(4f);
        dialogueBox.SetActive(false);
    }
}