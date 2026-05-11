using UnityEngine;

public class StarTrigger : MonoBehaviour
{
    public static StarTrigger Instance { get; private set; }

    private int _collected;

    private void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
    }

    public void Collect() => _collected++;

    public int GetCollected() => _collected;
}
