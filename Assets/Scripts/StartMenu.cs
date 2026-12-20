using UnityEngine;
using UnityEngine.SceneManagement;
using StarterAssets;

public class StartMenu : MonoBehaviour
{
    public GameObject startScreen;
    public StarterAssetsInputs inputs;
    public Animator flag;

    void Start()
    {
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        inputs.cursorInputForLook = false;
    }

    public void Play()
    {
        startScreen.SetActive(false);
        flag.SetTrigger("Raise");
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        inputs.cursorInputForLook = true;
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}