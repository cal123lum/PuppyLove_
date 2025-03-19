using System;
using Unity.Behavior;
using UnityEngine;
using Unity.Properties;

#if UNITY_EDITOR
[CreateAssetMenu(menuName = "Behavior/Event Channels/OnSeeDog")]
#endif
[Serializable, GeneratePropertyBag]
[EventChannelDescription(name: "OnSeeDog", message: "Agent spotted [dog]", category: "Events", id: "7f49217636f696c40ef1db62b1d66d0f")]
public partial class OnSeeDog : EventChannelBase
{
    public delegate void OnSeeDogEventHandler(GameObject dog);
    public event OnSeeDogEventHandler Event; 

    public void SendEventMessage(GameObject dog)
    {
        Event?.Invoke(dog);
    }

    public override void SendEventMessage(BlackboardVariable[] messageData)
    {
        BlackboardVariable<GameObject> dogBlackboardVariable = messageData[0] as BlackboardVariable<GameObject>;
        var dog = dogBlackboardVariable != null ? dogBlackboardVariable.Value : default(GameObject);

        Event?.Invoke(dog);
    }

    public override Delegate CreateEventHandler(BlackboardVariable[] vars, System.Action callback)
    {
        OnSeeDogEventHandler del = (dog) =>
        {
            BlackboardVariable<GameObject> var0 = vars[0] as BlackboardVariable<GameObject>;
            if(var0 != null)
                var0.Value = dog;

            callback();
        };
        return del;
    }

    public override void RegisterListener(Delegate del)
    {
        Event += del as OnSeeDogEventHandler;
    }

    public override void UnregisterListener(Delegate del)
    {
        Event -= del as OnSeeDogEventHandler;
    }
}

