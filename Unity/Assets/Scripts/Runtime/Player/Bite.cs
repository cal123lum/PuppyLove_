using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;

// attach this script to your player gameobject
// player needs RigidBody2D and some 2D collider
// your collectible objects need: 2D Collider with [x] Trigger and gameobject tag: "Item"

public class Bite : MonoBehaviour
{
    public Transform carryLocation; // this is empty gameobject as a child of player, object will be carried on this position
    GameObject currentItem = null;

    Pickupable pickupableObject;
    Interactable interactableObject;

    Animator anim;

    void Start()
    {
        anim = GetComponent<Animator>();
    }

    public void OnBite(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed) return;
        if (currentItem!=null && currentItem.transform.parent == carryLocation)
        {
            currentItem.transform.parent = null;
            currentItem.GetComponent<Rigidbody>().isKinematic = false;

            currentItem = null;
        } else if (pickupableObject != null) {
            if (Vector3.Distance(pickupableObject.transform.position, transform.position) >= pickupableObject.pickupCollider.radius)
            {
                pickupableObject = null;
                Debug.Log("too far");
                return;
            }
            currentItem = pickupableObject.gameObject;
            currentItem.GetComponent<Rigidbody>().isKinematic = true;

            pickupableObject.Pickup(carryLocation.gameObject);
            anim.SetTrigger("biteTrigger");
            pickupableObject.OnPickUp.AddListener(OnCurrentItemPickedUp);
            currentItem.transform.localPosition = Vector3.zero;
        } else if (interactableObject != null) {
            interactableObject.GetComponent<Interactable>().OnInteract.Invoke(gameObject);
            anim.SetTrigger("biteTrigger");
        }
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<Pickupable>(out Pickupable pickupable) && currentItem == null)
        {
            // take reference to that collided object
            pickupableObject = pickupable;
        }
        if (other.TryGetComponent<Interactable>(out Interactable interactable))
        {
            interactableObject = interactable;
        }
    }

    public void OnCurrentItemPickedUp(GameObject who, Pickupable what)
    {
        if (who == carryLocation.gameObject) return;
        currentItem = null;
        what.OnPickUp.RemoveListener(OnCurrentItemPickedUp);
    }

    void OnTriggerExit(Collider other)
    {
        if (other.gameObject == pickupableObject)
        {
            // take reference to that collided object
            pickupableObject = null;
        }
        if (other.GetComponent<Interactable>())
        {
            interactableObject = null;
        }
    }
}
