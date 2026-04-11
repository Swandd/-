using UnityEngine;
using System.Collections.Generic;

public enum PotType { Small, Medium, Large, Container }

public class PotMemory : MonoBehaviour
{
    public PotType potType;
    public bool hasSeed = false;
    public bool hasSoilMix = false;
    public string plantType = null;
    private Dictionary<SoilType, int> soilMix = new Dictionary<SoilType, int>();

    public void AddSoil(SoilType type, int parts)
    {
        if (hasSeed)
        {
            Debug.Log("Нельзя добавлять почву после посадки семени");
            return;
        }
        if (soilMix.ContainsKey(type))
            soilMix[type] += parts;
        else
            soilMix[type] = parts;
        CheckSoilMix();
    }

    private void CheckSoilMix()
    {
        if (string.IsNullOrEmpty(plantType))
        {
            hasSoilMix = false;
            return;
        }

        switch (plantType)
        {
            case "Cherry": // Вишня
                hasSoilMix = GetSoilCount(SoilType.Chernozem) >= 2 &&
                             GetSoilCount(SoilType.Sand) >= 1 &&
                             GetSoilCount(SoilType.LimestoneMeal) >= 1;
                break;
            case "Apple": // Яблоня
                hasSoilMix = GetSoilCount(SoilType.Chernozem) >= 3 &&
                             GetSoilCount(SoilType.ForestHumus) >= 1 &&
                             GetSoilCount(SoilType.Charcoal) >= 1;
                break;
            case "Raspberry": // Малина
                hasSoilMix = GetSoilCount(SoilType.ForestHumus) >= 2 &&
                             GetSoilCount(SoilType.BogPeat) >= 1 &&
                             GetSoilCount(SoilType.RiverSilt) >= 1;
                break;
            case "Currant": // Смородина
                hasSoilMix = GetSoilCount(SoilType.Chernozem) >= 2 &&
                             GetSoilCount(SoilType.ForestHumus) >= 1 &&
                             GetSoilCount(SoilType.Sand) >= 1;
                break;
            case "Tulip": // Тюльпаны
                hasSoilMix = GetSoilCount(SoilType.Sand) >= 2 &&
                             GetSoilCount(SoilType.Chernozem) >= 1 &&
                             GetSoilCount(SoilType.LimestoneMeal) >= 1;
                break;
            case "Iris": // Ирисы
                hasSoilMix = GetSoilCount(SoilType.Chernozem) >= 1 &&
                             GetSoilCount(SoilType.Sand) >= 2 &&
                             GetSoilCount(SoilType.LimestoneMeal) >= 1 &&
                             GetSoilCount(SoilType.Charcoal) >= 1;
                break;
            case "Delphinium": // Дельфиниум
                hasSoilMix = GetSoilCount(SoilType.ForestHumus) >= 2 &&
                             GetSoilCount(SoilType.Chernozem) >= 1 &&
                             GetSoilCount(SoilType.Sand) >= 1 &&
                             GetSoilCount(SoilType.Charcoal) >= 1;
                break;
            case "Dill": // Укроп
                hasSoilMix = GetSoilCount(SoilType.Sand) >= 1 &&
                             GetSoilCount(SoilType.Chernozem) >= 1 &&
                             GetSoilCount(SoilType.ForestHumus) >= 1;
                break;
            case "Marigold": // Бархатцы
                hasSoilMix = GetSoilCount(SoilType.Chernozem) >= 1 &&
                             GetSoilCount(SoilType.Sand) >= 1;
                break;
            default:
                hasSoilMix = false;
                break;
        }

        if (hasSoilMix)
            Debug.Log($"Правильная почвенная смесь для {plantType}");
        else
            Debug.Log($"Неправильная смесь для {plantType}");
    }

    private int GetSoilCount(SoilType type)
    {
        return soilMix.ContainsKey(type) ? soilMix[type] : 0;
    }

    public void AddSeed(string type)
    {
        // Проверка необходимости стратификации
        bool needsStrat = (type == "Cherry" || type == "Apple" || type == "Raspberry" || type == "Currant");
        if (needsStrat)
        {
            Debug.Log($"Семя {type} требует стратификации. Используйте контейнер.");
            return;
        }
        if (!hasSoilMix)
        {
            Debug.Log("Сначала подготовьте правильную почву!");
            return;
        }
        if (hasSeed)
        {
            Debug.Log("В горшке уже есть семечко");
            return;
        }

        // Проверка типа горшка
        if ((type == "Cherry" || type == "Apple") && potType != PotType.Large)
        {
            Debug.Log("Для деревьев нужен большой горшок");
            return;
        }
        if ((type == "Raspberry" || type == "Currant") && potType != PotType.Medium)
        {
            Debug.Log("Для кустарников нужен средний горшок");
            return;
        }
        if ((type == "Iris" || type == "Delphinium" || type == "Dill" || type == "Marigold" || type == "Tulip") && potType != PotType.Small)
        {
            Debug.Log("Для трав и цветов нужен маленький горшок");
            return;
        }

        plantType = type;
        hasSeed = true;
        Debug.Log($"В горшок добавлено семя: {type}");
    }

    public void Clear()
    {
        hasSeed = false;
        hasSoilMix = false;
        plantType = null;
        soilMix.Clear();
    }
}