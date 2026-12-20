using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using StarterAssets;

public class MemoryGame : MonoBehaviour
{
    public TextMeshPro screen;
    public GameObject panel;
    public TMP_InputField input;
    public GameObject key;
    public StarterAssetsInputs inputs;
    public string code = "459167";
    public float digitTime = 0.2f;
    public float gapTime = 0.1f;
    bool busy;

    void Update()
    {
        if (!panel.activeSelf) return;
        if (Keyboard.current.escapeKey.wasPressedThisFrame) Cancel();
        if (Keyboard.current.enterKey.wasPressedThisFrame || Keyboard.current.numpadEnterKey.wasPressedThisFrame) Submit();
    }

    public void Interact()
    {
        if (!busy) StartCoroutine(Show());
    }

    IEnumerator Show()
    {
        busy = true;
        screen.text = "";
        foreach (char c in "Remember this combination")
        {
            screen.text += c;
            yield return new WaitForSeconds(0.04f);
        }
        yield return new WaitForSeconds(1f);

        foreach (char c in code)
        {
            screen.text = c.ToString();
            yield return new WaitForSeconds(digitTime);
            screen.text = "";
            yield return new WaitForSeconds(gapTime);
        }
        yield return new WaitForSeconds(2f);

        panel.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        inputs.cursorInputForLook = false;
    }

    public void Submit()
    {
        bool right = input.text == code;
        if (right)
        {
            key.SetActive(true);
            gameObject.tag = "Untagged";
        }
        Cancel();
        screen.text = right ? "Correct!" : "Wrong! Try again.";
    }

    public void Cancel()
    {
        input.text = "";
        panel.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        inputs.cursorInputForLook = true;
        busy = false;
    }
}