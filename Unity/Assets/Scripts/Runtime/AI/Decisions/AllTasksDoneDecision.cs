using UnityEngine;

[CreateAssetMenu]
public class AllTasksDoneDecision : AIDecision
{
    [SerializeField]
    public float detectionRadius = 5.0f;

    override public bool MakeDecision(HumanAI brain) 
    {
        return brain.AllTasksDone();
    }
}