using System.Collections.Generic;
using UnityEngine;

public class MovingLight : MonoBehaviour
{
    public enum Mode { Orbit, Patrol }

    [Header("Mode")]
    public Mode mode = Mode.Orbit;

    [Header("Orbit")]
    public Transform orbitCenter;
    public float orbitRadius = 3f;
    public float orbitSpeed = 60f; // degrees per second
    [SerializeField] private float _startAngle = 0f;

    [Header("Patrol")]
    public List<Transform> waypoints;
    public float patrolSpeed = 2f;
    public float waitTime = 0.5f;

    private float _currentAngle;
    private int _waypointIndex;
    private bool _isWaiting;

    void Start()
    {
        _currentAngle = _startAngle;

        if (mode == Mode.Orbit && orbitCenter != null)
        {
            float rad = _currentAngle * Mathf.Deg2Rad;
            transform.position = orbitCenter.position + new Vector3(
                Mathf.Cos(rad) * orbitRadius,
                Mathf.Sin(rad) * orbitRadius,
                0f
            );
        }
    }

    void Update()
    {
        if (mode == Mode.Orbit)
            UpdateOrbit();
        else
            UpdatePatrol();
    }

    void UpdateOrbit()
    {
        if (orbitCenter == null) return;

        _currentAngle += orbitSpeed * Time.deltaTime;
        if (_currentAngle >= 360f) _currentAngle -= 360f;

        float rad = _currentAngle * Mathf.Deg2Rad;
        transform.position = orbitCenter.position + new Vector3(
            Mathf.Cos(rad) * orbitRadius,
            Mathf.Sin(rad) * orbitRadius,
            0f
        );
    }

    void UpdatePatrol()
    {
        if (waypoints == null || waypoints.Count == 0 || _isWaiting) return;

        Transform target = waypoints[_waypointIndex];
        transform.position = Vector2.MoveTowards(transform.position, target.position, patrolSpeed * Time.deltaTime);

        if (Vector2.Distance(transform.position, target.position) < 0.05f)
            StartCoroutine(AdvanceWaypoint());
    }

    System.Collections.IEnumerator AdvanceWaypoint()
    {
        _isWaiting = true;
        yield return new WaitForSeconds(waitTime);
        _waypointIndex = (_waypointIndex + 1) % waypoints.Count;
        _isWaiting = false;
    }

#if UNITY_EDITOR
    void OnDrawGizmosSelected()
    {
        if (mode == Mode.Orbit && orbitCenter != null)
        {
            Gizmos.color = new Color(1f, 1f, 0f, 0.4f);
            DrawCircle(orbitCenter.position, orbitRadius);
        }

        if (mode == Mode.Patrol && waypoints != null)
        {
            Gizmos.color = new Color(1f, 0.5f, 0f, 0.8f);
            for (int i = 0; i < waypoints.Count; i++)
            {
                if (waypoints[i] == null) continue;
                Gizmos.DrawSphere(waypoints[i].position, 0.15f);
                if (i + 1 < waypoints.Count && waypoints[i + 1] != null)
                    Gizmos.DrawLine(waypoints[i].position, waypoints[i + 1].position);
            }
        }
    }

    static void DrawCircle(Vector3 center, float radius)
    {
        int steps = 36;
        Vector3 prev = center + new Vector3(radius, 0f, 0f);
        for (int i = 1; i <= steps; i++)
        {
            float angle = i * 360f / steps * Mathf.Deg2Rad;
            Vector3 next = center + new Vector3(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius, 0f);
            Gizmos.DrawLine(prev, next);
            prev = next;
        }
    }
#endif
}
