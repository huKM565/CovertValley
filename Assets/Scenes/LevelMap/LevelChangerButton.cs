using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelChangerButton : MonoBehaviour
{
    [Header("Level")]
    public int levelNumber = 1;
    public string sceneName;

    [Header("Stars")]
    public GameObject starPrefab;
    public Transform starsContainer;
    public int maxStars = 3;
    public float starSpacing = 30f;

    private void Start()
    {
        SaveData data = SaveManager.Load<SaveData>();
        int collected = data.GetStars(levelNumber);

        float totalWidth = (maxStars - 1) * starSpacing;
        float startX = -totalWidth / 2f;

        for (int i = 0; i < maxStars; i++)
        {
            GameObject star = Instantiate(starPrefab, starsContainer);
            RectTransform rt = star.GetComponent<RectTransform>();
            if (rt != null)
                rt.anchoredPosition = new Vector2(startX + i * starSpacing, 0f);

            star.SetActive(i < collected);
        }
    }

    public void Open()
    {
        SceneManager.LoadScene(sceneName);
    }
}
