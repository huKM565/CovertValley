using UnityEngine;

public class LightTrigger : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        var player = other.GetComponent<Player>();

        player.Die();
    }
}