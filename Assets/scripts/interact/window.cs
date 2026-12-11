using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
public class window : InherInteract
{
    public Animator animator; 
    protected virtual void Update()
    {

        float dist = Vector3.Distance(transform.position, player.position);
        if (dist <= interactRange)
        {

            ShowInteraction.instance.interact(str, true);
            if (Input.GetKeyDown(KeyCode.E) && !interacting)
            {
                ShowInteraction.instance.changeInteract("Press Q to exit");
                animator.ResetTrigger("shutterClose");
                animator.SetTrigger("shutterOpen");
                LookAtObj();
                interacting = true;
            }
            else if (Input.GetKeyDown(KeyCode.Q) && interacting)
            {
                interacting = false;
                ShowInteraction.instance.changeInteract("Press E to Interact"); animator.ResetTrigger("shutterOpen");
                animator.SetTrigger("shutterClose");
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
