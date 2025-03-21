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

    public abstract bool MakeDecision(HumanAI brain);
}