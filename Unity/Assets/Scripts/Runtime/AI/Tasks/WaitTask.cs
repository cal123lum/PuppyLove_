using UnityEngine;
using System.Collections.Generic;
using UnityEngine.AI;

[CreateAssetMenu]
public class WaitTask : AITask
{
    public float waitTime = 5.0f;

    private float startTime = -1;

    public override void StartTask(HumanAI brain)
    {
        startTime = Time.time;
        // Debug.Log(this.name + " started waiting at " + startTime);
    }

    override public void UpdateTask(HumanAI brain, int index) 
    {
        
        bool isFinished = startTime + waitTime < Time.time;
        // Debug.Log(this.name + " finished = " + isFinished);
        // Debug.Log("current time = " + Time.time);
        if (isFinished)
        {
            brain.MarkTaskAsDone(index);
            startTime = -1;
        }
    }
}