using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu]
public class IdleState : AIState
{
    override public void OnEnterState(HumanAI brain)
    {
        Debug.Log("ladida");
    }

    
    override public void OnExitState(HumanAI brain)
    {
        Debug.Log("oh?");
    }
}