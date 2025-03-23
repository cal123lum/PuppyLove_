using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuNavigation : MonoBehaviour
{
    public void LoadLevelSelect()
    {
        SceneManager.LoadScene("Level_Select");
    }

    public void LoadNewGame()
    {
        SceneManager.LoadScene("Scene01_Intro");
    }

    public void Exit()
    {
        Application.Quit();

        //for stopping play mode in Editor:
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
