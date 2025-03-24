using UnityEngine;
using System.Collections.Generic;
using UnityEngine.AI;

[CreateAssetMenu]
public class PutDownTask : AITask
{
    override public void StartTask(HumanAI brain)
    {
        if (brain.hand.childCount == 0)
        {
            Debug.Log("no hand children");
        }

        Pickupable pickupable = brain.hand.GetComponentInChildren<Pickupable>(true);

        if (pickupable == null) {
            GameObject obj = brain.hand.GetChild(0).gameObject;
            if (obj.TryGetComponent<PlayerMover>(out PlayerMover pm))
            {
                pm.enabled = true;
                pm.transform.parent = null;
            } else {
                obj.transform.parent = brain.target.transform;
            }
            return;
        }
        Debug.Log("attaching " + pickupable.name + " to " + brain.target.name);
        if (pickupable.transform != brain.target.transform) {
            pickupable.transform.parent = brain.target.transform;
        } else {
            Debug.LogWarning("tried to parent object in hands to itself");
        }
    }
}