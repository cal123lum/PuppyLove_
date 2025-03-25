using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelSelectManager : MonoBehaviour
{
    
    public void SelectLevel(string levelSceneName)
    {
        //save the selected level name 
        PlayerPrefs.SetString("SelectedLevel", levelSceneName);
        Debug.Log("Selected level: " + levelSceneName);
        
        SceneManager.LoadScene("Character_Select");
    }
}

