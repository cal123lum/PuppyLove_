using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu]
public class LookAtState : AIState
{
    override public void OnEnterState(HumanAI brain)
    {
        Debug.Log("looking at player");
    }

    override public void OnExitState(HumanAI brain)
    {
        Debug.Log("must have been the wind");
    }
}