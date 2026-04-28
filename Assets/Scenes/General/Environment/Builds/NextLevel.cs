using UnityEngine;
using UnityEngine.SceneManagement;
public class NextLevel : MonoBehaviour
{
    [Header("Settings")]
    public string nextSceneName;
    public LevelCompletePanel levelCompletePanel;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        int collected = 0;

        if (StarTracker.Instance != null)
        {
            SaveData data = SaveManager.Load<SaveData>();
            var starTracker = StarTracker.Instance;

            collected = starTracker.GetCollected();
            data.SetStars(starTracker.levelNumber, collected);
            data.SetDied(starTracker.levelNumber, false);

            SaveManager.Save(data);
        }

        if (levelCompletePanel != null)
            levelCompletePanel.Show(collected, nextSceneName);
        else
            SceneManager.LoadScene(nextSceneName);
    }
}
