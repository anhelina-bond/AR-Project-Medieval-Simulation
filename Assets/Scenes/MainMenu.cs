using UnityEngine;
using UnityEngine.SceneManagement;


public class MainMenu : MonoBehaviour
{
    public void PlayVillage()
    {
        SceneManager.LoadScene("Village");
    }

    public void PlayQuest()
    {
        SceneManager.LoadScene("Quest");
    }

    public void GoToMenu()
    {
        SceneManager.LoadScene("Menu");
    }
    public void QuitGame()
    {
        Debug.Log("QUIT!!");
        Application.Quit();
    }
}
