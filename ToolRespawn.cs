using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class ToolRespawn : MonoBehaviour
{
    public GameObject toolPrefab;   // перетащите этот же префаб в инспекторе
    private Vector3 startPosition;
    private Quaternion startRotation;
    private XRGrabInteractable grab;
    private bool isMarkedForRespawn = false;

    void Start()
    {
        startPosition = transform.position;
        startRotation = transform.rotation;
        grab = GetComponent<XRGrabInteractable>();
        if (grab != null)
            grab.selectExited.AddListener(OnReleased);
    }

    // Вызывается из ToolLogic при успешном использовании
    public void MarkUsed()
    {
        if (isMarkedForRespawn) return;
        isMarkedForRespawn = true;
        // Создаём новый экземпляр на стартовой позиции
        if (toolPrefab != null)
            Instantiate(toolPrefab, startPosition, startRotation);
        else
            Debug.LogError("ToolRespawn: toolPrefab не назначен!");
        Destroy(gameObject);
    }

    private void OnReleased(SelectExitEventArgs args)
    {
        if (isMarkedForRespawn) return;
        float dist = Vector3.Distance(transform.position, startPosition);
        if (dist > 0.5f) // если бросили далеко от исходного места
        {
            if (toolPrefab != null)
                Instantiate(toolPrefab, startPosition, startRotation);
            Destroy(gameObject);
        }
    }
}