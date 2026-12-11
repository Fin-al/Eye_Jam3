using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public GameObject menu, setting;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        AudioListener.volume = 1f;
        setting.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void startGame()
    {
        SceneManager.LoadSceneAsync(1);
    }
    public void quit()
    {
        Application.Quit();
    }
    public void openSetting()
    {
        menu.SetActive(false);
        setting.SetActive(true);
    }
    public void closingSetting()
    {
        menu.SetActive(true);
        setting.SetActive(false);
    }
}
