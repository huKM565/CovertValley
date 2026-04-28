using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelCompletePanel : MonoBehaviour
{
    [Header("Stars")]
    public GameObject starPrefab;
    public Transform starsContainer;
    public int maxStars = 3;
    public float starSpacing = 0.1f;

    private string _nextSceneName;

    private void Awake()
    {
        gameObject.SetActive(false);
    }

    public void Show(int collected, string nextSceneName)
    {
        _nextSceneName = nextSceneName;
        gameObject.SetActive(true);
        Time.timeScale = 0f;

        float startX = -(maxStars - 1) * starSpacing / 2f;

        for (int i = 0; i < maxStars; i++)
        {
            GameObject star = Instantiate(starPrefab, starsContainer);
            star.transform.localPosition = new Vector3(startX + i * starSpacing, 0f, 0f);
            star.SetActive(i < collected);
        }
    }

    public void Continue()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(_nextSceneName);
    }
}
