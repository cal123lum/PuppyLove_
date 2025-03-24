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

    GameObject pickupableObject;
    GameObject interactableObject;

    void Start()
    {

    }

    public void OnBite(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed) return;
        if (currentItem!=null && currentItem.transform.parent == carryLocation)
        {
            // remove as child
            currentItem.transform.parent = null;
            currentItem.GetComponent<Rigidbody>().isKinematic = false;

            //set position near player
            // currentItem.position = transform.GetComponent<SpriteRenderer>().bounds.max;

            // release reference
            currentItem = null;
        } else if (pickupableObject != null) {
            //GameObject tapObject = pickupableObject.transform.parent.gameObject;
            currentItem = pickupableObject;
            currentItem.GetComponent<Rigidbody>().isKinematic = true;

            // move it to carrying point
            // make it as a child of player, so it moves along with player
            currentItem.transform.SetParent(carryLocation, false);
            currentItem.transform.localPosition = Vector3.zero;
            // GetComponent<PlayerController>().sendHoseUnplugged(currentItem, tapObject);
        } else if (interactableObject != null) {
            interactableObject.GetComponent<Interactable>().OnInteract.Invoke(gameObject);
        }
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<Pickupable>() && currentItem == null)
        {
            // take reference to that collided object
            pickupableObject = other.gameObject;
        }
        if (other.GetComponent<Interactable>())
        {
            interactableObject = other.gameObject;
        }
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
