using UnityEngine;

public class ToiletBowl : MonoBehaviour
{
    public void OnInteract(GameObject who)
    {
        if (who.TryGetComponent<Piss>(out Piss pisser))
        {
            pisser.QueuePiss();
        }
    }
}
