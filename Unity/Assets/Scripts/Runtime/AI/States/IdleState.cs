using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu]
public class IdleState : AIState
{
    override public void OnEnterState()
    {
        Debug.Log("ladida");
    }

    override public void OnExitState()
    {
        Debug.Log("oh?");
    }
}