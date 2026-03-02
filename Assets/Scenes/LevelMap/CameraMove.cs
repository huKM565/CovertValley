using UnityEngine;

public class CameraMove : MonoBehaviour
{
    [Header("Настройки скорости")]
    public float scrollSpeed = 15f;
    public float edgeSize = 30f; // Размер зоны у края экрана в пикселях

    [Header("Ограничения по вертикали")]
    public float minY = -23f;
    public float maxY = 0f;

    void Update()
    {
        Vector3 pos = transform.position;
        float mousePosX = Input.mousePosition.x;
        float mousePosY = Input.mousePosition.y;

        // Проверка верхней границы экрана
        if (mousePosY >= Screen.height - edgeSize)
        {
            pos.y += scrollSpeed * Time.deltaTime;
        }
        // Проверка нижней границы экрана
        else if (mousePosY <= edgeSize)
        {
            pos.y -= scrollSpeed * Time.deltaTime;
        }

        // Ограничиваем движение (Clamp), чтобы не выходить за пределы
        pos.y = Mathf.Clamp(pos.y, minY, maxY);

        transform.position = pos;
    }
}
