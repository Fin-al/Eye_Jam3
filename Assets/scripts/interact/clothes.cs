using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class clothes : MonoBehaviour
{
    public int ID;
    public closet closet;
    public static int count;
    public static Queue<GameObject> Actions = new Queue<GameObject>();
    public GameObject canvas;
    public TMP_Text text;
    public string str1 ;
    public taskManager taskManager;
    //public GameObject label;
    private void Awake()
    {
        count = 0;
        gameObject.SetActive(true);
        Actions.Clear();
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
        if (closet.interact())
        {
            canvas.SetActive(true);
            text.text = gameObject.name + str1;
            if (Input.GetKeyDown(KeyCode.Mouse0))
            {
                canvas.SetActive(false);
                Vector2 findMouse = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                //label.transform.position = findMouse;
                if (Actions.Count == 0)
                {
                    count++;
                    gameObject.SetActive(false);
                    Actions.Enqueue(gameObject);
                }
                else if (Actions.Count == 1)
                {
                    GameObject g = Actions.Dequeue();
                    g.SetActive(true);
                    gameObject.SetActive(false);
                    Actions.Enqueue(gameObject);

                }
                taskManager.getShirt(Actions.Peek().name);
            }

        }
        else

        {
            canvas.SetActive(false);
        }


    }
    private void OnMouseExit()
    {
        canvas.SetActive(false);
    }
     
     
}
