using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class GuardWalk : MonoBehaviour
{
    public List<Transform> waypoints;
    public float speed = 2f;
    public float waitTime = 1.5f;

    [Header("Sprites")]
    public SpriteRenderer spriteRenderer;
    public Sprite spriteForward;
    public Sprite spriteBack;
    public Sprite spriteLeft;
    public Sprite spriteRight;

    [Header("Bob")]
    public float bobHeight = 0.05f;
    public float bobSpeed = 8f;

    private int _currentPointIndex = 0;
    private bool _isWaiting = false;
    private Transform _spriteTransform;
    private float _bobTimer = 0f;
    private bool _isHorizontal = false;

    void Start()
    {
        _spriteTransform = spriteRenderer.transform;
        spriteRenderer.sprite = spriteForward;
    }

    void Update()
    {
        if (waypoints.Count == 0 || _isWaiting) return;

        Transform target = waypoints[_currentPointIndex];
        transform.position = Vector2.MoveTowards(transform.position, target.position, speed * Time.deltaTime);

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
            float bob = Mathf.Sin(_bobTimer) * bobHeight;
            transform.position += transform.TransformDirection(_isHorizontal ? new Vector3(0, bob, 0) : new Vector3(bob / 3f, 0, 0));
        }

        if (Vector2.Distance(transform.position, target.position) < 0.1f)
            StartCoroutine(WaitAtPoint());
    }

    IEnumerator WaitAtPoint()
    {
        _isWaiting = true;
        yield return new WaitForSeconds(waitTime + new System.Random().Next(0, (int)waitTime));
        _currentPointIndex = (_currentPointIndex + 1) % waypoints.Count;
        _isWaiting = false;
    }
}
