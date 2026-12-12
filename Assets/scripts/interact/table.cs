using UnityEngine;

public class table : InherInteract
{
    public GameObject canvas;
    private bool readLetter;
    protected virtual void Update()
    {

        float dist = Vector3.Distance(transform.position, player.position);
        if (dist <= interactRange && readLetter&& GameManager.gameStatus==2)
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
                canvas.SetActive(false);
                MovingAway();

            }

        }
        else
        {
            ShowInteraction.instance.interact(str, false);
        }
        return;


    }
    public void changeLetterBool(bool b)
    {
        readLetter = b;
    }
    public bool interact()
    {
        return interacting;
    }
}
