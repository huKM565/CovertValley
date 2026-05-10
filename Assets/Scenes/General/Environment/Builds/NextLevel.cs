using UnityEngine;
using UnityEngine.SceneManagement;
public class NextLevel : MonoBehaviour
{
    [Header("Settings")]
    public LevelCompletePanel levelCompletePanel;

    private const string nextSceneName = "LevelMap";

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        int collected = 1 + StarTracker.Instance.GetCollected();

        Debug.Log(collected);

        if (StarTracker.Instance != null)
        {
            SaveData data = SaveManager.Load<SaveData>();
            var starTracker = StarTracker.Instance;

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
