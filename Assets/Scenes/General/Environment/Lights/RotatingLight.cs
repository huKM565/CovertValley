using UnityEngine;

public class RotatingLight : MonoBehaviour
{
    [Header("Орбита")]
    public Transform pivot;
    public float radius = 2f;
    public float speed = 90f;

    [Header("Погрешность")]
    public float radiusVariance = 0.6f;
    public float speedVariance = 40f;

    [Header("Случайный радиус")]
    public float radiusChangeSpeed = 2f;

    private float _angle;
    private float _actualSpeed;
    private float _currentRadius;
    private float _targetRadius;

    private void Start()
    {
        _actualSpeed = speed + Random.Range(-speedVariance, speedVariance);
        _currentRadius = radius;
        _targetRadius = RandomRadius();
    }

    private void Update()
    {
        if (pivot == null) return;

        _angle += _actualSpeed * Time.deltaTime;

        _currentRadius = Mathf.MoveTowards(_currentRadius, _targetRadius, radiusChangeSpeed * Time.deltaTime);
        if (Mathf.Approximately(_currentRadius, _targetRadius))
            _targetRadius = RandomRadius();

        float rad = _angle * Mathf.Deg2Rad;
        transform.position = pivot.position + new Vector3(
            Mathf.Cos(rad) * _currentRadius,
            Mathf.Sin(rad) * _currentRadius,
            0f
        );
    }

    private float RandomRadius() => radius + Random.Range(-radiusVariance, radiusVariance);
}
