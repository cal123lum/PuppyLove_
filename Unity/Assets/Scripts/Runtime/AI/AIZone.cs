
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[AddComponentMenu("AI/Zone")]
public class AIZone : MonoBehaviour
{
    public string zoneLayer;

    public HashSet<HumanAI> humansInZone = new();
    List<Collider> collidersEntering = new();
    // public UnityEvent<HumanAI> OnEnter = new();
    // public UnityEvent<HumanAI> OnExit = new();


    public Collider zoneCollider;


    public void ActivateZone()
    {
        foreach (HumanAI human in humansInZone)
        {
            Debug.Log(gameObject.name + " barked at " + human.name);
            human.OnZoneActivate.Invoke(human, this);
        }
    }
    void OnEnable()
    {
        humansInZone = new();
    }

    void OnTriggerEnter(Collider other)
    {
        HumanAI human = other.GetComponent<HumanAI>();
        if (!human) return;

        humansInZone.Add(human);
    }

    void OnTriggerExit(Collider other)
    {
        HumanAI human = other.GetComponent<HumanAI>();

        if (!human) return;

        humansInZone.Remove(human);
    }
}