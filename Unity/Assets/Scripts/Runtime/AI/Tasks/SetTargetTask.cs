using UnityEngine;
using System.Collections.Generic;
using UnityEngine.AI;
using Codice.CM.Common;

[CreateAssetMenu]
public class SetTargetTask : AITask
{
    public TargetType targetType;
    public string tag;
    public Component component;
    override public void StartTask(HumanAI brain)
    {
        
    }


    private void closestWithTag(HumanAI brain) {
        GameObject closest = null;
        foreach (GameObject g in GameObject.FindGameObjectsWithTag(tag))
        {
            if (closest == null)
            {
                closest = g;
                continue;
            }
            if (Vector3.Distance(closest.transform.position, brain.gameObject.transform.position) > Vector3.Distance(g.transform.position, brain.gameObject.transform.position))
            {
                closest = g;
            }
        }

        if (closest == null) Debug.LogWarning("couldn't find any objects with tag " + tag);
        // else Debug.Log("found target " + closest.name);

        brain.target = closest == null ? brain.target : closest;
    }

    override public void UpdateTask(HumanAI brain, int index)
    {
        switch (targetType) {
            case TargetType.ClosestWithTag:
                closestWithTag(brain);
                break;
            case TargetType.ClosestWithComponent:
                break;
        }
        brain.MarkTaskAsDone(index);
    }
}

public enum TargetType
{
    ClosestWithTag,
    ClosestWithComponent,
}