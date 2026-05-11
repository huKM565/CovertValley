using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChanger : MonoBehaviour
{
    public string sceneName;

    public void Open()
    {
        SceneManager.LoadScene(sceneName);
    }
}
