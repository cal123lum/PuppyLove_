using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu]
public class LookAtState : AIState
{
    override public void OnEnterState()
    {
        Debug.Log("looking at player");
    }

    override public void OnExitState()
    {
        Debug.Log("must have been the wind");
    }
}