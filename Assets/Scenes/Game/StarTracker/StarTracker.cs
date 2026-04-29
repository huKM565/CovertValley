using UnityEngine;

public class StarTracker : MonoBehaviour
{
    public static StarTracker Instance { get; private set; }

    [Header("Settings")]
    public int levelNumber = 1;

    private int _collected;

    private void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
    }

    public void Collect()
    {
        _collected++;
    }

    public int GetCollected() => _collected;
}
