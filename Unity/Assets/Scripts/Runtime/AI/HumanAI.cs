using UnityEngine;
using UnityEngine.Events;

public class HumanAI : MonoBehaviour
{
    public Transform eyes;

    public GameObject target;

    public AIState currentState;
    public AIState onBarkState;

    // invoked when a zone enclosing the human is activated
    public UnityEvent<HumanAI, AIZone> OnZoneActivate;

    public void TransitionToState(AIState nextState)
    {
        if (nextState == currentState) return;
        if (nextState == null) 
            return; // empty -> do nothing
        // Debug.Log("transitioning from " + currentState.name +" to " + nextState.name);
        currentState.OnExitState(this);
        nextState.OnEnterState(this);
        foreach (AITask t in nextState.tasks) t.StartTask(this);
        currentState = nextState;
    }

    public void TaskComplete(int index)
    {
        if (currentState.tasks[index] == null) return;
        //currentState.tasks[index];
    }

    public void OnBark(HumanAI human, AIZone who)
    {
        Debug.Log(this.name + "heard bark from" + who.gameObject.name);
        target = who.gameObject;
        TransitionToState(onBarkState);
    }

    void Update()
    {
        currentState.UpdateState(this);
    }

    void Start()
    {
    }
}
