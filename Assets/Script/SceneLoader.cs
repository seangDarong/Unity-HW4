using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    // Load Main Menu (index 0)
    public void LoadMainMenu()
    {
        SceneManager.LoadScene(0);
    }

    // Load Game Scene (SampleScene, index 1)
    public void LoadGame()
    {
        SceneManager.LoadScene(1);
    }
}
