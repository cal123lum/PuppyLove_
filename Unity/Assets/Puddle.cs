using DG.Tweening;
using UnityEngine;

public class Puddle : MonoBehaviour
{
    Vector3 finalScale;

    public float spreadTime = 5;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        finalScale = transform.localScale;
        transform.localScale = Vector3.zero;
        transform.DOScale(finalScale, spreadTime);
    }

    // Update is called once per frame
    void Update()
    {
    }
}
