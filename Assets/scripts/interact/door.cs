using UnityEngine;

public class door : InherInteract
{
    private bool isSomeoneOutside;
    private Animator animator;
    private void Awake()
    {
        animator = GetComponent<Animator>();
        isSomeoneOutside = true;
    }
    protected virtual void Update()
    {

        float dist = Vector3.Distance(transform.position, player.position);
        if (dist <= interactRange && isSomeoneOutside)
        {

            ShowInteraction.instance.interact(str, true);
            if (Input.GetKeyDown(KeyCode.E) && !interacting)
            {
                ShowInteraction.instance.changeInteract("Press Q to exit");
                LookAtObj();
                animator.ResetTrigger("DoorClose");
                animator.SetTrigger("DoorOpen");
                interacting = true;
            }
            else if (Input.GetKeyDown(KeyCode.Q) && interacting)
            {
                interacting = false;
                ShowInteraction.instance.changeInteract("Press E to Interact");
                animator.ResetTrigger("DoorOpen");
                animator.SetTrigger("DoorClose");
                MovingAway();

            }

        }
        else
        {
            ShowInteraction.instance.interact(str, false);
        }
        return;


    }
}
