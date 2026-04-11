using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class Book : MonoBehaviour
{
    public GameObject bookCanvas; // сюда перетащим BookCanvas

    void Start()
    {
        // Убедимся, что Canvas изначально скрыт
        if (bookCanvas != null)
            bookCanvas.SetActive(false);
    }

    // Вызывается при нажатии на книгу
    public void OpenBook()
    {
        if (bookCanvas != null)
            bookCanvas.SetActive(true);
    }

    // Вызывается при нажатии на кнопку закрытия
    public void CloseBook()
    {
        if (bookCanvas != null)
            bookCanvas.SetActive(false);
    }
}