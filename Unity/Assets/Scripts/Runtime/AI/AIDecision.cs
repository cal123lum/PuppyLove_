using System.Collections.Generic;
using UnityEngine;

public enum DecisionResult {

    None,
    Failure, 

    Success,
}

public abstract class AIDecision : ScriptableObject
{
    public float decisionInterval = 0f;

    public virtual void InitDecision(HumanAI brain) {}
    public abstract bool MakeDecision(HumanAI brain);
    public virtual void FinishDecision(HumanAI brain) {}
}