using UnityEngine;
using UnityEngine.InputSystem.Interactions;
using UnityEngine.Rendering.Universal;


public class chalk : MonoBehaviour
{
    public GameObject sprayPrefab;
    public Material cross, moon, sun, ladder,mat;
    private int ID;
    private bool hasCard,saidIt,sprayed;
    public AudioSource source;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, 2f) && hasCard &&!sprayed)
        {
            string s = hit.collider.gameObject.name;
            if (s.Equals("stone wall"))
            {
                saidIt = true;
                ShowInteraction.instance.changeInteract("Press R to write on wall");
                ShowInteraction.instance.interact("wall", true);
                if (Input.GetKeyDown(KeyCode.R))
                {
                    sprayed = true;
                    Quaternion sprayRotation = Quaternion.LookRotation(-hit.normal, Vector3.up);
                    Vector3 sprayPosition = hit.point + (hit.normal * 0.05f);
                    source.Play();
                    ShowInteraction.instance.changeInteract("Press E to Interact");
                    GameObject spawnedSpray = Instantiate(sprayPrefab, sprayPosition, sprayRotation);
                    DecalProjector projector = spawnedSpray.GetComponent<DecalProjector>();
                    if (projector != null && mat != null)
                    {
                        projector.material = mat;
                    }

                }
            }else
            {
                if (saidIt)
                {
                    ShowInteraction.instance.changeInteract("Press E to Interact");
                    
                    saidIt = false;
                }
                ShowInteraction.instance.interact("wall", false);
            }

        }else {
            ShowInteraction.instance.interact("wall", false);

        }
    }
    public void gotCard(int num)
    {
        ID = num; Debug.Log(ID);
        switch (ID)
        {
            case 1: { mat = cross; break; }
            case 2: { mat = ladder; break; }
            case 3: { mat = moon; break; }
            case 4: { mat = sun; break; }
            default: { break; }
        }
        hasCard = true;
    }
    public bool getSprayed()
    {
        return sprayed;
    }
    public int getID()
    {
        if (sprayed) return ID;
        return 0;
    }
}
