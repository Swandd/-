using UnityEngine;
using System.Collections.Generic;

// Этот атрибут создаст пункт меню "VR Garden/Plant Data" в окне Project
[CreateAssetMenu(fileName = "NewPlant", menuName = "VR Garden/Plant Data")]
public class PlantData : ScriptableObject
{
    public string plantName;          // "Вишня"
    public string taskDescription;    // "Весеннее дерево с красными плодами"
    public Season season;             // Spring, Summer, Autumn
    public int dayToPlant;            // день посадки (2..10)
    public GameObject grownPlantPrefab; // модель взрослого растения
    public List<GardenAction> requiredActions; // список действий для посадки
    public AudioClip taskVoice;
}

// Эти перечисления (enum) нужны для удобного выбора параметров в инспекторе
public enum Season { Spring, Summer, Autumn }

public enum GardenAction
{
    RemoveWeeds,
    TillSoil,
    DigHole,
    AddFertilizer,
    PlantSeedling,
    Water
}