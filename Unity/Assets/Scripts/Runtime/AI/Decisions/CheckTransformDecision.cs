
using Codice.CM.Common;
using UnityEngine;

[CreateAssetMenu]
public class CheckTransformDecision : AIDecision
{
    public TransformDetail transformDetail;
    public ComparisonType comparisonType;

    public string tag;
    override public bool MakeDecision(HumanAI brain) 
    {
        if (brain.target == null) return false;
        switch (transformDetail) {
            case TransformDetail.Parent:
                return checkParent(brain, brain.target.transform);
        }
        return false;
    }

    private bool checkParent(HumanAI brain, Transform target)
    {
        switch (comparisonType) {
            case ComparisonType.NotNull:
                return target.parent != null;
            case ComparisonType.HasTag:
                if (target.parent == null) return false;
                //Debug.Log("checking " + target.name);
                return target.parent.CompareTag(tag);
        }
        return false;
    }
}

public enum ComparisonType {
    NotNull,
    HasTag,
    
}

public enum TransformDetail {
    Parent,
}