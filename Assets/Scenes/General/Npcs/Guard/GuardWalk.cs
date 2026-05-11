using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class GuardWalk : MonoBehaviour
{
    public List<Transform> waypoints;
    public float speed = 2f;
    public float speedVariance = 0.5f;
    public float waitTime = 1.5f;
    public float waitTimeVariance = 0.5f;

    [Header("Sprites")]
    public SpriteRenderer spriteRenderer;
    public Sprite spriteForward;
    public Sprite spriteBack;
    public Sprite spriteLeft;
    public Sprite spriteRight;

    [Header("Bob")]
    public float bobHeight = 0.05f;
    public float bobSpeed = 8f;

    private int _currentPointIndex;
    private bool _isWaiting;
    private Transform _spriteTransform;
    private float _bobTimer;
    private bool _isHorizontal;
    private float _actualSpeed;

    void Start()
    {
        _spriteTransform = spriteRenderer.transform;
        spriteRenderer.sprite = spriteForward;
        _actualSpeed = speed + Random.Range(-speedVariance, speedVariance);
    }

    void Update()
    {
        if (waypoints.Count == 0 || _isWaiting) return;

        Transform target = waypoints[_currentPointIndex];
        transform.position = Vector2.MoveTowards(transform.position, target.position, _actualSpeed * Time.deltaTime);

        Vector3 direction = target.position - transform.position;
        if (direction != Vector3.zero)
        {
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
            _spriteTransform.rotation = Quaternion.identity;

            Vector3 dir = direction.normalized;
            if (Mathf.Abs(dir.x) > Mathf.Abs(dir.y))
            {
                spriteRenderer.sprite = dir.x > 0 ? spriteRight : spriteLeft;
                _isHorizontal = true;
            }
            else
            {
                spriteRenderer.sprite = dir.y > 0 ? spriteForward : spriteBack;
                _isHorizontal = false;
            }

            _bobTimer += Time.deltaTime * bobSpeed;
            _spriteTransform.localPosition = new Vector3(0, Mathf.Sin(_bobTimer) * bobHeight, 0);
        }

        if (Vector2.Distance(transform.position, target.position) < 0.1f)
            StartCoroutine(WaitAtPoint());
    }

    IEnumerator WaitAtPoint()
    {
        _isWaiting = true;
        float actualWait = waitTime + Random.Range(-waitTimeVariance, waitTimeVariance);
        yield return new WaitForSeconds(actualWait);
        _currentPointIndex = (_currentPointIndex + 1) % waypoints.Count;
        _isWaiting = false;
    }
}
