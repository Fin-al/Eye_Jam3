using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class ShowInteraction : MonoBehaviour
{

    public static ShowInteraction instance;
    public Texture2D cursor;
    public TMP_Text interaction,dot;
    public GameObject textparent;
    [SerializeField] private string Owner = null;
    // Start is called before the first frame update
    private void Awake()
    {
        instance = this;
        textparent.SetActive(false);
        dot.gameObject.SetActive(true);
    }
    
    // Update is called once per frame
    public void interact(string owner, bool b)
    {
        if (b)
        {
            dot.gameObject.SetActive(false);
            textparent.SetActive(true);
            Owner = owner;
             
        //    Cursor.visible = true;
        //    Cursor.SetCursor(cursor, Vector2.zero, CursorMode.ForceSoftware);
        }
        else if (Owner == owner)
        {
            //Cursor.visible = false;
            //Cursor.SetCursor(null, Vector2.zero, CursorMode.ForceSoftware);
            textparent.SetActive(false);
             dot.gameObject.SetActive(true); 
        }
    }
    public void changeInteract(string s)
    {
        interaction.text = s;
    }
    public void dotonOrOFF(bool b)
    {
        dot.gameObject.SetActive(b);
    }
}
