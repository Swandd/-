using TMPro;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class ItemLabel : MonoBehaviour
{
    [Header("Настройка подписи")]
    public GameObject labelPrefab;   // перетащите сюда префаб с TextMeshPro (3D)
    public string displayName = "Предмет"; // название на русском
    public Vector3 labelOffset = new Vector3(0, 0.3f, 0); // смещение относительно объекта

    private GameObject labelInstance;
    private XRGrabInteractable grab;

    void Start()
    {
        grab = GetComponent<XRGrabInteractable>();
        if (grab == null)
        {
            Debug.LogWarning($"ItemLabel на {gameObject.name}: нет XRGrabInteractable, подпись не будет работать");
            return;
        }

        if (labelPrefab == null)
        {
            Debug.LogError($"ItemLabel на {gameObject.name}: labelPrefab не назначен");
            return;
        }

        // Создаём экземпляр подписи как дочерний объект
        labelInstance = Instantiate(labelPrefab, transform);
        labelInstance.transform.localPosition = labelOffset;
        labelInstance.SetActive(false);

        // Устанавливаем текст
        TextMeshPro tmp = labelInstance.GetComponent<TextMeshPro>();
        if (tmp != null)
            tmp.text = displayName;
        else
            Debug.LogError($"ItemLabel на {gameObject.name}: в labelPrefab нет компонента TextMeshPro");

        // Подписываемся на события наведения
        grab.hoverEntered.AddListener(OnHoverEnter);
        grab.hoverExited.AddListener(OnHoverExit);
    }

    private void OnHoverEnter(HoverEnterEventArgs args)
    {
        if (labelInstance != null)
            labelInstance.SetActive(true);
    }

    private void OnHoverExit(HoverExitEventArgs args)
    {
        if (labelInstance != null)
            labelInstance.SetActive(false);
    }

    private void OnDestroy()
    {
        if (grab != null)
        {
            grab.hoverEntered.RemoveListener(OnHoverEnter);
            grab.hoverExited.RemoveListener(OnHoverExit);
        }
    }
}