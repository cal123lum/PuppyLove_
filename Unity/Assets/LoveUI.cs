using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoveUI : MonoBehaviour
{
    private Image image;

    public float heartFillSpeed = 50;
    public bool leftshouldFill = true;
    public bool rightshouldFill = true;

    public Transform player1;
    public Transform player2;

    private float _progress_left = 0;
    private float _progress_right = 0;

    private float alpha = 0;

    private List<String> levelSet;
    private static int currentLevel_idx = 0;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        levelSet = new List<String>();
        levelSet.Add("Scene1_Hose");
        levelSet.Add("Scene2_Backyard");
        levelSet.Add("Scene3_VetRedo");
        
        currentLevel_idx = levelSet.IndexOf(SceneManager.GetActiveScene().name);
        
        image = GetComponent<Image>();
        if (player1 == null || player2 == null)
        {
            Debug.LogWarning("heart needs players to function");
            gameObject.SetActive(false);
        }

    }

    public void Sniff(GameObject who, bool value)
    {

        if (who.transform == player1.transform)
        {
            leftshouldFill = value;
        }
        else
        {
            rightshouldFill = value;
        }
    }
    
    // Update is called once per frame
    void Update()
    {
        float targetopacity = leftshouldFill || rightshouldFill ? 1 : 0;
        image.GetComponent<CanvasRenderer>().SetAlpha(targetopacity);
        // image.material.DOFade(targetopacity, 1);

        // image.DOFade(targetopacity, 1);
        float leftmodifier = leftshouldFill ? 1 : -1;
        float rightmodifier = rightshouldFill ? 1 : -1;
        _progress_left += leftmodifier * heartFillSpeed * Time.deltaTime;
        _progress_right += rightmodifier * heartFillSpeed * Time.deltaTime;
        _progress_left = Mathf.Clamp(_progress_left, 0, 100);
        _progress_right = Mathf.Clamp(_progress_right, 0, 100);
        image.material.SetFloat("_progress_left", _progress_left);
        image.material.SetFloat("_progress_right", _progress_right);
        
        if (_progress_left >= 100 && _progress_right >= 100) {
            // win condition 
            if (currentLevel_idx < 3)
            {
                // ensure bounds of level set
                currentLevel_idx++;
            }
            
            string nextSceneName = levelSet[currentLevel_idx];

            Debug.Log("Loading next level" + nextSceneName);
            
            SceneManager.LoadScene(nextSceneName);
            
        }

        Vector3 worldPos = player1.position + player2.position /2;
        transform.position = Camera.main.WorldToScreenPoint(worldPos);
        // transform.rotation = Quaternion.LookRotation(Camera.main.transform.position - transform.position);
    }
}
