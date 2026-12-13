using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting.Antlr3.Runtime;

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;


public class door : InherInteract
{
    private bool isSomeoneOutside;
    private Animator animator; public TMP_Text terminalText;
    public Canvas terminalCanvas;
    public letterTask letterTask;
    private AudioSource source;
    public taskManager taskManager;
    public GameManager gameManager;
    public AudioSource knock;
    public bed bed;
    public Animator guy;
    // public GameObject doors;



    [Header("Settings")]

   
    [TextArea(3, 10)]
    public string[] pages,day1,day1f,day1p,day2,day2p,day2f,day3,day3p,day3f,dayDead;
    //public List<(string key,int value)> terminalChoice = new List<(string,int)>();// TENO THIS IS THE PAGES

    private float charsPerSecond = 17f;
    private bool isOpen;
    private bool isTyping;
    private int currentPage;
    private bool leverdown = false;
    private bool letterp;
    
    private void Awake()
    {
        animator = GetComponent<Animator>();
        isSomeoneOutside = true;
        isOpen = false;
        letterp = false;
        source = GetComponent<AudioSource>();
        
    }
    void Start()
    {
        player = mainCamera.transform;
        terminalCanvas.gameObject.SetActive(false);
        if(GameManager.gameStatus != 4) { knock.Play(); }
    }
    protected virtual void Update()
    {

        float dist = Vector3.Distance(transform.position, player.position);
        if (dist <= interactRange && isSomeoneOutside && GameManager.gameStatus!=4)
        {
            if(!interacting){
                ShowInteraction.instance.interact(str, true);
            }
            else ShowInteraction.instance.interact(str, false);
            if (Input.GetKeyDown(KeyCode.E) && !interacting)
            {
                changePage();
                ShowInteraction.instance.interact(str, false);
                LookAtObj();
                currentPage = 0;
                OpenTerminal();
                animator.ResetTrigger("DoorClose");
                animator.SetTrigger("DoorOpen");
                guy.SetTrigger("hello");
                source.Play();
                 
                interacting = true;
            }
            else if (currentPage == pages.Length-1 && interacting)
            {
                interacting = false;
                CloseTerminal();
                ShowInteraction.instance.changeInteract("Press E to Interact");
                source.Play();
                animator.ResetTrigger("DoorOpen");
                animator.SetTrigger("DoorClose");
                MovingAway();
                isSomeoneOutside = false;
                if(letterp){
                    letterTask.popLetter(); guy.ResetTrigger("hello");
                    guy.SetTrigger("letter"); guy.SetTrigger("Idle");
                }
                else { bed.changeDay(); }
            }

        }else if(dist <= interactRange  && GameManager.gameStatus == 4)
        {
            if (letterTask.returnDay())
            {
                ShowInteraction.instance.changeInteract("Press E to Face The End");
                ShowInteraction.instance.interact(str, true);
                if (Input.GetKeyDown(KeyCode.E))
                {
                    if(gameManager.count == 3)
                    {
                        SceneManager.LoadScene(3);
                    } else SceneManager.LoadScene(2);
                }
            }
        }
        else
        {
            ShowInteraction.instance.interact(str, false);
        }
        return;


    }
    void OpenTerminal()
    {
        terminalCanvas.gameObject.SetActive(true);
        StartCoroutine(TypeText(pages[currentPage]));
    }

    void CloseTerminal()
    {

        terminalCanvas.gameObject.SetActive(false);

    }

    public bool changeMan
    {
         get { return isSomeoneOutside; } set { isSomeoneOutside = value; knock.Play(); } 
    }

    // hook these two up to UI buttons later
    public void NextPage(int num)
    {
        
        StartCoroutine(TypeText(pages[num]));
        

    }
    public void pageZero()
    {
        currentPage = 0;
    }
    public void changePage()
    {
         
        switch (GameManager.gameStatus)
        {
            case 1:
                {
                    if (taskManager.bothEmpty())
                    {
                        pages = day1;
                        letterp = true;
                    }
                    else if (taskManager.checkClothesAndMasks())
                    {
                        pages = day1p; letterp = false;
                    }
                    else{ pages = day1f; letterp = false; gameManager.count = gameManager.count +1 ; }
                  
                    break;
                }
            case 2:
                {
                    if (taskManager.bothEmpty())
                    {
                        pages = day2;
                        letterp = true;
                    } else if (taskManager.checkClothesAndMasks())
                    {
                        pages = day2p; letterp = false;
                    }
                    else { pages = day2f;letterp = false;gameManager.count = gameManager.count +1 ; Debug.Log("lol"); }
                    break;
                }
            case 3:
                {
                    if (taskManager.bothEmpty())
                    {
                        pages = day3;
                        letterp = true;
                    }
                    else if (taskManager.checkClothesAndMasks())
                    {
                        pages = day3p; letterp = false;
                    }
                    else { pages = day3f; letterp = false; gameManager.count = gameManager.count + 1; Debug.Log("lol"); }
                    break;
                }
            case 4:
                {

                    break;
                }
            default:
                {
                    
                    break;

                }
        }
       
    }


    IEnumerator TypeText(string text)
    {
        while(currentPage !=pages.Length-1){
        isTyping = true;
        terminalText.text = text;
        terminalText.ForceMeshUpdate();
        int total = terminalText.textInfo.characterCount;
        terminalText.maxVisibleCharacters = 0;

        for (int i = 0; i <= total; i++)
        {
            terminalText.maxVisibleCharacters = i;
            yield return new WaitForSeconds(1f / charsPerSecond);
        }
        isTyping = false;
      
            
            currentPage++;
            
            text = pages[currentPage];
        }
    }
}
