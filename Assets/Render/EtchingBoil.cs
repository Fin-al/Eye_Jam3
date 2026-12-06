using UnityEngine;

public class EtchingBoil : MonoBehaviour
{
    public float framesPerSecond = 10;

    void Update()
    {
        Shader.SetGlobalFloat("_BoilTime", Mathf.Floor(Time.time * framesPerSecond));
    }
}