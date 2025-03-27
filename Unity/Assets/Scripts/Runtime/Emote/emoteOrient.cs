using UnityEngine;
using UnityEngine.Serialization;

public class EmoteOrient : MonoBehaviour
{
    /* Orients emote bubble to main camera */

    [FormerlySerializedAs("camera_pos")] public Transform cameraToFollow;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() 
    {
        if (!cameraToFollow)
        {
            Debug.LogError("No camera object assigned");
        }
        

    }

    // Update is called once per frame
    void Update()
    {
        transform.LookAt(cameraToFollow.position);
    }
}