using UnityEngine;

public class closet : InherInteract
{
   
    public Animator animator;
    public GameObject canvas;
    private bool readLetter;
    public AudioSource audio;
    
    protected void Awake()
    {
        str = animator.gameObject.name;
        interacting = false;
        readLetter = false;
    }
    protected void Start()
    {
        player = mainCamera.transform;
    }
    protected virtual void Update()
    {
        float dist = Vector3.Distance(animator.transform.position, player.position);
        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, 4f))
        {
            
            if ((hit.collider.gameObject.name.Equals("chest.cap") || hit.collider.gameObject.name.Equals("closetDoors2")) && readLetter)
            {

                ShowInteraction.instance.interact(str, true);
                if (Input.GetKeyDown(KeyCode.E) && !interacting)
                {
                    ShowInteraction.instance.changeInteract("Press Q to exit");
                    animator.ResetTrigger("ClosetClose");
                    animator.SetTrigger("ClosetOpen");
                    LookAtObj();
                    interacting = true;
                    audio.Play();

                }

            }
            else if (Input.GetKeyDown(KeyCode.Q) && interacting)
            {
                interacting = false;
               
                ShowInteraction.instance.changeInteract("Press E to Interact");
                canvas.SetActive(false);
                animator.ResetTrigger("ClosetOpen");
                animator.SetTrigger("ClosetClose");
                MovingAway();
                audio.Play();
            }
            else if(dist>2f)
            {
                ShowInteraction.instance.interact(str, false);
            }
             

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
