using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.XR;

public class bed : MonoBehaviour
{
    private bool dayOver;
    public GameManager gameManager;
    private float desiredDuration = 1f;
    private float elaspedTime;
    [SerializeField] private GameObject player;
    public Image black;
    public bool isFading;
    public GameObject warning;
    private bool gone, warn;
    public playerSavedData playerSaving;
    public AudioSource source;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (isFading)
        {
            opac();
            return;
        }

        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, 2f))
        {
            string s = hit.collider.gameObject.name;
            if (s.Equals("bed") && dayOver)
            {
                ShowInteraction.instance.changeInteract("Press E to Interact");
                ShowInteraction.instance.interact("torch", true);
                if (Input.GetKeyDown(KeyCode.E))
                {
                    elaspedTime = 0f;
                    isFading = true;
                }
            }
        }
    }

    public void changeDay()
    {
        dayOver = true;
    }

    public void opac()
    {
        elaspedTime += Time.deltaTime;
        float percentageComplete = Mathf.Clamp01(elaspedTime / desiredDuration);
        black.color = new Color(0f, 0f, 0f, percentageComplete);
        player.GetComponent<FPSController>().enabled = false;

        if (percentageComplete >= 1f)
        {
            isFading = false;
            Destroy(black);
            Destroy(warning);
            player.GetComponent<FPSController>().enabled = true;
            gone = false;
            dayOver = false;
            gameManager.changeStatus();
            playerSaving.SaveGame();
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}