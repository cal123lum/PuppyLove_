using UnityEngine;
using System.Collections.Generic;
using UnityEngine.AI;

[CreateAssetMenu]
public class ChaseTargetTask : AITask
{
    Vector3 lastKnownPosition;
    override public void StartTask(HumanAI brain)
    {
    }

    override public void UpdateTask(HumanAI brain, int index)
    {
        if (brain.target != null)
        {
            lastKnownPosition = brain.target.transform.position;
        }
        var agent = brain.GetComponent<NavMeshAgent>();
        if (agent == null) return;
        agent.SetDestination(lastKnownPosition);
        agent.isStopped = false;
        float dist=agent.remainingDistance;
        if (dist!=Mathf.Infinity && agent.pathStatus==NavMeshPathStatus.PathComplete && agent.remainingDistance==0)
        {
            brain.MarkTaskAsDone(index);
        }
    }
}