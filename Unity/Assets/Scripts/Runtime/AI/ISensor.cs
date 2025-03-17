using UnityEngine;

public class ISensor : MonoBehaviour
{
    [SerializeField]
    float reactionTime = 0.2f;

    float reactionTimeLeft = 0f;
    void React()
    {

    }

    void Sense()
    {
        reactionTimeLeft = reactionTime;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (reactionTimeLeft > 0)
        {
            reactionTimeLeft -= Time.deltaTime;
            if (reactionTimeLeft <= 0) {
                React();
            }
        }
    }
}
