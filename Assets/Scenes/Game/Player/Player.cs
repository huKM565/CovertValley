using UnityEngine;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    [Header("Settings")]
    public float moveSpeed = 5f;
    public Rigidbody2D rb;

    private Animator _animator;
    private Vector2 movement;
    private bool _isDead;

    void Start()
    {
        _animator = GetComponent<Animator>();
        if (rb == null) rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (_isDead) return;
        MoveUpdate();
    }

    void MoveUpdate()
    {
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");

        if (movement.magnitude > 1)
            movement.Normalize();
    }

    void FixedUpdate()
    {
        if (_isDead) return;
        rb.MovePosition(rb.position + movement * moveSpeed * Time.fixedDeltaTime);
    }

    public void Die()
    {
        if (_isDead) return;

        _isDead = true;
        _animator?.SetTrigger("Dead");
        rb.linearVelocity = Vector2.zero;
        rb.isKinematic = true;

        StartCoroutine(RestartAfterDelay());
    }

    private System.Collections.IEnumerator RestartAfterDelay()
    {
        yield return new WaitForSeconds(2f);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
