using UnityEngine;
using UnityEngine.InputSystem.XR;

[CreateAssetMenu]
public class LookForDecision : AIDecision
{
    public float detectionRadius = 5.0f;

    public float fov = 180;

    //public LookForDecisionType type = LookForDecisionType.CurrentTarget;

    public string lookForTag;

    public LayerMask obstacleLayer;
    override public bool MakeDecision(HumanAI brain) 
    {
        foreach (GameObject g in GameObject.FindGameObjectsWithTag(lookForTag))
        {
            if (isInFOV(brain, g.transform.position))
            {
                brain.target = g;
                return true;
            }
        }
        return false;
    }

    bool isInFOV(HumanAI brain, Vector3 object_center) {
        var dir_to_target = object_center - brain.eyes.position;

        var distance = Vector3.Distance(object_center, brain.eyes.position);

        if (distance > detectionRadius) return false;

        Vector3 eye_forward = Vector3.ProjectOnPlane(brain.eyes.forward, brain.transform.up);

        float angle = Vector3.Angle(eye_forward, dir_to_target);

        if (angle > fov/2)
        {
            return false;
        }
        if (Physics.Raycast(brain.eyes.position, dir_to_target, out RaycastHit hit, distance, obstacleLayer))
        {
            return false;
        }
        else {
            return true;
        }
    }
}

public enum LookForDecisionType
{
    AnyWithTag,
    CurrentTarget
}