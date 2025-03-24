using UnityEngine;
using System.Collections.Generic;
using UnityEngine.AI;

[CreateAssetMenu]
public class LookTowardsTask : AITask
{
    override public void StartTask(HumanAI brain)
    {
        if (brain.target == null) return;
        // Debug.Log("looking towards " + brain.target.name);
        brain.transform.LookAt(brain.target.transform);
    }

    override public void UpdateTask(HumanAI brain, int index)
    {
        if (brain.target == null) return;
        brain.transform.LookAt(brain.target.transform);
        brain.MarkTaskAsDone(index);
    }
}