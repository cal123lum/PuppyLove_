
using UnityEngine;

[CreateAssetMenu]
public class ProximityDecision : AIDecision
{
    [SerializeField]
    public float detectionRadius = 5.0f;

    override public bool MakeDecision(HumanAI brain) 
    {
        if (brain.target == null) return false;
        return Vector3.Distance(brain.gameObject.transform.position, brain.target.transform.position) < detectionRadius;
    }
}