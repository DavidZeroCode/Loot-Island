using System.Collections;
using UnityEngine;
using TMPro;

public class BlinkText : MonoBehaviour
{
    TextMeshProUGUI text;

    void Awake() { text = GetComponent<TextMeshProUGUI>(); }
    void OnEnable() { StartCoroutine(Blink()); }

    IEnumerator Blink()
    {
        while (true)
        {
            text.alpha = 1f;
            yield return new WaitForSeconds(0.5f);
            text.alpha = 0.2f;
            yield return new WaitForSeconds(0.5f);
        }
    }
}