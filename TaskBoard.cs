using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class TaskBoard : MonoBehaviour
{
    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
    }

    public void PlayTaskVoice()
    {
        if (DayManager.Instance == null)
        {
            Debug.LogError("DayManager.Instance не найден!");
            return;
        }

        AudioClip clip = DayManager.Instance.GetCurrentTaskVoice();
        if (clip != null)
        {
            audioSource.PlayOneShot(clip);
            Debug.Log("ѕроигрываетс€ задание: " + clip.name);
        }
        else
        {
            Debug.LogWarning("Ќет аудио дл€ текущего задани€ (возможно, день 1 или не назначен taskVoice)");
        }
    }
}