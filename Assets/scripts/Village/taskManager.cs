using UnityEngine;

public class taskManager : MonoBehaviour
{
  
    public torch torch;
    public letterTask letterTask;
    public chalk chalk;
    public garland garland;
    public door door;
    private bool task;
    private string c;
    private string m;
    void Start()
    {
        setEmpty();
    }

    // Update is called once per frame
    void Update()
    {

        if (!string.IsNullOrWhiteSpace(c) && !string.IsNullOrWhiteSpace(m) && task && torch.areAllLit()&& GameManager.gameStatus==1)
        {
            checkClothesAndMasks();
            task = false;
        }
        else if (!string.IsNullOrWhiteSpace(c) && !string.IsNullOrWhiteSpace(m) && task && chalk.getID() !=0 && GameManager.gameStatus == 2)
        {
            checkClothesAndMasks();
            task = false;
        } else if(!string.IsNullOrWhiteSpace(c) && !string.IsNullOrWhiteSpace(m) && task &&  garland.getCount() ==3 && GameManager.gameStatus == 3)
        {
            checkClothesAndMasks();
            task = false;
        }

    }
    public bool checkClothesAndMasks()
    {
        bool t = false;
        switch (GameManager.gameStatus)
        {
            case 1:
                {
                    if(c.Equals("Wicker Shirt")&& m.Equals("animal"))
                    {
                        t =  true;
                    }
                        break;
                }
            case 2:
                {
                    if (c.Equals("Robes") && m.Equals("stick"))
                    {
                        t = true;
                    }
                    break;
                }
            case 3: {
                    if (c.Equals("Feather") && m.Equals("ugly"))
                    {
                        t = true;
                                  
                    }
                    door.pageZero();
                    door.changeMan = true; return t;
                    
                }
            case 4:
                {

                    break;
                }
            default:
                {
                    t =  false;
                    break;
                     
                }
        }
         
        if (torch.areAllLit()&& GameManager.gameStatus == 1)
        {
            door.pageZero();
            door.changeMan = true;  
            return t;

        }
 
         if (chalk.getID() == 2)
        {
            door.pageZero();
            door.changeMan = true;
            return t;
        }
        else 
        {
            door.pageZero();
            door.changeMan = true; 
        } 
        return false;
    }
    public void getmask(string s)
    {
        m = s;
    }
    public void getShirt(string s)
    {
        c = s;
    }
    public void setEmpty()
    {
        c = "";
        m = "";
    }
    public bool bothEmpty()
    {
        return (string.IsNullOrWhiteSpace(c) && string.IsNullOrWhiteSpace(m));
         
    }
    public void changeTaskbool(bool b)
    {
        task = b;
    }
    
}
