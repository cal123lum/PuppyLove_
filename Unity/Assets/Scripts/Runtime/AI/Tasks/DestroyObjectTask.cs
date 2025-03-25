using UnityEngine;
using System.Collections.Generic;
using UnityEngine.AI;
using Codice.CM.Common;

[CreateAssetMenu]
public class DestroyObjectTask : AITask
{
    public string doubleCheckTag;
    override public void StartTask(HumanAI brain)
    {
        if (brain.target == null) return;
        if (doubleCheckTag == "")
            GameObject.Destroy(brain.target);
        if (brain.target.CompareTag(doubleCheckTag))
            GameObject.Destroy(brain.target);
    }
}