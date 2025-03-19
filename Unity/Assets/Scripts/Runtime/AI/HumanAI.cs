using UnityEngine;
using UnityEngine.Events;

public class HumanAI : MonoBehaviour
{
    public Transform eyes;

    public GameObject target;

    public AIState currentState;

    // invoked when a zone enclosing the human is activated
    public UnityEvent<HumanAI, AIZone> OnZoneActivate;

    public void TransitionToState(AIState nextState)
    {
        if (nextState == currentState) return;
        if (nextState == null) return;
        // Debug.Log("transitioning from " + currentState.name +" to " + nextState.name);
        currentState.OnExitState(this);
        nextState.OnEnterState(this);
        currentState = nextState;
    }

    public void TaskComplete(int index)
    {
        if (currentState.tasks[index] == null) return;
        //currentState.tasks[index];
    }

    public void OnBark(HumanAI human, AIZone who)
    {
        Debug.Log(human.name + " heard bark from " + who.name);
    }

    void Update()
    {
        currentState.UpdateState(this);
    }

    void Start()
    {
    }
}
