using UnityEngine;

public class SoilItem : MonoBehaviour
{
    public SoilType soilType; // выберите в инспекторе: Chernozem, Sand, LimestoneMeal, ForestHumus, Charcoal, BogPeat, RiverSilt
    public int parts = 1;     // количество частей (для рецептов)

    private void OnCollisionEnter(Collision collision)
    {
        // Попадание в контейнер
        ContainerMemory container = collision.gameObject.GetComponent<ContainerMemory>();
        if (container != null)
        {
            if (soilType == SoilType.BogPeat)
            {
                container.AddPeat();
                Destroy(gameObject);
            }
            else
            {
                Debug.Log("В контейнер можно добавить только болотный торф!");
            }
            return;
        }

        // Попадание в горшок
        PotMemory pot = collision.gameObject.GetComponent<PotMemory>();
        if (pot != null)
        {
            pot.AddSoil(soilType, parts);
            Destroy(gameObject);
        }
    }
}