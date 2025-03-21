using UnityEngine;
using System.Collections.Generic;
using UnityEngine.AI;

[CreateAssetMenu]
public class LookTowardsTask : AITask
{
    override public void StartTask(HumanAI brain)
    {
        brain.transform.LookAt(brain.target.transform);
    }

    override public void UpdateTask(HumanAI brain, int index)
    {
        brain.transform.LookAt(brain.target.transform);
    }
}