 
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class StepsALL : MonoBehaviour
{
    public List<AudioClip> metalFS, concFS, rockFS, waterFS, deepFS; //LIST FOR AUDIO
    public PlayerObject player;
    public FPSController sprint;
    [SerializeField] private AudioSource source = null;
    [SerializeField] private float soundRange = 25;

    enum FSMaterial
    {
        Metal, Conc, Rock, Water, Deep, None // TAGS
    }
    private AudioSource footstepSource;
    void Start()
    {
        footstepSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {

    }
    private FSMaterial SurfaceSelect()
    {
        RaycastHit hit;
        Ray ray = new Ray(transform.position + Vector3.up * 0.5f, -Vector3.up);
        Material surface;
        if (Physics.Raycast(ray, out hit, 5.0f))
        {

            Renderer surfaceRender = hit.collider.gameObject.GetComponentInChildren<Renderer>();
            if (surfaceRender)
            {

                surface = surfaceRender ? surfaceRender.sharedMaterial : null;
                if (hit.collider.gameObject.tag == "Wood")
                {
                    player.StepCoolDowntime = 1;
                    return FSMaterial.Metal;
                }
                else if (hit.collider.gameObject.tag == "Conc")
                {
                    player.StepCoolDowntime = 1f;
                    return FSMaterial.Conc;
                }
                else if (hit.collider.gameObject.tag == "Rock")
                {
                    player.StepCoolDowntime = 1f;
                    return FSMaterial.Rock;
                }
                else if (hit.collider.gameObject.tag == "Water")
                {
                    player.StepCoolDowntime = 1f;
                    return FSMaterial.Water;
                }
                else if (hit.collider.gameObject.tag == "Deep")
                {
                    player.StepCoolDowntime = 1.5f;
                    return FSMaterial.Deep;
                }
                return FSMaterial.None;
            }
            else
                return FSMaterial.None;
        }
        else
            return FSMaterial.None;
    }

    public void PlayFootSteps()
    {
        AudioClip clip = null;
        FSMaterial surface = SurfaceSelect();

        switch (surface)
        {
            case FSMaterial.Metal:
                clip = metalFS[Random.Range(0, metalFS.Count)];
                break;
            case FSMaterial.Conc:
                clip = concFS[Random.Range(0, metalFS.Count)];
                break;
            case FSMaterial.Rock:
                clip = rockFS[Random.Range(0, metalFS.Count)];
                break;
            case FSMaterial.Water:
                clip = waterFS[Random.Range(0, metalFS.Count)];
                break;
            case FSMaterial.Deep:
                clip = deepFS[Random.Range(0, metalFS.Count)];
                break;
            case FSMaterial.None:
                break;
            default:
                break;
        }
        //Debug.Log(surface);
        if (surface != FSMaterial.None)
        {
           
            footstepSource.clip = clip;
            if (sprint.isRealRun())
            {
                footstepSource.volume = Random.Range(0.50f, 0.60f);
                footstepSource.pitch = Random.Range(0.8f, 1.2f);
             

            }
            else
            {
                footstepSource.volume = Random.Range(0.01f, 0.10f);
                footstepSource.pitch = Random.Range(0.8f, 1.2f);
                

            }

            footstepSource.Play();

            
        }
    }
}
