using UnityEngine;

public class SeedItem : MonoBehaviour
{
    public string seedType; // "Cherry", "Apple", "Raspberry", "Currant", "Iris", "Delphinium", "Dill", "Marigold", "Tulip"
    public bool requiresStratification = false; // для деревьев и кустарников true

    private void OnCollisionEnter(Collision collision)
    {
        ContainerMemory container = collision.gameObject.GetComponent<ContainerMemory>();
        if (container != null && !container.hasSeed)
        {
            container.AddSeed(seedType, requiresStratification);
            Destroy(gameObject);
            return;
        }
        PotMemory pot = collision.gameObject.GetComponent<PotMemory>();
        if (pot != null && pot.AddSeedFromSeedItem(seedType))
            Destroy(gameObject);
    }
}