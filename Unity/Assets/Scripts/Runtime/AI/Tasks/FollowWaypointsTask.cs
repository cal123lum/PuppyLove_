using UnityEngine;
using System.Collections.Generic;
using UnityEngine.AI;

[CreateAssetMenu]
public class FollowWaypointsTask : AITask
{
    Waypoint next;
    override public void StartTask(HumanAI brain)
    {
        if (brain.target == null) return;
        if (brain.target.TryGetComponent<Waypoint>(out Waypoint waypoint))
        {
            next = waypoint.nextWaypoint;
        }
    }

    override public void UpdateTask(HumanAI brain, int index)
    {
        var agent = brain.GetComponent<NavMeshAgent>();
        if (agent == null) return;
        float dist=agent.remainingDistance;
        if (dist!=Mathf.Infinity && agent.pathStatus==NavMeshPathStatus.PathComplete && agent.remainingDistance==0)
        {
            if (next.nextWaypoint == null)
            {
                brain.MarkTaskAsDone(index);
                return;
            }
            next = next.nextWaypoint;
            brain.target = next.gameObject;
        }
        agent.SetDestination(next.transform.position);
        agent.isStopped = false;
    }
}