using UnityEngine;

[CreateAssetMenu]
public class TimeElapsedDecision : AIDecision
{
    [SerializeField]
    public float waitTime = 5.0f;

    private float startTime = -1;

    public override void InitDecision(HumanAI brain)
    {
        startTime = -1;
    }

    override public bool MakeDecision(HumanAI brain) 
    {
        if (startTime < 0)
        {
            startTime = Time.time;
        }
        return startTime + waitTime < Time.time;
    }

    public override void FinishDecision(HumanAI brain)
    {
        startTime = -1;
    }
}