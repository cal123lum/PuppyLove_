using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu]
public class OrDecision : AIDecision
{
    public List<AIDecision> decisions;


    override public bool MakeDecision(HumanAI brain) 
    {
        foreach (AIDecision d in decisions)
        {
            bool result = d.MakeDecision(brain);
            if (result) return true;
        }
        return false;
    }
}
