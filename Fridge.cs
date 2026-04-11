using UnityEngine;
using TMPro;

public class Fridge : MonoBehaviour
{
    public GameObject interiorZone;   // зона-триггер внутри холодильника
    public TMP_Text statusText; // Переменная для вашего текста
    private ContainerMemory currentContainer;
    private bool isProcessing = false;


    void Start()
    {
        if (statusText != null) statusText.text = "Готов к работе";
    }

    private void OnTriggerEnter(Collider other)
    {
        ContainerMemory container = other.GetComponent<ContainerMemory>();
        PotMemory pot = other.GetComponent<PotMemory>(); // проверяем, не горшок ли это

        // Принимаем только объекты, у которых есть ContainerMemory и нет PotMemory
        if (container != null && pot == null)
        {
            Debug.Log($"Контейнер найден: hasSeed={container.hasSeed}, hasPeat={container.hasPeat}, stratified={container.stratified}");
            if (container.hasSeed && container.hasPeat && !container.stratified)
            {
                currentContainer = container;
                if (statusText != null) statusText.text = "Закройте дверцу";
                Debug.Log("Контейнер готов к стратификации");
            }
            else
            {
                if (statusText != null) statusText.text = "Ошибка: не хватает семени или торфа";
                Debug.Log("Контейнер не готов");
            }
        }
        else
        {
            if (statusText != null) statusText.text = "Ошибка: это не контейнер";
            Debug.Log("Объект не является контейнером (или это горшок)");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        // Если контейнер вышел, но процесс ещё не начался, сбрасываем только если это точно наш контейнер
        if (!isProcessing && currentContainer != null && other.GetComponent<ContainerMemory>() == currentContainer)
        {
            currentContainer = null;
            if (statusText != null) statusText.text = "Готов к работе";
            Debug.Log("Контейнер покинул холодильник");
        }
    }

    public void CloseDoor()
    {
        Debug.Log("CloseDoor вызван");

        // Если ссылка потеряна, но контейнер всё ещё внутри зоны – найдём его заново
        if (currentContainer == null && interiorZone != null)
        {
            Collider[] hits = Physics.OverlapBox(interiorZone.transform.position,
                interiorZone.GetComponent<BoxCollider>().bounds.extents);
            foreach (var hit in hits)
            {
                ContainerMemory cont = hit.GetComponent<ContainerMemory>();
                if (cont != null && cont.hasSeed && cont.hasPeat && !cont.stratified)
                {
                    currentContainer = cont;
                    Debug.Log("Контейнер найден повторно при закрытии дверцы");
                    break;
                }
            }
        }

        if (currentContainer == null)
        {
            Debug.Log("Нет контейнера в холодильнике");
            if (statusText != null) statusText.text = "Нет контейнера";
            return;
        }

        if (isProcessing)
        {
            Debug.Log("Уже в процессе стратификации");
            return;
        }

        Debug.Log("Начинаем стратификацию");
        isProcessing = true;
        if (statusText != null) statusText.text = "Ждите...";
        Invoke(nameof(Finish), 5f);
    }

    private void Finish()
    {
        if (currentContainer != null)
        {
            currentContainer.Stratify();
            Debug.Log("Стратификация завершена");
            if (statusText != null) statusText.text = "Готово!";
        }
        isProcessing = false;
        // Не обнуляем currentContainer, чтобы игрок мог забрать контейнер
    }

    public void OpenDoor()
    {
        Debug.Log("OpenDoor вызван");
        if (!isProcessing && currentContainer == null)
        {
            if (statusText != null) statusText.text = "Готов к работе";
        }
    }
}