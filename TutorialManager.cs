using UnityEngine;
using System.Collections.Generic;

public class TutorialManager : MonoBehaviour
{
    public static TutorialManager Instance;

    public List<string> requiredTasks;
    private HashSet<string> completedTasks = new HashSet<string>();
    public bool IsTutorialComplete { get; private set; }

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        requiredTasks = new List<string> { "Book", "SeedShelf", "SoilShelf", "PotShelf", "TrashCan", "Fridge", "Lamp", "GardenPlot" };
        UpdateTaskListUI();
    }

    public void CompleteTask(string taskName)
    {
        if (completedTasks.Contains(taskName)) return;
        completedTasks.Add(taskName);
        Debug.Log($"Задание выполнено: {taskName}");

        // Поощрение от Жу
        TalkingBug bug = FindObjectOfType<TalkingBug>();
        if (bug != null)
        {
            int index = requiredTasks.IndexOf(taskName);
            if (index >= 0)
                bug.SaySpecific(index);
        }

        UpdateTaskListUI();

        if (completedTasks.Count == requiredTasks.Count)
        {
            IsTutorialComplete = true;
            if (bug != null)
                bug.SaySpecific(requiredTasks.Count); // финальная фраза
            else
                Debug.Log("Обучение пройдено! Можешь идти спать.");
        }
    }

    private void UpdateTaskListUI()
    {
        string listText = "";
        foreach (string task in requiredTasks)
        {
            if (completedTasks.Contains(task))
                listText += $"✓ {task}\n";
            else
                listText += $"○ {task}\n";
        }
        Debug.Log("Прогресс обучения:\n" + listText);
    }
}