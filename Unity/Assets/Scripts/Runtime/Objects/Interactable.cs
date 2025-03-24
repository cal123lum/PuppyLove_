using System;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(SphereCollider))]
public class Interactable : MonoBehaviour
{
    SphereCollider interactableCollider;

    [SerializeField]
    public UnityEvent<GameObject> OnInteract;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        interactableCollider = GetComponent<SphereCollider>();
        interactableCollider.isTrigger = true;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

