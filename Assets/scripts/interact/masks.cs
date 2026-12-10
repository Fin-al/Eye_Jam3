using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class masks : MonoBehaviour
{
    public int ID;
    public closet closet;
    public static int count2;
    public static Queue<GameObject> Actions2 = new Queue<GameObject>();
    public GameObject canvas;
    public TMP_Text text;
    public string str1, str2, str3; public taskManager taskManager;
    //public GameObject label;
    private void Awake()
    {
        count2 = 0;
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
        if (closet.interact())
        {
            canvas.SetActive(true);
            checkID();
            if (Input.GetKeyDown(KeyCode.Mouse0))
            {
                Vector2 findMouse = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                //label.transform.position = findMouse;
                if (Actions2.Count == 0)
                {
                    count2++;
                    gameObject.SetActive(false);
                    Actions2.Enqueue(gameObject);
                }
                else if (Actions2.Count == 1)
                {
                    GameObject g = Actions2.Dequeue();
                    g.SetActive(true);
                    gameObject.SetActive(false);
                    Actions2.Enqueue(gameObject);

                }
                taskManager.getmask(Actions2.Peek().name);
            }

        }
        else
        {
           
 

        }

    }
    private void OnMouseExit()
    {
        canvas.SetActive(false);
    }
    private void checkID()
    {
        switch (ID)
        {
            case 1:
                {
                    text.text = gameObject.name + str1;
                    break;
                }
            case 2:
                {
                    text.text = gameObject.name + str2;
                    break;
                }
            case 3:
                {
                    text.text = gameObject.name + str3;
                    break;
                }
            default: { break; }
        }
    }
     
}
