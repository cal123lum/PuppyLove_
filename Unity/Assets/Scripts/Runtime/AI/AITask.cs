using UnityEngine;
using Unity.Behavior;
using System.Collections.Generic;
public class AITask : ScriptableObject
{
    public virtual void StartTask(HumanAI brain)
    {

    }

    public virtual void UpdateTask(HumanAI brain, int index) {brain.TaskComplete(index);}
    
}