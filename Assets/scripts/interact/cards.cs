using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class cards : MonoBehaviour
{
    public int ID;
    public table table;
    public static int count3;
    public static Queue<GameObject> Actions3 = new Queue<GameObject>();
    public static Queue<GameObject> Actions4 = new Queue<GameObject>();
    public GameObject canvas;
    public GameObject cardOnHand;
    public TMP_Text text;
    public string str1; public taskManager taskManager;
    public chalk chalk;
    //public GameObject label;
    private void Awake()
    {
        count3 = 0;
        Actions3.Clear();
        Actions4.Clear();
        gameObject.SetActive(true);

    }
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
    private void OnMouseOver()
    {
        if (table.interact() && !chalk.getSprayed())
        {
            canvas.SetActive(true);
            text.text =  str1;
            if (Input.GetKeyDown(KeyCode.Mouse0))
            {
                Vector2 findMouse = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                //label.transform.position = findMouse;
                if (Actions3.Count == 0)
                {
                    count3++;
                    gameObject.SetActive(false);
                    Actions3.Enqueue(gameObject);
                    Actions4.Enqueue(cardOnHand);
                    cardOnHand.SetActive(true);
                }
                else if (Actions3.Count == 1)
                {
                    Debug.Log(Actions3.Peek().name + Actions4.Peek().name);
                    GameObject g = Actions3.Dequeue(); if (g.name.Equals(Actions4.Peek().name))
                    {
                        GameObject c = Actions4.Dequeue();
                        c.SetActive(false);
                    }
                    
                    g.SetActive(true);
                    gameObject.SetActive(false);
                    Actions3.Enqueue(gameObject); Actions4.Enqueue(cardOnHand);
                    cardOnHand.SetActive(true);

                }
              
 
                chalk.gotCard(ID);
            }

        }
        else if(!table.interact())
        {
            canvas.SetActive(false);


        }

    }
    private void OnMouseExit()
    {
        canvas.SetActive(false);
    }
    


}
