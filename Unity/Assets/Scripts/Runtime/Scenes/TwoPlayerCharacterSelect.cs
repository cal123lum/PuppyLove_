using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class TwoPlayerCharacterSelect : MonoBehaviour
{
    [Header("UI Slots for Icon Placement")]
    public RectTransform leftSlot;          //position for the left dog
    public RectTransform centerSlot_WASD;     //center slot for WASD icon (lower center)
    public RectTransform centerSlot_Arrow;    //center slot for Arrow icon (upper center)
    public RectTransform rightSlot;         //position for the right dog

    [Header("Controller Icons")]
    public Image wasdIcon;      
    public Image arrowIcon;     

    [Header("Confirm Buttons")]
    public GameObject leftConfirmButton;    
    public Text leftConfirmText;            
    public GameObject rightConfirmButton;   
    public Text rightConfirmText;           

    //state definitions: 0 = center (unassigned), 1 = left, 2 = right.
    private int wasdPosition = 0;
    private int arrowPosition = 0;

    
    private bool wasdConfirmed = false;
    private bool arrowConfirmed = false;

    void Start()
    {
        //start with both icons in their individual center slots
        wasdPosition = 0;
        arrowPosition = 0;
        wasdConfirmed = false;
        arrowConfirmed = false;
        UpdateAllUI();
    }

    void Update()
    {
        HandleWASDInput();
        HandleArrowInput();

        //proceed only if both players are assigned to different sides and have confirmed
        if (wasdPosition != 0 && arrowPosition != 0 &&
            wasdPosition != arrowPosition &&
            wasdConfirmed && arrowConfirmed)
        {
            LoadSelectedLevel();
        }
    }

    private void HandleWASDInput()
    {
        //if unassigned pressing A assigns left if available.
        if (Input.GetKeyDown(KeyCode.A))
        {
            //only allow assignment to left if arrow isn't already on left
            if (wasdPosition == 0)
            {
                if (arrowPosition != 1)
                    wasdPosition = 1;
            }
            //if already on right pressing A brings you back to center
            else if (wasdPosition == 2)
            {
                wasdPosition = 0;
            }
            //if already on left pressing A also unassigns
            else if (wasdPosition == 1)
            {
                wasdPosition = 0;
            }
            wasdConfirmed = false;
            UpdateAllUI();
        }
        //if unassigned pressing D assigns right if available.
        if (Input.GetKeyDown(KeyCode.D))
        {
            if (wasdPosition == 0)
            {
                if (arrowPosition != 2)
                    wasdPosition = 2;
            }
            else if (wasdPosition == 1)
            {
                wasdPosition = 0;
            }
            else if (wasdPosition == 2)
            {
                wasdPosition = 0;
            }
            wasdConfirmed = false;
            UpdateAllUI();
        }
        //confirm with E if WASD player is assigned and not yet confirmed
        if (!wasdConfirmed && wasdPosition != 0 && Input.GetKeyDown(KeyCode.E))
        {
            wasdConfirmed = true;
            UpdateAllUI();
        }
    }

    private void HandleArrowInput()
    {
        //arrow player: if unassigned LeftArrow assigns left if available
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            if (arrowPosition == 0)
            {
                if (wasdPosition != 1)
                    arrowPosition = 1;
            }
            else if (arrowPosition == 2)
            {
                arrowPosition = 0;
            }
            else if (arrowPosition == 1)
            {
                arrowPosition = 0;
            }
            arrowConfirmed = false;
            UpdateAllUI();
        }
        //if unassigned RightArrow assigns right if available
        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            if (arrowPosition == 0)
            {
                if (wasdPosition != 2)
                    arrowPosition = 2;
            }
            else if (arrowPosition == 1)
            {
                arrowPosition = 0;
            }
            else if (arrowPosition == 2)
            {
                arrowPosition = 0;
            }
            arrowConfirmed = false;
            UpdateAllUI();
        }
        //confirm with Enter if Arrow player is assigned and not yet confirmed
        if (!arrowConfirmed && arrowPosition != 0 && Input.GetKeyDown(KeyCode.Return))
        {
            arrowConfirmed = true;
            UpdateAllUI();
        }
    }

    //update icon positions and confirm button visibility/text
    private void UpdateAllUI()
    {
        //WASD icon position
        if (wasdPosition == 1)
            wasdIcon.rectTransform.position = leftSlot.position;
        else if (wasdPosition == 2)
            wasdIcon.rectTransform.position = rightSlot.position;
        else // center
            wasdIcon.rectTransform.position = centerSlot_WASD.position;
        wasdIcon.gameObject.SetActive(true);

        //arrow icon position
        if (arrowPosition == 1)
            arrowIcon.rectTransform.position = leftSlot.position;
        else if (arrowPosition == 2)
            arrowIcon.rectTransform.position = rightSlot.position;
        else // center
            arrowIcon.rectTransform.position = centerSlot_Arrow.position;
        arrowIcon.gameObject.SetActive(true);

        //Left Confirm Button
        //show left confirm if either player is assigned to left
        if (wasdPosition == 1 || arrowPosition == 1)
        {
            leftConfirmButton.SetActive(true);
            //determine which player's assignment is on the left
            if (wasdPosition == 1)
            {
                leftConfirmText.text = wasdConfirmed ? "confirmed" : "Confirm (E)";
                leftConfirmText.color = wasdConfirmed ? Color.green : Color.white;
            }
            else if (arrowPosition == 1)
            {
                leftConfirmText.text = arrowConfirmed ? "confirmed" : "Confirm (Enter)";
                leftConfirmText.color = arrowConfirmed ? Color.green : Color.white;
            }
        }
        else
        {
            leftConfirmButton.SetActive(false);
        }

        //Right Confirm Button
        if (wasdPosition == 2 || arrowPosition == 2)
        {
            rightConfirmButton.SetActive(true);
            if (wasdPosition == 2)
            {
                rightConfirmText.text = wasdConfirmed ? "confirmed" : "Confirm (E)";
                rightConfirmText.color = wasdConfirmed ? Color.green : Color.white;
            }
            else if (arrowPosition == 2)
            {
                rightConfirmText.text = arrowConfirmed ? "confirmed" : "Confirm (Enter)";
                rightConfirmText.color = arrowConfirmed ? Color.green : Color.white;
            }
        }
        else
        {
            rightConfirmButton.SetActive(false);
        }
    }

    private void LoadSelectedLevel()
    {
        PlayerPrefs.SetInt("WASD_Position", wasdPosition);
        PlayerPrefs.SetInt("Arrow_Position", arrowPosition);
        string levelToLoad = PlayerPrefs.GetString("SelectedLevel", "DefaultLevel");
        SceneManager.LoadScene(levelToLoad);
    }
}
