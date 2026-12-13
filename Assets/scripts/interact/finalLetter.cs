using UnityEngine;

public class finalLetter : MonoBehaviour
{
    public GameManager GameManager;
    public letterTask letterTask;
    private bool pickedUp;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, 2f))
        {
            if (hit.collider.gameObject.name.Equals("FinalLetter") && !pickedUp)
            {
                ShowInteraction.instance.changeInteract("Press E to Read it");
                ShowInteraction.instance.interact("final", true);
                if (Input.GetKeyDown(KeyCode.E))
                {
                    letterTask.popLetter();
                    pickedUp = true;
                }
            }
        }
        else
        {
             
            ShowInteraction.instance.interact("final", false);
        }
    }
}
