using UnityEngine;
using UnityEngine.SceneManagement;


public class MainMenuScript : MonoBehaviour
{

    private void Start()
    {
        CreditsPanel.SetActive(false);
    }
    public GameObject CreditsPanel;
    public void PlayGame()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("SampleScene");
    }
    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Quit");
    }
     public void Credits()
    {
        CreditsPanel.SetActive(true);
    }
    public void Back()
    {
        CreditsPanel.SetActive(false);
    }
}
