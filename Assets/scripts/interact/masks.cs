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
    public letterTask letter;
    public string str1 ; public taskManager taskManager;
    public Transform player;
    //public GameObject label;
    private void Awake()
    {
        count2 = 0;
        gameObject.SetActive(true);
        text.text = gameObject.name + str1; Actions2.Clear();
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
        float dist = Vector3.Distance(transform.position, player.position);
        if (letter.letter() && dist<2)
        {
 Debug.Log("LOL");
            canvas.SetActive(true);
            
            text.text = gameObject.name + str1;
            if (Input.GetKeyDown(KeyCode.Mouse0))
            {
                canvas.SetActive(false);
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
            canvas.SetActive(false);


        }

    }
    private void OnMouseExit()
    {
        canvas.SetActive(false);
    }
 
     
}
