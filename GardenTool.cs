using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class GardenTool : MonoBehaviour
{
    public enum ToolAction { Rake, DigHole, Water }
    public ToolAction action;

    private XRGrabInteractable grab;

    void Start()
    {
        grab = GetComponent<XRGrabInteractable>();
        if (grab == null)
        {
            Debug.LogError($"На объекте {gameObject.name} нет компонента XRGrabInteractable! Добавьте его.");
            return;
        }
        grab.activated.AddListener(OnUse);
    }

    void OnUse(ActivateEventArgs args)
    {
        if (grab == null) return;

        // Получаем контроллер, который активировал инструмент
        UnityEngine.XR.Interaction.Toolkit.Interactors.XRBaseInputInteractor controller = args.interactorObject as UnityEngine.XR.Interaction.Toolkit.Interactors.XRBaseInputInteractor;
        if (controller == null) return;

        Transform rayOrigin = controller.attachTransform;
        if (rayOrigin == null) return;

        RaycastHit hit;
        if (Physics.Raycast(rayOrigin.position, rayOrigin.forward, out hit, 3f))
        {
            GardenPlot plot = hit.collider.GetComponent<GardenPlot>();
            if (plot != null)
            {
                switch (action)
                {
                    case ToolAction.DigHole:
                        plot.DigHole();
                        break;
                    case ToolAction.Rake:
                        plot.TillSoil();
                        break;
                    case ToolAction.Water:
                        plot.Water();
                        break;
                }
            }
        }
    }
}