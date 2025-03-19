

using UnityEngine;

public class Eyes : Sensor
{
    public float fov;

    public LayerMask obstacleLayer;

    public Transform eyes;

    override public bool Filter(GameObject other) => isInFOV(other.transform.position);
    
    public bool isInFOV(Vector3 object_center) {
        var dir_to_target = object_center - eyes.position;

        var distance = Vector3.Distance(object_center, eyes.position);

        if (distance > sphereCollider.radius) return false;

        Vector3 eye_forward = Vector3.ProjectOnPlane(eyes.forward, transform.up);

        float angle = Vector3.Angle(eye_forward, dir_to_target);

        if (angle > fov/2)
        {
            return false;
        }
        if (Physics.Raycast(eyes.position, dir_to_target, out RaycastHit hit, distance, obstacleLayer))
        {
            return false;
        }
        else {
            Debug.Log("can see");
            return true;
        }
    }
}