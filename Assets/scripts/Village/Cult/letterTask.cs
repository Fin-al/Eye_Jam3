using TMPro;
using UnityEngine;

public class letterTask : MonoBehaviour
{
    public GameManager GameManager;
    public GameObject taskParent;
    public TMP_Text task;
    public string letter1,letter2,letter3,letter4,failed;
    private bool isLetter,formask,finalDay;
    public closet closet;
    
    public torch torch;
    public taskManager taskManager;
    public table table;
    void Start()
    {
        isLetter = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q) && isLetter)
        {
            isLetter = false;
            ShowInteraction.instance.changeInteract("Press E to Interact");
            taskParent.SetActive(false);
            ShowInteraction.instance.interact("task", false);
            ShowInteraction.instance.dotonOrOFF(true);

            Debug.Log("LOL");

        }
    }
    public void popLetter()
    {
        ShowInteraction.instance.changeInteract("Press Q to Exit");
        taskParent.SetActive(true);
        ShowInteraction.instance.interact("task", true);
        ShowInteraction.instance.dotonOrOFF(false);
        isLetter = true;
        if (GameManager.gameStatus != 4)
        {
           
            closet.changeLetterBool(true);
            formask = true;
            torch.forCandles(true);
            taskManager.changeTaskbool(true);
        }
            switch (GameManager.gameStatus)
            {
                case 1:
                    {
                        torch.forCandles(true);
                        task.text = letter1;
                        break;
                    }
                case 2:
                    {
                        table.changeLetterBool(true);
                        task.text = letter2;
                        break;
                    }
                case 3:
                    {
                        task.text = letter3;
                        break;
                    }
                case 4:
                    {
                        if (GameManager.count == 3)
                        {
                            task.text = failed;
                        }
                        else task.text = letter4;
                        finalDay = true;
                        break;
                    }
                default:
                    {
                        ShowInteraction.instance.changeInteract("Press E to Interact");
                        Debug.Log("ress 34");
                        taskParent.SetActive(false);
                        ShowInteraction.instance.interact("task", false);
                        ShowInteraction.instance.dotonOrOFF(true);
                        break;
                    }
            }
        
    }
    public bool letter()
    {
        
        return formask;
    }
    public bool returnDay()
    {
        return finalDay;
    }
}
