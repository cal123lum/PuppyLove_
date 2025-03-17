using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "AIState", menuName = "Scriptable Objects/AIState")]
public class AIState : ScriptableObject
{
    // public Color GizmoStateColor = Color.gray;

    public AITransition[] transitions;

    public void UpdateState(HumanAI brain)
    {
        UpdateTransitions(brain);
    }

    private void UpdateTransitions(HumanAI brain)
    {
        foreach (AITransition t in transitions)
        {
            bool result = t.decision.MakeDecision(brain);
            {
                brain.TransitionToState(result ? t.successState : t.failureState);
            }
        }
    }

    public virtual void OnEnterState() {}
    public virtual void OnExitState() {}
}

[System.Serializable]
public class AITransition
{
    public AIDecision decision;
    public AIState successState;
    public AIState failureState;
}
