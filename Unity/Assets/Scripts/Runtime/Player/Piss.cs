
using UnityEditor;
using UnityEngine;

public class Piss : MonoBehaviour {
    bool hasPissed;
    float startTime = -1;

    public GameObject pissPrefab;

    public float pissQueueTime = 5;
    public void QueuePiss()
    {
        Debug.Log(name + " drank");
        startTime = Time.time;
    }

    void StartPiss()
    {
        Debug.Log(name + " is pissing");
        startTime = Mathf.Infinity;
        GameObject puddle = Instantiate(pissPrefab);
        puddle.transform.position = gameObject.transform.position;
    }

    void Update()
    {
        if (startTime == -1) return;
        if (startTime + pissQueueTime < Time.time)
        {
            StartPiss();
        }
    }
}