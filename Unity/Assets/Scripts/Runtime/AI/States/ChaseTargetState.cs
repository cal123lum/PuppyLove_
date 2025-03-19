using UnityEngine;
using UnityEngine.AI;

[CreateAssetMenu(fileName = "ChaseTargetState", menuName = "Scriptable Objects/ChaseTargetState")]
public class ChaseTargetState : AIState
{
    public override void OnEnterState(HumanAI brain)
    {
        Debug.Log("coming for you");
    }
    
    override public void OnUpdateState(HumanAI brain)
    {
        Debug.Log("coming for you");       
    }

    public override void OnExitState(HumanAI brain)
    {
        Debug.Log("lost em");
    }
}
