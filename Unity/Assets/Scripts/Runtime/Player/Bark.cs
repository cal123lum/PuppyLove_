using UnityEngine;
using UnityEngine.InputSystem;

public class Bark : MonoBehaviour
{
    public AIZone barkZone;

    private Animator anim;

    public void OnBark(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed) return;
        Debug.Log(gameObject.name + "barked");
        barkZone.ActivateZone();
        anim.SetTrigger("barkTrigger");
    }

    void Start()
    {
        anim = GetComponent<Animator>();
    }
}
