using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static int gameStatus;

    public playerSavedData playerSaving;
    public GameObject letter;
    public FPSController playerController;
    public torch torch;
    private bool isLetter;
    private int countfails;
    [Header("Drag these in")]
    public GameObject day1Man, day2man, day3man;
    public GameObject dayWoman, day2woman, day3woman;
    public GameObject day1, day2, day3;

    private void Awake()
    {
        

    }
    private void Start()
    {
        playerSaving.load();
        if (gameStatus == 1)
        {
            ChangeLetter(true);

        }
        else if (gameStatus == 2)
        {
            isLetter = true;
            torch.litCandles(true);
            letter.SetActive(false);
        }
        else if (gameStatus == 3)
        {
            torch.litCandles(true);
            isLetter = true;
           
        }
        else if (gameStatus == 0)
        {
            gameStatus = 1;
            ChangeLetter(true);
            playerSaving.SaveGame();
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
}
