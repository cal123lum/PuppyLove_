using UnityEngine;
using System.Collections.Generic;
using UnityEngine.AI;

[CreateAssetMenu]
public class SetAnimTriggerTask : AITask
{
    public string triggerName;

    public override void StartTask(HumanAI brain)
    {
        if (brain.TryGetComponent(out Animator anim))
        {
            anim.SetTrigger(triggerName);
        }
    }
}