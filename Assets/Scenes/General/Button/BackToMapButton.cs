using UnityEngine;
using UnityEngine.SceneManagement;

public class BackToMapButton : MonoBehaviour
{
    public void Open()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("LevelMap");
    }
}
