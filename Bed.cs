using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class Bed : MonoBehaviour
{
    public float fadeDuration = 0.5f;
    public CanvasGroup fadeCanvas;

    private XRSimpleInteractable interactable;

    void Start()
    {
        interactable = GetComponent<XRSimpleInteractable>();
        if (interactable != null)
            interactable.selectEntered.AddListener(OnSleep);
    }

    private void OnSleep(SelectEnterEventArgs args)
    {
        if (DayManager.Instance != null && DayManager.Instance.isDayCompleted)
        {
            DayManager.Instance.Sleep(); // увеличивает день и сохраняет
            StartCoroutine(SleepTransition());
        }
        else
        {
            Debug.Log("Задание дня ещё не выполнено!");
        }
    }

    private IEnumerator SleepTransition()
    {
        // Эффект закрытия глаз
        if (fadeCanvas != null)
        {
            fadeCanvas.gameObject.SetActive(true);
            float t = 0;
            while (t < fadeDuration)
            {
                t += Time.deltaTime;
                fadeCanvas.alpha = Mathf.Lerp(0, 1, t / fadeDuration);
                yield return null;
            }
            fadeCanvas.alpha = 1;
        }

        // Перезагрузка сцены
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}