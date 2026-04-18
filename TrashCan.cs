using UnityEngine;

public class TrashCan : MonoBehaviour
{
    public AudioClip destroySound;

    private void OnTriggerEnter(Collider other)
    {
        // Игнорируем саму мусорку и её части
        if (other.CompareTag("TrashCan")) return;

        // Проверяем, что объект имеет Rigidbody (это игровой предмет, а не стена/пол)
        Rigidbody rb = other.GetComponent<Rigidbody>();
        if (rb == null) return;

        // Фильтр уничтожения
        bool isTrashable = other.GetComponent<PotMemory>() != null ||
                           other.GetComponent<ContainerMemory>() != null ||
                           other.GetComponent<SeedItem>() != null ||
                           other.GetComponent<SoilItem>() != null ||
                           //other.GetComponent<Tool>() != null ||
                           other.GetComponent<ToolLogic>() != null;

        if (!isTrashable) return;

        Debug.Log($"Мусорка удаляет: {other.name}");

        if (destroySound != null)
            AudioSource.PlayClipAtPoint(destroySound, transform.position);

        Destroy(other.gameObject);
    }
}