using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;
using Unity.VectorGraphics;

public class videos : MonoBehaviour
{
    public VideoPlayer videoPlayer;

    public playerSavedData saved;
     

    void Start()
    {
        saved.delete();
        Cursor.lockState = CursorLockMode.None; // unlock mouse
        Cursor.visible = true;
        if (videoPlayer == null)
            videoPlayer = GetComponent<VideoPlayer>();

        // Make sure looping is off so it doesn't restart before transitioning
        videoPlayer.isLooping = false;

        // Subscribe to the end event
        videoPlayer.loopPointReached += OnVideoEnd;
    }

    void OnVideoEnd(VideoPlayer vp)
    {
      
        SceneManager.LoadScene(0);
    }

    void OnDestroy()
    {
        // Clean up the event listener when the scene unloads
        if (videoPlayer != null)
            videoPlayer.loopPointReached -= OnVideoEnd;
    }
}
