using System.Collections;
using System.Collections.Generic;
using System.Threading;
using DG.Tweening;
using Mono.Cecil;
using UnityEngine;
using UnityEngine.Rendering;

public class Emote : MonoBehaviour
{
    
    private SpriteRenderer _emoteSprite;
    
    // public float emoteDuration = 100f;
    public float emoteFadeDuration = 1f;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _emoteSprite = GetComponent<SpriteRenderer>();
        
        if (_emoteSprite==null)
        {
            Debug.LogError("EmoteSprite is null");
            return;
        }

        _emoteSprite.material.DOFade(0, 0);

        // _emoteSprite.material.SetColor(setOpacity(_emoteSprite.material.color, 0));
    }
    
    public void playEmote()
    {

        // Can't seem to pause execution to fade out. IDK
        
        _emoteSprite.material.DOFade(1, 0);
        
        _emoteSprite.material.DOFade(0, emoteFadeDuration);
        

    }

}