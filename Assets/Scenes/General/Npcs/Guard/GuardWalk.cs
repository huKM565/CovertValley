using UnityEngine;
using System.Collections.Generic;

public class GuardWalk : MonoBehaviour
{
    public List<Transform> waypoints; // Сюда в инспекторе перетащи свои Point1, Point2...
    public float speed = 2f;
    public float waitTime = 1.5f;    // Пауза на точке

    private int _currentPointIndex = 0;
    private bool _isWaiting = false;

    void Update()
    {
        if (waypoints.Count == 0 || _isWaiting) return;

        // Определяем текущую цель
        Transform target = waypoints[_currentPointIndex];

        // Двигаем охранника к цели
        transform.position = Vector2.MoveTowards(transform.position, target.position, speed * Time.deltaTime);

        // Поворачиваем фонарик (и охранника) в сторону движения
        Vector3 direction = target.position - transform.position;
        if (direction != Vector3.zero)
        {
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        }

        // Проверяем, дошел ли он до точки
        if (Vector2.Distance(transform.position, target.position) < 0.1f)
        {
            StartCoroutine(WaitAtPoint());
        }
    }

    System.Collections.IEnumerator WaitAtPoint()
    {
        _isWaiting = true;
        yield return new WaitForSeconds(waitTime + new System.Random().Next(0, (int) waitTime));
        
        // Переходим к следующей точке (зациклено)
        _currentPointIndex = (_currentPointIndex + 1) % waypoints.Count;
        _isWaiting = false;
    }
}
