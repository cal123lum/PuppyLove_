using UnityEngine;
using System.Collections.Generic;
using UnityEngine.AI;

[CreateAssetMenu]
public class DisableWaterTask : AITask
{
    public bool value = false;

    public override void StartTask(HumanAI brain)
    {
        brain.water.SetActive(value);
    }

}