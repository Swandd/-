using UnityEngine;
using System.Collections.Generic;

public class DayManager : MonoBehaviour
{
    public static DayManager Instance;

    public int currentDay = 1;
    public bool isDayCompleted = false;
    public List<PlantData> allPlants;
    public GardenPlot[] plots;

    public bool[] plotHasGrownPlant = new bool[9]; // для 9 участков

    private PlantData todaysPlant;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        // Загрузка дня
        if (PlayerPrefs.HasKey("CurrentDay"))
        {
            currentDay = PlayerPrefs.GetInt("CurrentDay");
            Debug.Log($"Загружен сохранённый день: {currentDay}");
        }
        else
        {
            PlayerPrefs.SetInt("CurrentDay", currentDay);
            PlayerPrefs.Save();
            Debug.Log($"Используется день из инспектора: {currentDay}");
        }

        // Загрузка состояния участков
        for (int i = 0; i < plotHasGrownPlant.Length; i++)
        {
            plotHasGrownPlant[i] = PlayerPrefs.GetInt($"PlotGrown_{i}", 0) == 1;
        }

        // Восстанавливаем взрослые растения на уже выращенных участках
        for (int i = 0; i < plots.Length; i++)
        {
            if (plots[i] != null && plotHasGrownPlant[i])
            {
                PlantData plant = allPlants.Find(p => p.dayToPlant == i + 2);
                if (plant != null && plant.grownPlantPrefab != null)
                {
                    Instantiate(plant.grownPlantPrefab, plots[i].transform.position + Vector3.up * 0.2f, Quaternion.identity);
                    plots[i].DisablePlot(); // отключаем сорняки и калитку
                }
            }
        }

        if (allPlants == null || allPlants.Count == 0)
        {
            Debug.LogError("DayManager: список allPlants не заполнен!");
            return;
        }

        if (currentDay == 1)
        {
            Debug.Log("День 1: обучение");
            isDayCompleted = true;
        }
        else
        {
            SetDailyTask();
        }
    }

    public void SetDailyTask()
    {
        todaysPlant = allPlants.Find(p => p.dayToPlant == currentDay);
        if (todaysPlant != null)
        {
            Debug.Log($"Задание дня {currentDay}: {todaysPlant.plantName}");

            int plotIndex = currentDay - 2;
            if (plotIndex >= 0 && plotIndex < plots.Length && plots[plotIndex] != null && !plotHasGrownPlant[plotIndex])
            {
                plots[plotIndex].AssignPlant(todaysPlant);
                plots[plotIndex].ActivatePlot();
                plots[plotIndex].gameObject.SetActive(true);
            }
        }
        isDayCompleted = false;
    }

    public void CompleteDay()
    {
        if (!isDayCompleted)
        {
            isDayCompleted = true;
            Debug.Log("Задание выполнено! Ложись спать.");
        }
    }

    public void Sleep()
    {
        if (currentDay == 1)
        {
            NextDay();
        }
        else if (currentDay >= 2 && currentDay <= 10)
        {
            if (isDayCompleted)
            {
                NextDay();
            }
            else
            {
                Debug.Log("Ты ещё не посадил сегодняшнее растение!");
            }
        }
        else
        {
            Debug.Log("Игра завершена! Спасибо за игру.");
        }
    }

    private void NextDay()
    {
        currentDay++;
        PlayerPrefs.SetInt("CurrentDay", currentDay);
        PlayerPrefs.Save();
        Debug.Log($"Переход на день {currentDay}");
    }

    public void MarkPlotAsGrown(int plotIndex)
    {
        if (plotIndex >= 0 && plotIndex < plotHasGrownPlant.Length && !plotHasGrownPlant[plotIndex])
        {
            plotHasGrownPlant[plotIndex] = true;
            PlayerPrefs.SetInt($"PlotGrown_{plotIndex}", 1);
            PlayerPrefs.Save();
        }
    }

    public AudioClip GetCurrentTaskVoice()
    {
        return todaysPlant != null ? todaysPlant.taskVoice : null;
    }
}