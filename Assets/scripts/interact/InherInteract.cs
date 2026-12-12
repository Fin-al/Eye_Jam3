using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting.Antlr3.Runtime;

using UnityEngine;
using UnityEngine.EventSystems;

public class InherInteract : MonoBehaviour
{
    [Header("DROP HERE")]

    public Camera mainCamera;
    public Transform focusPoint;
    public FPSController playerController;
    public float interactRange = 3f;
   
    // public CameraBob CameraBob;

    protected Transform player;
    protected Vector3 camOriginalPos;
    protected Quaternion camOriginalRot;
    
    [Header("Settings")]
    protected string str;
    protected bool interacting;
    
    protected float zoomSpeed = 4f;
  
    protected float rotationSpeed = 1f;



    protected void Awake()
    {
        str = gameObject.name;
        interacting = false;
    }
    protected void Start()
    {
        player = mainCamera.transform;
    }
    protected virtual void Update()
    {

        float dist = Vector3.Distance(transform.position, player.position);
        if (dist <= interactRange )
        {
            
            ShowInteraction.instance.interact(str, true);
            if (Input.GetKeyDown(KeyCode.E) && !interacting)
            {
                ShowInteraction.instance.changeInteract("Press Q to exit");
                 
                LookAtObj();
                interacting=true;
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

    protected void OnMouseDrag()
    {
         
    }
    protected virtual void MovingAway()
    {

        StartCoroutine(CloseSequence());
    }

    protected virtual IEnumerator CloseSequence()
    {
        yield return MoveCamera(camOriginalPos, camOriginalRot);

        if (playerController != null) playerController.enabled = true;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        interacting = false;
        // if (GameManager.Instance != null) GameManager.Instance.offComp();
    }
    protected virtual void LookAtObj()
    {


        camOriginalPos = mainCamera.transform.position;
        camOriginalRot = mainCamera.transform.rotation;

        if (playerController != null) playerController.enabled = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        


        StartCoroutine(MoveCamera(focusPoint.position, focusPoint.rotation));



    }
    protected virtual IEnumerator MoveCamera(Vector3 targetPos, Quaternion targetRot)
    {
        Vector3 startPos = mainCamera.transform.position;
        Quaternion startRot = mainCamera.transform.rotation;

        float t = 0;

        while (t < 1f)
        {
            t += Time.deltaTime * zoomSpeed;
            mainCamera.transform.position = Vector3.Lerp(startPos, targetPos, t);
            mainCamera.transform.rotation = Quaternion.Slerp(startRot, targetRot, t);

            yield return null;
        }
    }
    


}
