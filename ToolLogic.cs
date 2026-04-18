using UnityEngine;

public class ToolLogic : MonoBehaviour
{
    public enum ToolType { Trowel, WaterBottle }
    public ToolType toolType;

    private ToolRespawn respawn;

    void Start()
    {
        respawn = GetComponent<ToolRespawn>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        // Игнорируем столкновения с окружением
        if (collision.gameObject.CompareTag("Table") ||
            collision.gameObject.CompareTag("Wall") ||
            collision.gameObject.CompareTag("Floor"))
            return;

        PotMemory pot = collision.gameObject.GetComponent<PotMemory>();
        if (pot != null)
        {
            bool success = false;
            if (toolType == ToolType.Trowel)
                success = pot.DigHole();
            else if (toolType == ToolType.WaterBottle)
                success = pot.WaterSeedling();

            if (success && respawn != null)
                respawn.MarkUsed();
            return;
        }

        ContainerMemory container = collision.gameObject.GetComponent<ContainerMemory>();
        if (container != null && toolType == ToolType.WaterBottle)
        {
            bool success = container.Water();
            if (success && respawn != null)
                respawn.MarkUsed();
        }
    }
}