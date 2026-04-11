using UnityEngine;
using static PotMemory;

public class ContainerMemory : MonoBehaviour
{
    public bool hasSeed = false;
    public bool hasPeat = false;
    public bool stratified = false;
    public string seedType = null;
    public bool requiresStratification = false;

    public void AddSeed(string type, bool requires)
    {
        hasSeed = true;
        seedType = type;
        requiresStratification = requires;
        Debug.Log($"В контейнер добавлено семя: {type}, стратификация нужна: {requires}");
    }

    public void AddPeat()
    {
        hasPeat = true;
        Debug.Log("Добавлен болотный торф");
    }

    public void Stratify()
    {
        if (hasSeed && hasPeat && !stratified)
        {
            stratified = true;
            Debug.Log("Стратификация завершена");
        }
    }

    public bool TransferSeedToPot(PotMemory pot)
    {
        if (!hasSeed)
        {
            Debug.Log("В контейнере нет семени");
            return false;
        }
        if (requiresStratification && !stratified)
        {
            Debug.Log("Семечко ещё не прошло стратификацию!");
            return false;
        }
        if (pot == null)
        {
            Debug.Log("Нет горшка для посадки");
            return false;
        }
        if (!pot.hasSoilMix)
        {
            Debug.Log("В горшке неправильная почвенная смесь для этого растения");
            return false;
        }
        if (pot.hasSeed)
        {
            Debug.Log("В горшке уже есть семечко");
            return false;
        }

        // Проверка типа горшка
        if (seedType == "Cherry" || seedType == "Apple")
        {
            if (pot.potType != PotType.Large)
            {
                Debug.Log("Для деревьев нужен большой горшок");
                return false;
            }
        }
        else if (seedType == "Raspberry" || seedType == "Currant")
        {
            if (pot.potType != PotType.Medium)
            {
                Debug.Log("Для кустарников нужен средний горшок");
                return false;
            }
        }
        else
        {
            if (pot.potType != PotType.Small)
            {
                Debug.Log("Для трав и цветов нужен маленький горшок");
                return false;
            }
        }

        pot.AddSeed(seedType);
        Destroy(gameObject);
        Debug.Log($"Семечко {seedType} пересажено в горшок");
        return true;
    }

    private void OnCollisionEnter(Collision collision)
    {
        PotMemory pot = collision.gameObject.GetComponent<PotMemory>();
        if (pot != null)
        {
            TransferSeedToPot(pot);
        }
    }
}