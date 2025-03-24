using UnityEngine;
using System.Collections.Generic;
using UnityEngine.AI;

[CreateAssetMenu]
public class StopNavAgentTask : AITask
{
    Waypoint next;
    override public void StartTask(HumanAI brain)
    {
        if (brain.TryGetComponent<NavMeshAgent>(out NavMeshAgent agent))
        {
            agent.isStopped = true;
        }
    }

    public override void UpdateTask(HumanAI brain, int index)
    {
        if (!brain.TryGetComponent<NavMeshAgent>(out NavMeshAgent agent)) return;
        if (Vector3.Distance(agent.velocity, Vector3.zero) < 0.1)
        {
            brain.MarkTaskAsDone(index);
        }
    }
}