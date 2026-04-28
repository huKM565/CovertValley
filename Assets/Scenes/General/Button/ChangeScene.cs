using UnityEngine;
using UnityEngine.SceneManagement;
1
public class ChangeScene : MonoBehaviour
{
    public void Change(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
}
