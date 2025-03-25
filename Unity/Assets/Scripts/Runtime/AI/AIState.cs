using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "AIState", menuName = "Scriptable Objects/AIState")]
public class AIState : ScriptableObject
{
    // public Color GizmoStateColor = Color.gray;

    public AITransition[] transitions;

    public AITask[] tasks = new AITask[0];

    public bool loopTasks;

    public void StartState(HumanAI brain)
    {
        StartTasks(brain);
        foreach (AITransition t in transitions)
        {
            if (t.decision == null)
            {
                Debug.LogWarning("empty decision in " + name);
                brain.enabled = false;
                continue;
            }
            t.decision.InitDecision(brain);
        }
        OnEnterState(brain);
    }

    public void StartTasks(HumanAI brain)
    {
        for (int i = 0; i < tasks.Length; i++)
        {
            AITask t = tasks[i];
            if (t == null)
            {
                Debug.LogWarning("null task in " + name + " at index " + i);
                continue;
            }
            if (!t.waitForPreviousTask)
            {
                t.StartTask(brain);
                brain.tasksStarted[i] = true;
            }
        }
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
            if (!brain.TaskDone(i) && brain.tasksStarted[i])
            {
                tasks[i].UpdateTask(brain, i);
            }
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
