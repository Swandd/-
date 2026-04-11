using UnityEngine;
using System.Collections.Generic;

public class DayManager : MonoBehaviour
{
    public static DayManager Instance;

    public int currentDay = 1;
    public List<PlantData> allPlants;
    public GardenPlot[] plots;

    private PlantData todaysPlant;
    private bool isDayCompleted = false;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        if (allPlants == null || allPlants.Count == 0)
        {
            Debug.LogError("DayManager: список allPlants не заполнен!");
            return;
        }

        if (currentDay == 1)
        {
            Debug.Log("День 1: обучение");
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
            if (todaysPlant.taskVoice == null)
                Debug.LogWarning($"У {todaysPlant.plantName} нет аудио (taskVoice)");

            int plotIndex = currentDay - 2;
            if (plotIndex >= 0 && plotIndex < plots.Length)
            {
                plots[plotIndex].gameObject.SetActive(true);
                plots[plotIndex].AssignPlant(todaysPlant);
            }
        }
        else
        {
            Debug.LogError($"Нет растения с dayToPlant = {currentDay}. Проверьте PlantData.");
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
            if (TutorialManager.Instance != null && TutorialManager.Instance.IsTutorialComplete)
            {
                NextDay();
            }
            else
            {
                Debug.Log("Сначала выполни все задания обучения!");
            }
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
    }

    private void NextDay()
    {
        currentDay++;
        if (currentDay <= 10)
        {
            SetDailyTask();
        }
        else
        {
            Debug.Log("Поздравляю! Ты вырастил все растения!");
        }
    }

    public AudioClip GetCurrentTaskVoice()
    {
        if (todaysPlant != null)
            return todaysPlant.taskVoice;
        else
            return null;
    }
}