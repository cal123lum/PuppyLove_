using UnityEngine;
using Unity.Behavior;
using System.Collections.Generic;
using UnityEngine.AI;

[CreateAssetMenu]
public class LookTowardsTask : AITask
{
    override public void StartTask(HumanAI brain)
    {

    }

    override public void UpdateTask(HumanAI brain, int index)
    {
        brain.transform.LookAt(brain.target.transform);
    }
}