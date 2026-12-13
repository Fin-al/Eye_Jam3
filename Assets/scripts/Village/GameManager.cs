using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static int gameStatus;
    
    public bool isPaused = false; public GameObject pauseMenuUI,text,buttons;
    public playerSavedData playerSaving;
    public GameObject letter;
    public FPSController playerController;
    public torch torch;
    public door door;
    private bool isLetter,isActive;
    private int countfails;
    [Header("Drag these in")]
    public GameObject day1Man, day2man, day3man;
    public GameObject dayWoman, day2woman, day3woman;
    public GameObject   day2, day3,day4;

    private void Awake()
    {

        buttons.SetActive(false);
    }
    private void Start()
    {
        if (!playerSaving.check())
        {
            gameStatus = 0;
            Debug.Log("HELLO");
        }
        else playerSaving.load();
        if (gameStatus == 1)
        {
            ChangeLetter(true); day1Man.SetActive(true);
            dayWoman.SetActive(true); Debug.Log("HELLO1");
        }
        else if (gameStatus == 2)
        {
            isLetter = true;
            torch.litCandles(true);
            letter.SetActive(false); day2man.SetActive(true);
            day2woman.SetActive(true);
            day2.SetActive(true); ChangeLetter(false);
        }
        else if (gameStatus == 3)
        {
            torch.litCandles(true);
            isLetter = true; ChangeLetter(false);
            day3man.SetActive(true);
            day3woman.SetActive(true);
            day3.SetActive(true);
           
        }else if(gameStatus == 4)
        {
            torch.litCandles(true);
            isLetter = true; ChangeLetter(false);
            day4.SetActive(true);
        }
        else if (gameStatus == 0)
        {
            gameStatus = 1; Debug.Log("HELLOZero");
            ChangeLetter(true);
            playerSaving.SaveGame(); dayWoman.SetActive(true);
            day1Man.SetActive(true);
        }
        Debug.Log(gameStatus + " "+ countfails);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.anyKey && !isLetter) {
 
            ChangeLetter(false);
            isLetter = true;
 
        }
        if (Input.GetKeyDown(KeyCode.Escape)  )
        {
            if (isPaused) ResumeGame();
            else PauseGame();
        }
    }
    
    private void ChangeLetter(bool b)
    {
        if (b)
        {
            if (playerController != null) playerController.enabled = false;
            ShowInteraction.instance.changeInteract("Press any button to exit");
            ShowInteraction.instance.interact("letter", true);
            ShowInteraction.instance.dotonOrOFF(false);
          
            isLetter = false;
        }
        else
        {
            letter.SetActive(false);
            ShowInteraction.instance.interact("letter", false);
            ShowInteraction.instance.changeInteract("Press E to Interact");
            ShowInteraction.instance.dotonOrOFF(true);
            Debug.Log("bye LETTER");
            if (playerController != null) playerController.enabled = true;
        }
    }
    public void changeStatus()
    {
        Debug.Log(gameStatus + " " + countfails);
        gameStatus++;
       
    }
    public int count
    {
        get { return countfails; }
        set { countfails = value; }
    }
    public void PauseGame()
    {
        
        pauseMenuUI.SetActive(true);   // show pause menu
        if (door.changeMan && gameStatus!=4) { text.SetActive(false); }else { text.SetActive(true); }
        buttons.SetActive(true);
        Time.timeScale = 0f;           // freeze game
        isPaused = true;
        Cursor.lockState = CursorLockMode.None; // unlock mouse
        Cursor.visible = true;
        AudioListener.volume = 0f;
        if (playerController.GetComponent<FPSController>().enabled) {
            playerController.GetComponent<FPSController>().enabled = false;
        }
        else
        {
             isActive = true;
        }

    }
    public void ResumeGame()
    {
        pauseMenuUI.SetActive(false); if (door.changeMan || gameStatus == 4) { text.SetActive(true); } else { text.SetActive(false); }
        buttons.SetActive(false);
        Time.timeScale = 1f;           // unfreeze game
        isPaused = false;
        Cursor.lockState = CursorLockMode.Locked; // lock mouse back
        Cursor.visible = false;
        AudioListener.volume = 1f;
        if (!isActive)
        {
            playerController.GetComponent<FPSController>().enabled = true;
        }
    }
    public void QuitToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);

    }
}
