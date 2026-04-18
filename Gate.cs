using UnityEngine;

public class Gate : MonoBehaviour
{
    public Transform hingePoint;   
    public float openAngle = 90f;  // угол открытия
    private bool isOpen = false;

    void Start()
    {
        // При старте закрываем калитку
        //Close();
    }

    public void Open()
    {
        if (isOpen) return;
        if (hingePoint != null)
            hingePoint.localRotation = Quaternion.Euler(0, openAngle, 0);
        isOpen = true;
        Debug.Log("Калитка открыта");
    }

    public void Close()
    {
        if (!isOpen && hingePoint != null && hingePoint.localRotation.eulerAngles.y == 0)
            return;
        if (hingePoint != null)
            hingePoint.localRotation = Quaternion.identity;
        isOpen = false;
        Debug.Log("Калитка закрыта");
    }
}