using UnityEngine;
using UnityEngine.Rendering;

public class torch : MonoBehaviour
{
    public GameObject torchOnwall, torchhand,candle1,candle2;
    private bool grabbed,candles,c1,c2;
    
    void Start()
    {
        grabbed = false;
    }

    // Update is called once per frame
    void Update()
    {
        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, 2f))
        {
            string s= hit.collider.gameObject.name;
            switch (s)
            {
                case "torchOnWall":
                    {if(!grabbed){
                            ShowInteraction.instance.changeInteract("Press E to Interact");
                            ShowInteraction.instance.interact("torch", true);
                            if (Input.GetKeyDown(KeyCode.E))
                            {
                                 
                                torchOnwall.SetActive(false);
                                torchhand.SetActive(true);
                                grabbed = true;
                            }
                        }
                        break;
                    }
                case "torchholder":
                    { if(grabbed){
                            ShowInteraction.instance.changeInteract("Press E to Interact");
                            ShowInteraction.instance.interact("torch", true);
                            if (Input.GetKeyDown(KeyCode.E)  )
                            {
                                
                                torchBack();
                                grabbed = false;
                            }
                        }
                            break;
                    }
                case "candle1":
                    {if (candles && grabbed)
                        {

                            ShowInteraction.instance.changeInteract("Press E to Interact");
                            ShowInteraction.instance.interact("torch", true);
                            if (Input.GetKeyDown(KeyCode.E) )
                            {
                                hit.collider.gameObject.GetComponent<AudioSource>().Play();
                                candle1.SetActive(true);
                                c1 = true;
                            }
                        }
                        break;
                    }
                case "candle2":
                    {if(candles && grabbed)
                        {
                            ShowInteraction.instance.changeInteract("Press E to Interact");
                            ShowInteraction.instance.interact("torch", true);
                            if (Input.GetKeyDown(KeyCode.E) )
                            {
                                hit.collider.gameObject.GetComponent<AudioSource>().Play();
                                candle2.SetActive(true);
                                c2 = true;
                            }
                        }
                        
                        break;
                    }
                default:
                    {
                        
                        ShowInteraction.instance.interact("torch", false);
                        break;
                    }
            }


        }

     
    }
    public void torchBack()
    {
        torchOnwall.SetActive(true);
        torchhand.SetActive(false);
    }
    public void forCandles(bool b)
    {
        candles = b;
    }
    public void litCandles(bool b)
    {
        candle1.SetActive(b);
        candle2.SetActive(b);
        c1 = b;
        c2 = b;
    }
    public bool areAllLit()
    {
        return c1 && c2;
    }
}
