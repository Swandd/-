using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class GardenToolTimer : MonoBehaviour
{
    public enum ToolType { Rake, Shovel, WateringCan }
    public ToolType toolType;

    private XRGrabInteractable grab;
    private GardenPlot currentPlot;
    private float holdTimer = 0f;
    private bool isHolding = false;

    void Start()
    {
        grab = GetComponent<XRGrabInteractable>();
        if (grab != null)
        {
            grab.selectEntered.AddListener(OnGrabbed);
            grab.selectExited.AddListener(OnReleased);
        }
    }

    void Update()
    {
        if (isHolding && currentPlot != null)
        {
            holdTimer += Time.deltaTime;
            if (holdTimer >= 5f)
            {
                ApplyAction();
                holdTimer = 0f;
                isHolding = false;
            }
        }
    }

    private void OnGrabbed(SelectEnterEventArgs args)
    {
        isHolding = true;
        holdTimer = 0f;
    }

    private void OnReleased(SelectExitEventArgs args)
    {
        isHolding = false;
        holdTimer = 0f;
        currentPlot = null;
    }

    private void OnTriggerStay(Collider other)
    {
        if (isHolding && currentPlot == null)
        {
            GardenPlot plot = other.GetComponent<GardenPlot>();
            if (plot != null)
                currentPlot = plot;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.GetComponent<GardenPlot>() == currentPlot)
        {
            currentPlot = null;
            holdTimer = 0f;
        }
    }

    private void ApplyAction()
    {
        if (currentPlot == null) return;
        switch (toolType)
        {
            case ToolType.Rake:
                currentPlot.TillSoil();
                break;
            case ToolType.Shovel:
                currentPlot.DigHole();
                break;
            case ToolType.WateringCan:
                currentPlot.Water();
                break;
        }
        holdTimer = 0f;
    }
}