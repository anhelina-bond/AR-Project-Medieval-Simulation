using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneNavigator : MonoBehaviour
{
    // This function can be used by any button that needs to go to the menu.
    public void GoToMenu()
    {
        SceneManager.LoadScene("Menu");
    }

    // You can add other navigation functions here if needed.
    public void ReloadCurrentScene()
    {
        // Gets the name of the currently active scene and reloads it.
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}