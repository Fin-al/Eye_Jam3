using UnityEngine;
using UnityEngine.Rendering.Universal;

public class garland : MonoBehaviour
{
    public letterTask letter;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, 2f) && letter.letter())
        {
          
            string s = hit.collider.gameObject.name;
            if (s.Equals("garland"))
            {
                ShowInteraction.instance.interact("garland", true);
            }
            else
            {
                
                ShowInteraction.instance.interact("garland", false);
            }

        }
        else
        {

            ShowInteraction.instance.interact("garland", false);
        }
    }
}
