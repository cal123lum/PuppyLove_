using UnityEngine;

[CreateAssetMenu]
public class CheckHosePluggedInDecision : AIDecision
{

    override public bool MakeDecision(HumanAI brain) 
    {
        // get hose component of brain.target
        // return false if no component
        // return hose.pluggedIn otherwise
        return false;
    }
}