using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelSelectManager : MonoBehaviour
{
    public void SelectLevel(string levelSceneName)
    {
        //save the selected level name so it can be used later.
        PlayerPrefs.SetString("SelectedLevel", levelSceneName);
        
        //load the Character Selection scene.
        SceneManager.LoadScene("Character_Select");
    }
}
