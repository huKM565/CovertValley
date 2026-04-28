using UnityEngine;

public class star : MonoBehaviour
{
    [Header("Effects")]
    public AudioClip pickupSound;
    public GameObject pickupEffect;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        if (pickupEffect != null)
            Instantiate(pickupEffect, transform.position, Quaternion.identity);

        if (pickupSound != null)
            AudioSource.PlayClipAtPoint(pickupSound, transform.position);

        StarTracker.Instance?.Collect();
        Destroy(gameObject);
    }
}
