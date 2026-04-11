using UnityEngine;

public class SeedItem : MonoBehaviour
{
    public string seedType; // "Cherry", "Apple", "Raspberry", "Currant", "Iris", "Delphinium", "Dill", "Marigold", "Tulip"
    public bool requiresStratification = false; // для деревьев и кустарников true

    private void OnCollisionEnter(Collision collision)
    {
        // Попадание в контейнер
        ContainerMemory container = collision.gameObject.GetComponent<ContainerMemory>();
        if (container != null && !container.hasSeed)
        {
            container.AddSeed(seedType, requiresStratification);
            Destroy(gameObject);
            return;
        }

        // Попадание в горшок (только для трав, не требующих стратификации)
        PotMemory pot = collision.gameObject.GetComponent<PotMemory>();
        if (pot != null && !requiresStratification)
        {
            pot.AddSeed(seedType);
            Destroy(gameObject);
        }
        else if (pot != null && requiresStratification)
        {
            Debug.Log($"Семя {seedType} требует стратификации. Сначала поместите его в контейнер с торфом и в холодильник.");
        }
    }
}