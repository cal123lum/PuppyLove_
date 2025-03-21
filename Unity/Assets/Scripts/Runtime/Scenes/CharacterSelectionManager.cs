using UnityEngine;
using UnityEngine.SceneManagement;

public class CharacterSelectionManager : MonoBehaviour
{
    public GameObject[] characterOptions;
    private int currentIndex = 0;
    
    void Start()
    {
        UpdateCharacterDisplay();
    }
    
    public void NextCharacter()
    {
        currentIndex = (currentIndex + 1) % characterOptions.Length;
        UpdateCharacterDisplay();
    }
    
    public void PreviousCharacter()
    {
        currentIndex = (currentIndex - 1 + characterOptions.Length) % characterOptions.Length;
        UpdateCharacterDisplay();
    }
    
    //display only the currently selected character
    private void UpdateCharacterDisplay()
    {
        for (int i = 0; i < characterOptions.Length; i++)
        {
            characterOptions[i].SetActive(i == currentIndex);
        }
    }
    
    public void ConfirmSelection()
    {
        //save the selected character index for later use
        PlayerPrefs.SetInt("SelectedCharacter", currentIndex);
        
        //retrieve the previously selected level scene name from the Level Select screen.
        string levelToLoad = PlayerPrefs.GetString("SelectedLevel", "DefaultLevel");
        
        SceneManager.LoadScene(levelToLoad);
    }
}
