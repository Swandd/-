using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class PlantTrigger : MonoBehaviour
{
    public float holdTime = 3f; // сколько секунд нужно удерживать горшок над участком

    private PotMemory potMemory;
    private XRGrabInteractable grab;
    private GardenPlot currentPlot = null;
    private float timer = 0f;
    private bool isProcessing = false;

    void Start()
    {
        potMemory = GetComponentInParent<PotMemory>();
        grab = GetComponentInParent<XRGrabInteractable>();
    }

    void Update()
    {
        // Если горшок в руке, есть активный участок, есть семечко и не обрабатываем
        if (grab != null && grab.isSelected && currentPlot != null && potMemory != null && potMemory.hasSeed && !isProcessing)
        {
            timer += Time.deltaTime;
            // Здесь можно обновлять визуальный индикатор (например, заполняющийся круг)
            if (timer >= holdTime)
            {
                isProcessing = true;
                bool success = currentPlot.PlantSeedling(potMemory);
                if (success)
                {
                    Debug.Log("Посадка успешна!");
                }
                // Сбрасываем таймер и участок, даже если не успешно
                timer = 0f;
                currentPlot = null;
                isProcessing = false;
            }
        }
        else
        {
            // Если горшок не в руке или убрали с участка – сбрасываем таймер
            timer = 0f;
            if (currentPlot != null) currentPlot = null;
            isProcessing = false;
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (grab != null && grab.isSelected && potMemory != null && potMemory.hasSeed && !isProcessing)
        {
            GardenPlot plot = other.GetComponent<GardenPlot>();
            if (plot != null && !plot.isPlanted)
            {
                // Если это другой участок, сбрасываем таймер
                if (currentPlot != plot)
                {
                    timer = 0f;
                    currentPlot = plot;
                }
            }
            else if (currentPlot != null && other.GetComponent<GardenPlot>() != currentPlot)
            {
                // Вышли с участка
                timer = 0f;
                currentPlot = null;
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.GetComponent<GardenPlot>() == currentPlot)
        {
            timer = 0f;
            currentPlot = null;
        }
    }
}