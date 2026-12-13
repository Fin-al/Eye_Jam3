using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class garland : MonoBehaviour
{
    public letterTask letter;
    public static Queue<GameObject> garl = new Queue<GameObject>();
    private int count;
    public GameObject gar1,gar2, gar3;
    private bool back,right,left;
    void Start()
    {
        garl.Clear();
    }

    // Update is called once per frame
    void Update()
    {

        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, 2f) && letter.letter())
        {
            
            GameObject s = hit.collider.gameObject;
            if (s.name.Equals("garland"))
            {
                Debug.Log("LOL2");
                ShowInteraction.instance.interact("garland", true);
                if (Input.GetKeyDown(KeyCode.E) ){
                    s.SetActive(false);
                    garl.Enqueue(s);
                }
            }  if(!isGarland()){
                if (s.name.Equals("wooden shutter back"))
                {
                    ShowInteraction.instance.interact("w", true); if (Input.GetKeyDown(KeyCode.E) && !back)
                    {
                        back = true;
                        count++;
                        garl.Dequeue();
                        gar1.SetActive(true);
                    }
                }
                else if (s.name.Equals("wooden shutter right"))
                {
                    ShowInteraction.instance.interact("w", true); if (Input.GetKeyDown(KeyCode.E)&& !right)
                    {
                        right = true;
                        count++;
                        garl.Dequeue();
                        gar2.SetActive(true);
                    }
                }
                else if (s.name.Equals("wooden shutter left"))
                {
                    ShowInteraction.instance.interact("w", true); if (Input.GetKeyDown(KeyCode.E)&& !left)
                    {
                        left = true;
                        count++;
                        garl.Dequeue();
                        gar3.SetActive(true);
                    }
                }
            }
            

        }
        else
        {
            ShowInteraction.instance.interact("w", false);
            ShowInteraction.instance.interact("garland", false);
        }
    }
    public bool isGarland()
    {
        return garl.Count == 0;
    }
    public int getCount()
    {
        return count;
    }
}
