using UnityEngine;

public class ContainerMemory : MonoBehaviour
{
    public bool hasSeed = false;
    public bool hasPeat = false;
    public bool stratified = false;
    public bool isWatered = false;
    public string seedType = null;
    public bool requiresStratification = false;

    public void AddSeed(string type, bool requires)
    {
        hasSeed = true;
        seedType = type;
        requiresStratification = requires;
        Debug.Log($"В контейнер добавлено семя: {type}");
    }

    public void AddPeat()
    {
        hasPeat = true;
        Debug.Log("Добавлен болотный торф");
    }

    public bool Water()
    {
        if (!hasSeed || !hasPeat)
        {
            Debug.Log("Сначала добавьте семя и торф");
            return false;
        }
        if (isWatered)
        {
            Debug.Log("Уже полито");
            return false;
        }
        isWatered = true;
        Debug.Log("Контейнер полит водой");
        return true;
    }

    public void Stratify()
    {
        if (hasSeed && hasPeat && isWatered && !stratified)
        {
            stratified = true;
            Debug.Log("Стратификация завершена");
        }
        else
        {
            Debug.Log("Не хватает семени, торфа или полива");
        }
    }

    public bool TransferSeedToPot(PotMemory pot)
    {
        if (!stratified) { Debug.Log("Семя не прошло стратификацию"); return false; }
        if (!pot.AddSeedFromContainer(seedType)) return false;
        Destroy(gameObject);
        Debug.Log($"Семя {seedType} пересажено в горшок");
        return true;
    }

    private void OnCollisionEnter(Collision collision)
    {
        PotMemory pot = collision.gameObject.GetComponent<PotMemory>();
        if (pot != null) TransferSeedToPot(pot);
    }
}