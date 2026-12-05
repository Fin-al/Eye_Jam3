using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting.Antlr3.Runtime;

using UnityEngine;
using UnityEngine.EventSystems;

public class grabRotate : MonoBehaviour
{
    [Header("DROP HERE")]

    public Camera mainCamera;
    public Transform focusPoint;
    public FPSController playerController;
   // public CameraBob CameraBob;
 
    protected Transform player;
    protected Vector3 camOriginalPos;
    protected Quaternion camOriginalRot;
    
    [Header("Settings")]
    protected string str;
    protected float interactRange = 3f;
    protected float zoomSpeed = 4f;
    protected float charsPerSecond = 30f;
    protected float rotationSpeed = 1f;



    protected void Awake()
    {
        str = gameObject.name;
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
            if (Input.GetKeyDown(KeyCode.E) && transform.eulerAngles.z < 160f)
            {
                LookAtObj();
            }
            else if (transform.eulerAngles.z > 160f)
            {
                Debug.Log($"Triggered MovingAway! z={transform.eulerAngles.z}, camOriginalPos={camOriginalPos}");
                MovingAway();
                
                Debug.Log("roate DONE");
                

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
