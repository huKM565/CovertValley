using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelCompletePanel : MonoBehaviour
{
    [Header("Stars")]
    public Image starPrefab;
    public RectTransform starsContainer;
    public int maxStars = 3;
    public float starSpacing = 120f;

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

        Debug.Log(collected);

        for (int i = 0; i < maxStars; i++)
        {
            Image star = Instantiate(starPrefab, starsContainer);
            star.rectTransform.anchoredPosition = new Vector2(startX + i * starSpacing, 0f);
            star.enabled = i < collected;
        }
    }

    public void Continue()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(_nextSceneName);
    }
}
