using UnityEngine;

[CreateAssetMenu]
public class CheckPlayerDecision : AIDecision
{
    public PlayerIndex playerIndex;

    override public bool MakeDecision(HumanAI brain) 
    {
        bool result = false;
        if (brain.target == null) return false;
        if (brain.target.TryGetComponent<PlayerMover>(out PlayerMover player)) result = player.player == playerIndex;
        // if (result)
        // {
        //     Debug.Log("could find player " + playerIndex);
        // }
        // else
        // {
        //     Debug.Log("could not find player " + playerIndex);
        // }
        return result;
    }
}