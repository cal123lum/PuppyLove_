using UnityEngine;
using System.Collections.Generic;
public class AITask : ScriptableObject
{
    public bool waitForPreviousTask = false;

    public virtual void StartTask(HumanAI brain)
    {

    }

    public virtual void UpdateTask(HumanAI brain, int index) {brain.MarkTaskAsDone(index);}
    
}