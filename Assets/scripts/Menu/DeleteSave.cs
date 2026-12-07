using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeleteSave : MonoBehaviour
{
    public playerSavedData save;
    private GameObject room;
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F1))
        {
            save.delete();
        }
        if (Input.GetKeyDown(KeyCode.F2))
        {
            save.SaveGame();
        }
    }
}
