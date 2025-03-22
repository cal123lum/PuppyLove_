using System;
using UnityEngine;

public class Hose : MonoBehaviour
{
    bool unplugged = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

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
