using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Events;

public class HumanAI : MonoBehaviour
{
    public Transform eyes;
    public Transform hand;

    public GameObject target;

    private AIState currentState;

    public AIState defaultState;
    public AIState onBarkState;

    public GameObject water;

    // invoked when a zone enclosing the human is activated
    public UnityEvent<HumanAI, AIZone> OnZoneActivate;

    private bool[] tasksDone;
    public bool[] tasksStarted;

    public void TransitionToState(AIState nextState)
    {
        if (nextState == currentState) return;
        if (nextState == null) 
            return; // empty -> do nothing
        // Debug.Log("transitioning from " + currentState.name +" to " + nextState.name);
        if (currentState != null)
            currentState.ExitState(this);
        tasksDone = new bool[nextState.tasks.Length > 0 ? nextState.tasks.Length : 1];
        tasksStarted = new bool[nextState.tasks.Length > 0 ? nextState.tasks.Length : 1];
        nextState.StartState(this);
        currentState = nextState;
    }

    public bool TaskDone(int index)
    {
        return tasksDone[index % tasksDone.Length];
    }

    public bool AllTasksDone()
    {
        bool result = true;
        foreach (bool done in tasksDone)
        {
            result &= done;
        }
        return result;
    }
    public void MarkTaskAsDone(int index)
    {
        tasksDone[index % tasksDone.Length] = true;

        if (index + 1 < currentState.tasks.Length && currentState.tasks[index+1].waitForPreviousTask)
        {
            currentState.tasks[index + 1].StartTask(this);
            tasksStarted[index + 1] = true;
        }

        if (index + 1 == currentState.tasks.Length && currentState.loopTasks)
        {
            tasksStarted = new bool[currentState.tasks.Length];
            tasksDone = new bool[currentState.tasks.Length];
            currentState.StartTasks(this);
        }
    }

    public void OnBark(HumanAI human, AIZone who)
    {
        Debug.Log(this.name + " heard bark from" + who.gameObject.name);
        target = who.gameObject;
        TransitionToState(onBarkState);
    }

    void Update()
    {
        currentState.UpdateState(this);
    }

    void Start()
    {
        TransitionToState(defaultState);
    }
}
