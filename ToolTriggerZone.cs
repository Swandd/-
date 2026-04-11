using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class ToolTriggerZone : MonoBehaviour
{
    public GardenTool.ToolAction action; // задать в инспекторе
    public float holdTime = 2f; // сколько секунд нужно удерживать инструмент на участке
    public GameObject progressCirclePrefab; // кружок-индикатор (можно сделать UI)

    private GardenPlot currentPlot = null;
    private float timer = 0f;
    private bool isProcessing = false;
    private GameObject progressInstance;
    private XRGrabInteractable grab;

    void Start()
    {
        grab = GetComponentInParent<XRGrabInteractable>();
    }

    void Update()
    {
        if (currentPlot != null && grab != null && grab.isSelected)
        {
            // Инструмент в руке и находится над участком
            timer += Time.deltaTime;
            // Обновляем индикатор (если есть)
            if (progressInstance != null)
            {
                // Можно обновлять шкалу или просто держать
            }
            if (timer >= holdTime && !isProcessing)
            {
                isProcessing = true;
                // Выполняем действие на участке
                switch (action)
                {
                    case GardenTool.ToolAction.DigHole:
                        currentPlot.DigHole();
                        break;
                    case GardenTool.ToolAction.Rake:
                        currentPlot.TillSoil();
                        break;
                    case GardenTool.ToolAction.Water:
                        currentPlot.Water();
                        break;
                }
                // Визуальный и звуковой фидбек
                if (progressInstance != null) Destroy(progressInstance);
                // Сбрасываем таймер и участок, чтобы не повторять
                currentPlot = null;
                timer = 0f;
                isProcessing = false;
            }
        }
        else
        {
            // Если инструмент не в руке или убрали с участка – сбрасываем
            timer = 0f;
            if (progressInstance != null) Destroy(progressInstance);
            currentPlot = null;
            isProcessing = false;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Plot") && grab != null && grab.isSelected)
        {
            currentPlot = other.GetComponent<GardenPlot>();
            if (currentPlot != null && !isProcessing)
            {
                timer = 0f;
                // Показать индикатор (создать кружок над участком или на инструменте)
                if (progressCirclePrefab != null)
                {
                    progressInstance = Instantiate(progressCirclePrefab, transform.position, Quaternion.identity);
                    progressInstance.transform.SetParent(transform); // привязать к инструменту или к участку
                }
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Plot") && other.gameObject.GetComponent<GardenPlot>() == currentPlot)
        {
            timer = 0f;
            if (progressInstance != null) Destroy(progressInstance);
            currentPlot = null;
        }
    }
}