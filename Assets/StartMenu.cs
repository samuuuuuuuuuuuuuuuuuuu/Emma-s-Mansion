using UnityEngine;
using UnityEngine.SceneManagement;

public class StartMenu : MonoBehaviour
{
    public string gameplaySceneName = "SampleScene";

    public void StartGame()
    {
        SceneManager.LoadScene(gameplaySceneName);
    }
}