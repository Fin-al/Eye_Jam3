using UnityEngine;

public class closet : InherInteract
{
    private bool readLetter;
    
    protected void Awake()
    {
        str = gameObject.name;
        interacting = false;
        readLetter = false;
    }
    protected void Start()
    {
        player = mainCamera.transform;
    }
    protected virtual void Update()
    {

        float dist = Vector3.Distance(transform.position, player.position);
        if (dist <= interactRange && readLetter)
        {

            ShowInteraction.instance.interact(str, true);
            if (Input.GetKeyDown(KeyCode.E) && !interacting)
            {
                ShowInteraction.instance.changeInteract("Press Q to exit");
                LookAtObj();
                interacting = true;

            }
            else if (Input.GetKeyDown(KeyCode.Q) && interacting)
            {
                interacting = false;
                ShowInteraction.instance.changeInteract("Press E to Interact");
                MovingAway();

            }

        }
        else
        {
            ShowInteraction.instance.interact(str, false);
        }
        return;
    }
    public bool interact()
    {
        return interacting;
    }
    public void changeLetterBool(bool b)
    {
        readLetter = b;
    }
}
