using UnityEngine;
using System.Collections.Generic;
using UnityEngine.AI;

[CreateAssetMenu]
public class LookTowardsTask : AITask
{
    public float lookRotationSpeed = 10;
    override public void StartTask(HumanAI brain)
    {
        if (brain.target == null) return;
        // Debug.Log("looking towards " + brain.target.name);
        // brain.transform.LookAt(brain.target.transform);
    }

    override public void UpdateTask(HumanAI brain, int index)
    {
        if (brain.target == null) return;
        // brain.transform.LookAt(brain.target.transform);
        Vector3 targetDir = brain.target.transform.position - brain.transform.position;
        targetDir.Normalize();
        Quaternion targetrot = Quaternion.LookRotation(targetDir);
        brain.transform.rotation = Quaternion.Slerp(brain.transform.rotation, targetrot, lookRotationSpeed * Time.deltaTime);
        if (Mathf.Approximately(Quaternion.Angle(brain.transform.rotation, targetrot),0))
        {
            brain.MarkTaskAsDone(index);
        }
    }
}