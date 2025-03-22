using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "AIState", menuName = "Scriptable Objects/AIState")]
public class AIState : ScriptableObject
{
    // public Color GizmoStateColor = Color.gray;

    public AITransition[] transitions;

    public AITask[] tasks;

    public void StartState(HumanAI brain)
    {
        foreach (AITask t in tasks)
        {
            t.StartTask(brain);
        }
        foreach (AITransition t in transitions)
        {
            t.decision.InitDecision(brain);
        }
        OnEnterState(brain);
    }
    public void ExitState(HumanAI brain)
    {
        foreach (AITransition t in transitions)
        {
            t.decision.FinishDecision(brain);
        }
        OnExitState(brain);
    }

    public void UpdateState(HumanAI brain)
    {
        UpdateTasks(brain);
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

    private void UpdateTasks(HumanAI brain)
    {
        if (tasks == null) return;
        for (int i = 0; i < tasks.Length; i++)
        {
            if (tasks[i] == null) continue;
            tasks[i].UpdateTask(brain, i);
        }
    }

    public virtual void OnEnterState(HumanAI brain) {}

    public virtual void OnUpdateState(HumanAI brain) {}
    public virtual void OnExitState(HumanAI brain) {}
}

[System.Serializable]
public class AITransition
{
    public AIDecision decision;
    public AIState successState;
    public AIState failureState;
}
