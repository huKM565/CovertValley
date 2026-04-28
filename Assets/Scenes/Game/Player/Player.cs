using UnityEngine;
using UnityEngine.SceneManagement; // Добавляем для краткости кода

public class Player : MonoBehaviour
{
    [Header("Settings")]
    public float moveSpeed = 5f;
    public Rigidbody2D rb;
    
    private Animator _animator;
    private Vector2 movement;
    private bool _isDead = false; 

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

        if (movement.magnitude > 1) {
            movement.Normalize();
        }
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

        if (StarTracker.Instance != null)
        {
            SaveData data = SaveManager.Load<SaveData>();
            data.SetDied(StarTracker.Instance.levelNumber, true);
            SaveManager.Save(data);
        }

        if (_animator != null) {
            _animator.SetTrigger("Dead");
        }

        rb.linearVelocity = Vector2.zero;
        rb.isKinematic = true; 

        // 3. Перезагружаем сцену с задержкой (например, через 2 секунды)
        Invoke("RestartLevel", 2f);
    }

    void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}