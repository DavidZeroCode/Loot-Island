using System.Collections;
using UnityEngine;

public class ChestController : MonoBehaviour
{
    public Animator chestAnimator;
    public GameObject rewardBanner;
    public GoldenBoat goldenBoat;
    public AudioClip rewardSound;

    public void Interact()
    {
        if (GameManager.instance.keys < GameManager.instance.totalKeys) return;
        gameObject.tag = "Untagged";
        GameManager.instance.chestOpened = true;
        chestAnimator.SetTrigger("Open");
        StartCoroutine(Reward());
    }

    IEnumerator Reward()
    {
        yield return new WaitForSeconds(1.5f);
        rewardBanner.SetActive(true);
        GameManager.instance.audioSource.PlayOneShot(rewardSound);
        yield return new WaitForSeconds(3f);
        rewardBanner.SetActive(false);
        goldenBoat.Appear();
    }
}