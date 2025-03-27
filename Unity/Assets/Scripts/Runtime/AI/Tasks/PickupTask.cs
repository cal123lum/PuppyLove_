using UnityEngine;
using System.Collections.Generic;
using UnityEngine.AI;

[CreateAssetMenu]
public class PickupTask : AITask
{
    public PickupType pickupType;
    override public void StartTask(HumanAI brain)
    {
        switch (pickupType)
        {
            case PickupType.PickupableComponent:
                PickupPickupable(brain);
                break;
            case PickupType.ForcePickup:
                ForcePickup(brain);
                break;
        }
        if (brain.TryGetComponent(out Animator animator))
        {
            animator.SetTrigger("pickupTrigger");
        }
    }

    void ForcePickup(HumanAI brain)
    {
        if (brain.target == null) return;
        brain.target.transform.parent = brain.hand;

        if (brain.target.TryGetComponent<Rigidbody>(out Rigidbody rigidbody))
        {
            rigidbody.isKinematic = true;
        }
        if (brain.target.TryGetComponent<PlayerMover>(out PlayerMover pm))
        {
            pm.enabled = false;
        }
    }

    void PickupPickupable(HumanAI brain)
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

public enum PickupType {
    PickupableComponent,
    ForcePickup
}