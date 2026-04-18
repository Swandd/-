using UnityEngine;
using TMPro;

public class GrowLamp : MonoBehaviour
{
    public GameObject interiorZone;
    public TMP_Text statusText;
    private PotMemory currentPot;
    private bool isProcessing = false;
    private float exitTimer = 0f;

    void Start()
    {
        if (statusText != null) statusText.text = "Фитолампа";
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isProcessing) return;
        PotMemory pot = other.GetComponent<PotMemory>();
        if (pot != null)
        {
            if (pot.hasSeed && pot.hasCorrectSoilMix && !pot.isReadyToPlant)
            {
                currentPot = pot;
                exitTimer = 0f;
                if (statusText != null) statusText.text = "Закройте дверцу";
                Debug.Log("Горшок принят фитолампой");
            }
            else if (pot.isReadyToPlant)
            {
                // Рассада уже готова
                if (statusText != null) statusText.text = "Уже готова";
                Debug.Log("Рассада уже готова, обработка не требуется");
                // Не запоминаем как currentPot
            }
            else
            {
                if (statusText != null) statusText.text = "Ошибка";
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (currentPot != null && other.GetComponent<PotMemory>() == currentPot)
        {
            exitTimer = 0.5f;
        }
    }

    private void Update()
    {
        if (exitTimer > 0f)
        {
            exitTimer -= Time.deltaTime;
            if (exitTimer <= 0f && !isProcessing)
            {
                currentPot = null;
                if (statusText != null) statusText.text = "Готова к работе";
            }
        }
    }

    public void CloseDoor()
    {
        Debug.Log($"CloseDoor вызван, currentPot={(currentPot != null ? "есть" : "null")}");
        if (currentPot == null && interiorZone != null)
        {
            Collider[] hits = Physics.OverlapBox(interiorZone.transform.position,
                interiorZone.GetComponent<BoxCollider>().bounds.extents);
            foreach (var hit in hits)
            {
                PotMemory pot = hit.GetComponent<PotMemory>();
                if (pot != null && pot.hasSeed && pot.hasCorrectSoilMix && !pot.isReadyToPlant)
                {
                    currentPot = pot;
                    Debug.Log("Горшок найден повторно");
                    break;
                }
            }
        }
        if (currentPot == null)
        {
            if (statusText != null) statusText.text = "Нет горшка";
            return;
        }
        if (currentPot.isReadyToPlant)
        {
            if (statusText != null) statusText.text = "Уже готова";
            Debug.Log("Рассада уже готова, повторный запуск не нужен");
            return;
        }
        if (isProcessing) return;
        isProcessing = true;
        exitTimer = 0f;
        if (statusText != null) statusText.text = "Ждите...";
        Invoke(nameof(Finish), 5f);
    }

    private void Finish()
    {
        if (currentPot != null)
        {
            currentPot.isReadyToPlant = true;
            Debug.Log("Рассада готова к посадке");
            if (statusText != null) statusText.text = "Готово!";
        }
        isProcessing = false;
    }

    public void OpenDoor()
    {
        if (!isProcessing)
        {
            currentPot = null;
            exitTimer = 0f;
            if (statusText != null) statusText.text = "Готова к работе";
        }
    }
}