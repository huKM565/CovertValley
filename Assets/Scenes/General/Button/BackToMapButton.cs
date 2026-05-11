using UnityEngine;
using UnityEngine.SceneManagement;

public class BackToMapButton : MonoBehaviour
{
    public void Open()
    {
        Debug.Log("BackToMapButton clicked");
        Time.timeScale = 1f;
        SceneManager.LoadScene("LevelMap");
    }
}
