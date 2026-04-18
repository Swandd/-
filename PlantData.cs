using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "NewPlant", menuName = "VR Garden/Plant Data")]
public class PlantData : ScriptableObject
{
    public string plantName;               // Название растения
    public string taskDescription;         // Описание для задания
    public Season season;                  // сезон
    public int dayToPlant;                 // День посадки
    public GameObject grownPlantPrefab;    // Модель взрослого растения
    public GameObject seedlingPrefab;      // Модель рассады
    public List<GardenAction> requiredActions;
    public AudioClip taskVoice;            // Озвучка задания
}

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