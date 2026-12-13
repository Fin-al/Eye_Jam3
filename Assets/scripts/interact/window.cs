using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.EventSystems;
using UnityEngine.UI;
public class window : InherInteract
{
    public Animator animator;
    public AudioSource audioSource,outside;
    public garland garland;
    private void Start()
    {
        player = mainCamera.transform;
        outside.volume = 0.0f;
    }
    protected virtual void Update()
    {

        float dist = Vector3.Distance(transform.position, player.position);
        if (dist <= interactRange && garland.isGarland())
        {

            ShowInteraction.instance.interact(str, true);
            if (Input.GetKeyDown(KeyCode.E) && !interacting)
            {
                ShowInteraction.instance.changeInteract("Press Q to exit");
                animator.ResetTrigger("shutterClose");
                animator.SetTrigger("shutterOpen");
                audioSource.volume =0f;
                outside.volume =1f;
                LookAtObj();
                interacting = true;
            }
            else if (Input.GetKeyDown(KeyCode.Q) && interacting)
            {
                interacting = false;
                ShowInteraction.instance.changeInteract("Press E to Interact"); animator.ResetTrigger("shutterOpen");
                animator.SetTrigger("shutterClose");
                MovingAway();
                audioSource.volume = 0.3f;
              outside.volume = 0.0f;
            }

        }
        else
        {
            ShowInteraction.instance.interact(str, false);
        }
        return;


    }
}
