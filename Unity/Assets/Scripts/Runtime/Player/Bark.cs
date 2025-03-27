using UnityEngine;
using UnityEngine.InputSystem;

public class Bark : MonoBehaviour
{
    public AIZone barkZone;

    private Animator anim;
    private AudioSource barkSound;
    
    public void OnBark(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed) return;
        Debug.Log(gameObject.name + "barked");
        barkSound.Play();
        barkZone.ActivateZone();
        anim.SetTrigger("barkTrigger");
    }

    void Start()
    {
        // barkSound = GetComponent<AudioSource>();
        barkSound = GetComponentInChildren<AudioSource>();
        anim = GetComponent<Animator>();
    }
}
