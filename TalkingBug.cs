using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class TalkingBug : MonoBehaviour
{
    public AudioClip[] tutorialClips;
    private AudioSource audioSource;
    private int currentClipIndex = 0;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
    }

    public void SayNext()
    {
        if (currentClipIndex < tutorialClips.Length)
        {
            audioSource.PlayOneShot(tutorialClips[currentClipIndex]);
            currentClipIndex++;
        }
        else
        {
            Debug.Log("∆у уже всЄ рассказал");
        }
    }

    public void SaySpecific(int index)
    {
        if (index >= 0 && index < tutorialClips.Length)
        {
            audioSource.PlayOneShot(tutorialClips[index]);
        }
    }

    public void ResetClips()
    {
        currentClipIndex = 0;
    }
}