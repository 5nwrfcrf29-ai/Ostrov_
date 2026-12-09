using UnityEngine;

using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChanger : MonoBehaviour
{
    // Pass the name of the scene you want to load as a string
    public void ChangeScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
}