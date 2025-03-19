using UnityEngine;
using Unity.Behavior;
public class AITask : ScriptableObject
{
    private BlackboardVariable<GameObject> target;

    public void StartTask(HumanAI brain)
    {
        if (!brain.TryGetComponent<BehaviorGraphAgent>(out var agent)) return;

        agent.Graph = behaviourGraph;
        behaviourGraph.Start();
    }

    public void UpdateTask(HumanAI brain)
    {
        behaviourGraph.BlackboardReference.SetVariableValue<GameObject>("Target", target);
        behaviourGraph.Tick();
    }
    
    public BehaviorGraph behaviourGraph = new();
}