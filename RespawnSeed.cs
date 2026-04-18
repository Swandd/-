using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class RespawnSeed : MonoBehaviour
{
    public GameObject seedPrefab;
    public float respawnDelay = 0.2f;

    private Vector3 originalPosition;
    private Quaternion originalRotation;
    private XRGrabInteractable grab;
    private bool isRespawning = false;

    void Start()
    {
        originalPosition = transform.position;
        originalRotation = transform.rotation;

        grab = GetComponent<XRGrabInteractable>();
        if (grab != null)
            grab.selectEntered.AddListener(OnGrabbed);
        else
            Debug.LogError("RespawnSeed: XRGrabInteractable not found!");
    }

    private void OnGrabbed(SelectEnterEventArgs args)
    {
        if (isRespawning) return;
        isRespawning = true;
        Invoke(nameof(SpawnNew), respawnDelay);
    }

    private void SpawnNew()
    {
        if (seedPrefab == null)
        {
            Debug.LogError("RespawnSeed: seedPrefab is null!");
            isRespawning = false;
            return;
        }

        GameObject newSeed = Instantiate(seedPrefab, originalPosition, originalRotation);

        // ������������� ����������� ������ ������ �������
        Rigidbody rb = newSeed.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = false;
            rb.useGravity = true;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
        else
        {
            Debug.LogWarning("RespawnSeed: ����� ������� �� ����� Rigidbody!");
        }

        // ����������, ��� ��������� �� �������
        Collider col = newSeed.GetComponent<Collider>();
        if (col != null)
            col.isTrigger = false;

        isRespawning = false;
    }

    private void OnDestroy()
    {
        if (grab != null)
            grab.selectEntered.RemoveListener(OnGrabbed);
    }
}