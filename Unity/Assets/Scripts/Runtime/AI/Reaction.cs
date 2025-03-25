using System;
using UnityEngine;

[Serializable]
public abstract class Reaction
{
    public abstract Type ReactionType {get;}

    public void React(GameObject gameObject) => TryReact(gameObject.transform);

    public bool TryReact(Component component)
    {
        if (component != null)
        {
            return _TryReact(component);
        }
        return false;
    }

    public abstract bool _TryReact(Component reactor);
}