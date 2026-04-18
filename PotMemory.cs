using UnityEngine;
using System.Collections.Generic;

public enum PotType { Small, Medium, Large, Container }

public class PotMemory : MonoBehaviour
{
    public PotType potType;
    public bool hasSeed = false;
    public bool isHoleDug = false;
    public bool isWatered = false;
    public bool isReadyToPlant = false;
    public bool hasCorrectSoilMix = false;   
    public string plantType = null;

    private Dictionary<SoilType, int> soilMix = new Dictionary<SoilType, int>();

    // Добавление почвы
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
        Debug.Log($"Добавлена почва {type} в количестве {parts}");

        // Если тип растения уже известен, проверяем смесь
        if (!string.IsNullOrEmpty(plantType))
            hasCorrectSoilMix = VerifySoilMixForPlant(plantType);
    }

    // Копаем лунку совком
    public bool DigHole()
    {
        if (hasSeed)
        {
            Debug.Log("Нельзя копать лунку после посадки семени");
            return false;
        }
        if (soilMix.Count == 0)
        {
            Debug.Log("Сначала добавьте почву");
            return false;
        }
        isHoleDug = true;
        Debug.Log("Лунка выкопана совком");
        return true;
    }

    // Полив из бутылки
    public bool WaterSeedling()
    {
        if (!hasSeed)
        {
            Debug.Log("Сначала посадите семечко");
            return false;
        }
        if (isWatered)
        {
            Debug.Log("Уже полито");
            return false;
        }
        isWatered = true;
        Debug.Log("Горшок полит водой из бутылки");
        return true;
    }

    // Проверка почвы для конкретного растения
    private bool VerifySoilMixForPlant(string type)
    {
        var required = GetRequiredMix(type);
        if (required == null) return false;
        foreach (var req in required)
        {
            int current = soilMix.ContainsKey(req.Key) ? soilMix[req.Key] : 0;
            if (current != req.Value)
            {
                Debug.Log($"Ошибка: {req.Key} нужно {req.Value}, есть {current}");
                return false;
            }
        }
        return true;
    }

    // Рецепты для всех растений
    private Dictionary<SoilType, int> GetRequiredMix(string plantType)
    {
        var req = new Dictionary<SoilType, int>();
        switch (plantType)
        {
            case "Cherry":
                req[SoilType.Chernozem] = 2; req[SoilType.Sand] = 1; req[SoilType.LimestoneMeal] = 1; break;
            case "Apple":
                req[SoilType.Chernozem] = 3; req[SoilType.ForestHumus] = 1; req[SoilType.Charcoal] = 1; break;
            case "Raspberry":
                req[SoilType.ForestHumus] = 2; req[SoilType.BogPeat] = 1; req[SoilType.RiverSilt] = 1; break;
            case "Currant":
                req[SoilType.Chernozem] = 2; req[SoilType.ForestHumus] = 1; req[SoilType.Sand] = 1; break;
            case "Tulip":
                req[SoilType.Sand] = 2; req[SoilType.Chernozem] = 1; req[SoilType.LimestoneMeal] = 1; break;
            case "Iris":
                req[SoilType.Chernozem] = 1; req[SoilType.Sand] = 2; req[SoilType.LimestoneMeal] = 1; req[SoilType.Charcoal] = 1; break;
            case "Delphinium":
                req[SoilType.ForestHumus] = 2; req[SoilType.Chernozem] = 1; req[SoilType.Sand] = 1; req[SoilType.Charcoal] = 1; break;
            case "Dill":
                req[SoilType.Sand] = 1; req[SoilType.Chernozem] = 1; req[SoilType.ForestHumus] = 1; break;
            case "Marigold":
                req[SoilType.Chernozem] = 1; req[SoilType.Sand] = 1; break;
            default: return null;
        }
        return req;
    }

    // Добавление семени из контейнера (деревья/кустарники)
    public bool AddSeedFromContainer(string type)
    {
        if (hasSeed) { Debug.Log("Уже есть семя"); return false; }
        if (!VerifySoilMixForPlant(type)) { Debug.Log($"Почва не подходит для {type}"); return false; }
        if (!isHoleDug) { Debug.Log("Сначала выкопайте лунку"); return false; }
        plantType = type;
        hasSeed = true;
        hasCorrectSoilMix = true;
        Debug.Log($"Семя {type} добавлено из контейнера");
        return true;
    }

    // Добавление семени из семечка (травы)
    public bool AddSeedFromSeedItem(string type)
    {
        bool needsStrat = (type == "Cherry" || type == "Apple" || type == "Raspberry" || type == "Currant");
        if (needsStrat) { Debug.Log($"Семя {type} требует стратификации"); return false; }
        if (!VerifySoilMixForPlant(type)) { Debug.Log($"Почва не подходит для {type}"); return false; }
        if (!isHoleDug) { Debug.Log("Сначала выкопайте лунку"); return false; }
        plantType = type;
        hasSeed = true;
        hasCorrectSoilMix = true;
        Debug.Log($"Семя {type} посажено из семечка");
        return true;
    }

    public void Clear()
    {
        hasSeed = false;
        isHoleDug = false;
        isWatered = false;
        isReadyToPlant = false;
        hasCorrectSoilMix = false;
        plantType = null;
        soilMix.Clear();
    }
    private void OnCollisionEnter(Collision collision)
    {
        GardenPlot plot = collision.gameObject.GetComponent<GardenPlot>();
        if (plot != null)
        {
            bool success = plot.PlantSeedling(this);
            if (success) Destroy(gameObject);
        }
    }
}