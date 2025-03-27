using UnityEngine;

public class Sniff : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        Debug.Log(transform.parent.name + " collided with " + other.name);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
