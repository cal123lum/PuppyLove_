using UnityEngine;

public class Sniff : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        Debug.Log(transform.parent.name + " collided with " + other.name);
        trySniff(true);
    }
    
    void OnTriggerExit(Collider other)
    {
        Debug.Log(transform.parent.name + " left " + other.name);
        trySniff(false);
    }
    void trySniff(bool value) {
        GameObject heart = GameObject.FindGameObjectWithTag("heartui");
        if (heart == null)
        {
            Debug.LogWarning("no heart ui for sniff");
            return;
        }
        heart.GetComponent<LoveUI>().Sniff(transform.parent.gameObject, value);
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
