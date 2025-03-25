using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu]
public class AndDecision : AIDecision
{
    public List<AIDecision> decisions;


    override public bool MakeDecision(HumanAI brain) 
    {
        foreach (AIDecision d in decisions)
        {
            bool result = d.MakeDecision(brain);
            if (!result) return false;
        }
        return true;
    }
}
