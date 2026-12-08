using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting.Antlr3.Runtime;

using UnityEngine;
using UnityEngine.EventSystems;


public class door : InherInteract
{
    private bool isSomeoneOutside;
    private Animator animator; public TMP_Text terminalText;
    public Canvas terminalCanvas;
    public letterTask letterTask;

    // public GameObject doors;



    [Header("Settings")]

   
    [TextArea(3, 10)]
    public string[] pages;
    //public List<(string key,int value)> terminalChoice = new List<(string,int)>();// TENO THIS IS THE PAGES

    private float charsPerSecond = 17f;
    private bool isOpen;
    private bool isTyping;
    private int currentPage;
    private bool leverdown = false;
    private void Awake()
    {
        animator = GetComponent<Animator>();
        isSomeoneOutside = true;
        isOpen = false;
    }
    void Start()
    {
        player = mainCamera.transform;
        terminalCanvas.gameObject.SetActive(false);
    }
    protected virtual void Update()
    {

        float dist = Vector3.Distance(transform.position, player.position);
        if (dist <= interactRange && isSomeoneOutside)
        {
            if(!interacting){
                ShowInteraction.instance.interact(str, true);
            }
            else ShowInteraction.instance.interact(str, false);
            if (Input.GetKeyDown(KeyCode.E) && !interacting)
            {
                ShowInteraction.instance.interact(str, false);
                LookAtObj();
                currentPage = 0;
                OpenTerminal();
                animator.ResetTrigger("DoorClose");
                animator.SetTrigger("DoorOpen");
                interacting = true;
            }
            else if (currentPage ==4 && interacting)
            {
                interacting = false;
                CloseTerminal();
                ShowInteraction.instance.changeInteract("Press E to Interact");
                animator.ResetTrigger("DoorOpen");
                animator.SetTrigger("DoorClose");
                MovingAway();
                isSomeoneOutside = false;
                letterTask.popLetter();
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
         get { return isSomeoneOutside; } set { isSomeoneOutside = value; } 
    }

    // hook these two up to UI buttons later
    public void NextPage(int num)
    {
        
        StartCoroutine(TypeText(pages[num]));


    }



    IEnumerator TypeText(string text)
    {
        while(currentPage !=4){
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
            Debug.Log(currentPage);
            text = pages[currentPage];
        }
    }
}
