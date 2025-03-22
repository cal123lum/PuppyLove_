using UnityEngine;
using System.Collections.Generic;
using UnityEngine.AI;

[CreateAssetMenu]
public class PickupTask : AITask
{
    override public void StartTask(HumanAI brain)
    {
        if (brain.target.TryGetComponent<Pickupable>(out Pickupable pickupable))
        {
            pickupable.transform.parent = brain.hand;

            if (brain.target.TryGetComponent<Rigidbody>(out Rigidbody rigidbody))
            {
                rigidbody.isKinematic = true;
            }
        }
    }
}