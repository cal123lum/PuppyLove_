using System;
using UnityEngine;

public class Hose : MonoBehaviour
{
    bool unplugged = true;

    public bool isPluggedIn()
    {
        return transform.parent != null;
    }

    public void OnUnPlug(GameObject who, Pickupable what)
    {
        if (what.gameObject != gameObject) return;

        unplugged = true;
    }
}
