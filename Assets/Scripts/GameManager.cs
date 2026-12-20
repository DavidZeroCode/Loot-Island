using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public int keys;
    public int totalKeys = 5;
    public bool chestOpened;
    public TextMeshProUGUI keysText;
    public AudioSource audioSource;
    public AudioClip keySound;

    void Awake() { instance = this; }

    void Start() { keysText.text = "Keys: 0/" + totalKeys; }

    public void AddKey()
    {
        keys++;
        keysText.text = "Keys: " + keys + "/" + totalKeys;
        audioSource.PlayOneShot(keySound);
    }
}