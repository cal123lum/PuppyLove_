using System;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(SphereCollider))]
[RequireComponent(typeof(Rigidbody))]
public class Pickupable : MonoBehaviour
{
    public SphereCollider pickupCollider;

    [SerializeField]
    public UnityEvent<GameObject, Pickupable> OnPickUp;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pickupCollider = GetComponent<SphereCollider>();
        pickupCollider.isTrigger = true;
    }

    public void Pickup(GameObject other)
    {
        transform.parent = other.transform;
        OnPickUp.Invoke(other, this);
    }
}
