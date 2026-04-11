using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class RespawnOnGrab : MonoBehaviour
{
    public GameObject prefabToRespawn;
    public float respawnDelay = 0.2f;
    public float respawnDistance = 0.5f; // если предмет дальше, не респауним

    private Vector3 originalPosition;
    private Quaternion originalRotation;
    private XRGrabInteractable grab;

    void Start()
    {
        originalPosition = transform.position;
        originalRotation = transform.rotation;
        grab = GetComponent<XRGrabInteractable>();
        if (grab != null)
            grab.selectEntered.AddListener(OnGrabbed);
    }

    private void OnGrabbed(SelectEnterEventArgs args)
    {
        // Респауним только если предмет находится рядом со стартовой позицией (на полке)
        float dist = Vector3.Distance(transform.position, originalPosition);
        if (dist < respawnDistance)
        {
            Invoke(nameof(SpawnNew), respawnDelay);
        }
    }

    private void SpawnNew()
    {
        if (prefabToRespawn != null)
        {
            GameObject newObj = Instantiate(prefabToRespawn, originalPosition, originalRotation);
            Rigidbody rb = newObj.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.isKinematic = false;
                rb.useGravity = true;
            }
        }
    }

    private void OnDestroy()
    {
        if (grab != null)
            grab.selectEntered.RemoveListener(OnGrabbed);
    }
}