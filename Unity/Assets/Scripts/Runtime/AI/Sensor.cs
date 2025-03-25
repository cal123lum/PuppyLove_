using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(SphereCollider))]
public class Sensor : MonoBehaviour {
    public List<string> targetTags = new();
    
    public List<Transform> detectedObjects = new(10);
    protected SphereCollider sphereCollider;

    void Start() {
        sphereCollider = GetComponent<SphereCollider>();
        sphereCollider.isTrigger = true;
        
        Collider[] colliders = Physics.OverlapSphere(sphereCollider.center, sphereCollider.radius);
        foreach (var c in colliders) {
            ProcessTrigger(c, transform => detectedObjects.Add(transform));
        }
    }

    void OnTriggerEnter(Collider other) {
        ProcessTrigger(other, transform => detectedObjects.Add(transform));
    }

    void OnTriggerExit(Collider other) {
        ProcessTrigger(other, transform => detectedObjects.Remove(transform));
    }

    void ProcessTrigger(Collider other, Action<Transform> action) {
        if (other.CompareTag("Untagged")) return;

        foreach (string t in targetTags) {
            if (other.CompareTag(t)) {
                action(other.transform);
            }
        }
    }

    public virtual bool Filter(GameObject other) {return true;}

    public Transform GetClosestTarget(string tag) {
        if (detectedObjects.Count == 0) return null;
        
        Transform closestTarget = null;
        float closestDistanceSqr = Mathf.Infinity;
        Vector3 currentPosition = transform.position;

        foreach (Transform potentialTarget in detectedObjects) {
                if (!Filter(potentialTarget.gameObject)) continue;
                Vector3 directionToTarget = potentialTarget.position - currentPosition;
                float dSqrToTarget = directionToTarget.sqrMagnitude;
                if (dSqrToTarget < closestDistanceSqr) {
                    closestDistanceSqr = dSqrToTarget;
                    closestTarget = potentialTarget;
                }
        }
        return closestTarget;
    }
}
