using UnityEngine;
using UnityEngine.SceneManagement;

public class NextLevel : MonoBehaviour
{
    [Header("Settings")]
    public LevelCompletePanel levelCompletePanel;
    public float timeLimit = 60f;
    public int levelNumber = 1;

    private const string nextSceneName = "LevelMap";

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        var starTracker = StarTrigger.Instance;
        if (starTracker == null) return;

        int collected = 1 + starTracker.GetCollected();
        if (Time.timeSinceLevelLoad <= timeLimit)
            collected++;

        collected = Mathf.Min(collected, 3);

        SaveData data = SaveManager.Load<SaveData>();
        data.SetStars(levelNumber, collected);
        SaveManager.Save(data);

        if (levelCompletePanel != null)
            levelCompletePanel.Show(collected, nextSceneName);
        else
            SceneManager.LoadScene(nextSceneName);
    }
}
