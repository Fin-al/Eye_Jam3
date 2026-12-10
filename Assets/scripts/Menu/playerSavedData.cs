using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using UnityEngine;
using UnityEngine.AI;

public class playerSavedData : MonoBehaviour
{
    [Header("Drag these in")]
    public Transform playerTransform;
    public Transform mainCam;
    public Transform ogPosforCamera;
    public GameManager manager;
 
    public int gameStatus;
  
    private bool saving;


    void Awake()
    {
        saving = false;

    }
    private void Update()
    {
        /* if (saving)
         {

         }*/
    }
    public void SaveGame()
    {
        Debug.Log("GAME IS SAVING");
        PlayData playData = new PlayData();
        playData.position = new float[] { playerTransform.position.x, playerTransform.position.y, playerTransform.position.z };
        playData.cameraPos = new float[] { 0f, 0.626f, 0f };
        playData.cameraRot = new float[] { ogPosforCamera.rotation.x, ogPosforCamera.rotation.y, ogPosforCamera.rotation.z };
        playData.gameStatus = GameManager.gameStatus;
        playData.countFails = manager.count ;
        
        string json = JsonUtility.ToJson(playData);
        string path = Path.Combine(Application.persistentDataPath, "playerData.json");
        System.IO.File.WriteAllText(path, json);
    }
    public void load()
    {
        string path = Path.Combine(Application.persistentDataPath, "playerData.json");
        if (File.Exists(path))
        {
            Debug.Log("GAME IS LOADING");
            string json = System.IO.File.ReadAllText(path);
            PlayData loadData = JsonUtility.FromJson<PlayData>(json);

            playerTransform.position = new Vector3(loadData.position[0], loadData.position[1], loadData.position[2]);
            Vector3 loadedPosition = new Vector3(loadData.position[0], loadData.position[1], loadData.position[2]);


            manager.count = loadData.countFails;
            mainCam.position = new Vector3(loadData.cameraPos[0], loadData.cameraPos[1], loadData.cameraPos[2]);
            Vector3 loadedCameraPos = new(loadData.cameraPos[0], loadData.cameraPos[1], loadData.cameraPos[2]);

            mainCam.eulerAngles = new Vector3(loadData.cameraRot[0], loadData.cameraRot[1], loadData.cameraRot[2]);
            Vector3 loadCameraRot = new Vector3(loadData.cameraRot[0], loadData.cameraRot[1], loadData.cameraRot[2]);
            //load all the values
            playerTransform.position = loadedPosition;
            mainCam.localPosition = loadedCameraPos;
            mainCam.eulerAngles = loadCameraRot;
 
            GameManager.gameStatus = loadData.gameStatus;
 
           
        }
        else
        {
            Debug.LogWarning("FILE NOT FOUND");
        }
    }
    public bool check()
    {
        string path = Path.Combine(Application.persistentDataPath, "playerData.json");
        if (File.Exists(path))
        {
            return true;
        }
        else return false;
    }
    public void delete()
    {
        string path = Path.Combine(Application.persistentDataPath, "playerData.json");
        if (File.Exists(path))
        {
            File.Delete(path);
            Debug.Log("FILE IS GONE");
        }
        else return;
    }
    IEnumerator savingImage()
    {


        yield return null;
    }
}
