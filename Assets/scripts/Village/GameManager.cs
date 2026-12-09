using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static int gameStatus;
    public playerSavedData playerSaving;
    public GameObject letter;
    public FPSController playerController;
    private bool isLetter;
    private void Awake()
    {
        

    }
    private void Start()
    {
        if (gameStatus == 1)
        {
            ChangeLetter(true);

        }
        else if (gameStatus == 2)
        {
            isLetter = true;

            if (playerSaving.check())
            {
                playerSaving.load();
            }
        }
        else if (gameStatus == 3)
        {
            isLetter = true;
            if (playerSaving.check())
            {
                playerSaving.load();
            }
        }
        else if (gameStatus == 0)
        {
            gameStatus = 1;
            ChangeLetter(true);
            playerSaving.SaveGame();
        }
        Debug.Log(gameStatus);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.anyKey && !isLetter) {
            StopCoroutine("readLetter");
            ChangeLetter(false);
            isLetter = true;
 
        }
    }
    IEnumerator readLetter()
    {
        if (playerController != null) playerController.enabled = false;
        yield return new WaitForSeconds(10f);
        ChangeLetter(false);
    }
    private void ChangeLetter(bool b)
    {
        if (b)
        {
            ShowInteraction.instance.changeInteract("Press any button to exit");
            ShowInteraction.instance.interact("letter", true);
            ShowInteraction.instance.dotonOrOFF(false);
            StartCoroutine("readLetter");
            isLetter = false;
        }
        else
        {
            letter.SetActive(false);
            ShowInteraction.instance.interact("letter", false);
            ShowInteraction.instance.changeInteract("Press e to Interact");
            ShowInteraction.instance.dotonOrOFF(true);
            Debug.Log("bye LETTER");
            if (playerController != null) playerController.enabled = true;
        }
    }
}
