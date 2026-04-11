using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class HingeDoor : MonoBehaviour
{
    public Transform hingePoint; // точка поворота (пустой объект на петлях)
    public float openAngle = 90f;
    private bool isOpen = false;
    private XRSimpleInteractable interactable;

    void Start()
    {
        interactable = GetComponent<XRSimpleInteractable>();
        if (interactable != null)
            interactable.selectEntered.AddListener(OnPress);
    }

    void OnPress(SelectEnterEventArgs args)
    {
        isOpen = !isOpen;
        // Поворачиваем точку поворота, а дверца повернётся вместе с ней
        Quaternion targetRotation = isOpen ? Quaternion.Euler(0, openAngle, 0) : Quaternion.identity;
        hingePoint.localRotation = targetRotation;

        // Оповещаем холодильник
        Fridge fridge = GetComponentInParent<Fridge>();
        if (fridge != null)
        {
            if (isOpen) fridge.OpenDoor();
            else fridge.CloseDoor();
        }
    }
}