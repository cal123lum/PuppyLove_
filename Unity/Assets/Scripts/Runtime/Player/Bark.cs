using UnityEngine;
using UnityEngine.InputSystem;

public class Bark : MonoBehaviour
{
    public AIZone barkZone;

    public void OnBark(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed) return;
        Debug.Log(gameObject.name + "barked");
        barkZone.ActivateZone();
    }
}
