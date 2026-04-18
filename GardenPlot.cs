using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class GardenPlot : MonoBehaviour
{
    [Header("Настройки")]
    public int plotIndex;
    public GameObject weedPrefab;
    public int weedsToRemove = 5;
    public GameObject gate;
    public PlantData assignedPlant;

    public bool isWeedsCleared = false;
    public bool isTilled = false;
    public bool isHoleDug = false;
    public bool isPlanted = false;
    public bool isWatered = false;
    public bool isActive = false;

    private int weedsRemoved = 0;
    private GameObject[] weeds;
    private GameObject currentPlant;
    private bool isGrown = false;

    void Start()
    {
        // Калитка закрыта
        if (gate != null)
        {
            Gate gateScript = gate.GetComponent<Gate>();
            if (gateScript != null) gateScript.Close();
        }

        // Проверяем, выросло ли уже растение
        if (DayManager.Instance != null && DayManager.Instance.plotHasGrownPlant[plotIndex])
        {
            isGrown = true;
            DisablePlot();
            return;
        }

        // Создаём сорняки
        if (weedPrefab != null)
        {
            BoxCollider col = GetComponent<BoxCollider>();
            if (col != null)
            {
                Bounds bounds = col.bounds;
                float padding = 0.3f;
                weeds = new GameObject[weedsToRemove];
                for (int i = 0; i < weedsToRemove; i++)
                {
                    float x = Random.Range(bounds.min.x + padding, bounds.max.x - padding);
                    float z = Random.Range(bounds.min.z + padding, bounds.max.z - padding);
                    Vector3 pos = new Vector3(x, bounds.min.y + 0.1f, z);
                    GameObject weed = Instantiate(weedPrefab, pos, Quaternion.identity);

                    // Принудительно включаем видимость
                    MeshRenderer mr = weed.GetComponent<MeshRenderer>();
                    if (mr != null) mr.enabled = true;
                    else Debug.LogWarning("У сорняка нет MeshRenderer!");

                    // Настройка физики
                    Rigidbody rb = weed.GetComponent<Rigidbody>();
                    if (rb != null)
                    {
                        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
                        rb.useGravity = true;
                    }

                    // Отключаем взаимодействие (неактивный участок)
                    XRGrabInteractable grab = weed.GetComponent<XRGrabInteractable>();
                    if (grab != null) grab.enabled = false;
                    Weed weedScript = weed.GetComponent<Weed>();
                    if (weedScript != null) weedScript.enabled = false;

                    weeds[i] = weed;
                }
            }
            else Debug.LogError("У участка нет BoxCollider!");
        }
        else Debug.LogError("WeedPrefab не назначен!");
    }

    public void ActivatePlot()
    {
        if (isGrown) return;
        isActive = true;
        if (gate != null)
        {
            Gate gateScript = gate.GetComponent<Gate>();
            if (gateScript != null) gateScript.Open();
        }
        if (weeds != null)
        {
            foreach (GameObject weed in weeds)
            {
                if (weed != null)
                {
                    XRGrabInteractable grab = weed.GetComponent<XRGrabInteractable>();
                    if (grab != null) grab.enabled = true;
                    Weed weedScript = weed.GetComponent<Weed>();
                    if (weedScript != null)
                    {
                        weedScript.parentPlot = this;
                        weedScript.enabled = true;
                    }
                }
            }
        }
        Debug.Log($"Участок {plotIndex} активирован");
    }

    public void DisablePlot()
    {
        if (weeds != null)
        {
            foreach (GameObject weed in weeds)
                if (weed != null) Destroy(weed);
        }
        if (gate != null)
        {
            Gate gateScript = gate.GetComponent<Gate>();
            if (gateScript != null) gateScript.Close();
        }
        isActive = false;
    }

    public void RemoveWeed()
    {
        weedsRemoved++;
        if (weedsRemoved >= weedsToRemove)
            isWeedsCleared = true;
    }

    public bool TillSoil()
    {
        if (!isActive) { Debug.Log("Участок не активен"); return false; }
        if (!isWeedsCleared) { Debug.Log("Сначала удалите все сорняки"); return false; }
        if (isTilled) { Debug.Log("Земля уже взрыхлена"); return false; }
        isTilled = true;
        Debug.Log("Земля взрыхлена");
        return true;
    }

    public bool DigHole()
    {
        if (!isActive) { Debug.Log("Участок не активен"); return false; }
        if (!isTilled) { Debug.Log("Сначала взрыхлите землю"); return false; }
        if (isHoleDug) { Debug.Log("Яма уже выкопана"); return false; }
        isHoleDug = true;
        Debug.Log("Яма выкопана");
        return true;
    }

    public bool Water()
    {
        if (!isActive) { Debug.Log("Участок не активен"); return false; }
        if (!isPlanted) { Debug.Log("Сначала посадите рассаду"); return false; }
        if (isWatered) { Debug.Log("Уже полито"); return false; }
        isWatered = true;
        Debug.Log("Полив выполнен, через 3 секунды растение вырастет");
        Invoke(nameof(GrowPlant), 3f);
        return true;
    }

    public bool PlantSeedling(PotMemory pot)
    {
        if (!isActive) return false;
        if (!isHoleDug) { Debug.Log("Сначала выкопайте яму"); return false; }
        if (isPlanted) return false;
        if (pot == null || !pot.hasSeed) return false;
        isPlanted = true;
        if (assignedPlant != null && assignedPlant.seedlingPrefab != null)
            currentPlant = Instantiate(assignedPlant.seedlingPrefab, transform.position + Vector3.up * 0.2f, Quaternion.identity);
        pot.Clear();
        return true;
    }

    

    private void GrowPlant()
    {
        if (assignedPlant != null && assignedPlant.grownPlantPrefab != null)
        {
            if (currentPlant != null) Destroy(currentPlant);
            Instantiate(assignedPlant.grownPlantPrefab, transform.position + Vector3.up * 0.2f, Quaternion.identity);
        }
        DayManager.Instance.CompleteDay();
        DayManager.Instance.MarkPlotAsGrown(plotIndex);
        isGrown = true;
        DisablePlot();
    }

    public void AssignPlant(PlantData plant)
    {
        assignedPlant = plant;
    }
}