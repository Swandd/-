using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public enum ToolAction { Rake, DigHole, Water }

public class ToolTriggerZone : MonoBehaviour
{
    public ToolAction action;
    public float holdTime = 5f;

    private GardenPlot currentPlot = null;
    private float timer = 0f;
    private bool isProcessing = false;
    private XRGrabInteractable grab;
    private GameObject toolRoot; // корневой объект инструмента

    void Start()
    {
        grab = GetComponentInParent<XRGrabInteractable>();
        if (grab != null)
            toolRoot = grab.gameObject; // объект с XRGrabInteractable
        else
            Debug.LogError("ToolTriggerZone: не найден XRGrabInteractable!");
    }

    void Update()
    {
        if (currentPlot != null && grab != null && grab.isSelected)
        {
            timer += Time.deltaTime;
            if (timer >= holdTime && !isProcessing)
            {
                isProcessing = true;
                bool success = false;
                switch (action)
                {
                    case ToolAction.DigHole:
                        success = currentPlot.DigHole();
                        break;
                    case ToolAction.Rake:
                        success = currentPlot.TillSoil();
                        break;
                    case ToolAction.Water:
                        success = currentPlot.Water();
                        break;
                }
                if (success)
                {
                    Debug.Log($"Инструмент {action} выполнил действие, уничтожаем {toolRoot.name}");
                    Destroy(toolRoot); // уничтожаем весь инструмент
                }
                else
                {
                    Debug.Log("Действие не выполнено (условия не соблюдены)");
                    timer = 0f;
                    isProcessing = false;
                }
            }
        }
        else
        {
            timer = 0f;
            currentPlot = null;
            isProcessing = false;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Plot") && grab != null && grab.isSelected)
        {
            currentPlot = other.GetComponent<GardenPlot>();
            if (currentPlot != null && currentPlot.isActive)
            {
                timer = 0f;
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Plot") && other.GetComponent<GardenPlot>() == currentPlot)
        {
            timer = 0f;
            currentPlot = null;
        }
    }
}