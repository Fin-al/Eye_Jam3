using UnityEngine;

public class taskManager : MonoBehaviour
{
  
    public torch torch;
    public letterTask letterTask;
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

        if (!string.IsNullOrWhiteSpace(c) && !string.IsNullOrWhiteSpace(m) && task && torch.areAllLit())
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

                    break;
                }
            case 3:
                {

                    break;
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
         
        if (torch.areAllLit()){
            door.pageZero();
            door.changeMan = true;  
            return t;
            
        } return false;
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
