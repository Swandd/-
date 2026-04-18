using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class Weed : MonoBehaviour
{
    public GardenPlot parentPlot;
    private XRGrabInteractable grab;

    void Start()
    {
        transform.rotation = Quaternion.identity;
        grab = GetComponent<XRGrabInteractable>();
        if (grab != null)
            grab.selectExited.AddListener(OnRelease);
    }

    private void OnRelease(SelectExitEventArgs args)
    {
        if (parentPlot != null)
        {
            parentPlot.RemoveWeed();
            Destroy(gameObject);
        }
    }
}