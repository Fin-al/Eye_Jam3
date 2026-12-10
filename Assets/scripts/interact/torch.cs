using UnityEngine;
using UnityEngine.Rendering;

public class torch : MonoBehaviour
{
    public GameObject torchOnwall, torchhand,candle1,candle2;
    private bool grabbed,candles;
    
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
                        ShowInteraction.instance.changeInteract("Press E to grab torch");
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
                        ShowInteraction.instance.changeInteract("Press E to hang torch");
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
                            ShowInteraction.instance.changeInteract("Press E to spread his love");
                            ShowInteraction.instance.interact("torch", true);
                            if (Input.GetKeyDown(KeyCode.E) )
                            {
                                candle1.SetActive(true);

                            }
                        }
                        break;
                    }
                case "candle2":
                    {if(candles && grabbed)
                        {
                        ShowInteraction.instance.changeInteract("Press E to spread his love");
                        ShowInteraction.instance.interact("torch", true);
                            if (Input.GetKeyDown(KeyCode.E) )
                            {
                                candle2.SetActive(true);

                            }
                        }
                        
                        break;
                    }
                default:
                    {
                        ShowInteraction.instance.changeInteract("Press E to Interact");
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
    }
}
