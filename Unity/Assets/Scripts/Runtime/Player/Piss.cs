
using Codice.CM.Common;
using UnityEditor;
using UnityEngine;

public class Piss : MonoBehaviour {
    bool hasPissed;
    float startTime = -1;

    public GameObject pissPrefab;
    private CapsuleCollider playerCollider;

    public float pissQueueTime = 5;

    public LayerMask floorLayer;
    public void QueuePiss()
    {
        // Debug.Log(name + " drank");
        startTime = Time.time;
    }

    void StartPiss()
    {
        // Debug.Log(name + " is pissing");
        startTime = Mathf.Infinity;
        GameObject puddle = Instantiate(pissPrefab);
        RaycastHit hit;
        Physics.Raycast(new Ray(transform.position, Vector3.down), out hit, 5, floorLayer);
        puddle.transform.position = hit.point + Vector3.up * 0.1f;
    }

    void Start()
    {
    }

    void Update()
    {
        if (startTime == -1) return;
        if (startTime + pissQueueTime < Time.time)
        {
            StartPiss();
        }
        Debug.DrawRay(transform.position, Vector3.down * 10, Color.red);
    }
}