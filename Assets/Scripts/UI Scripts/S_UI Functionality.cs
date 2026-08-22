using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
using Unity.VisualScripting;
using TMPro;

public class S_UIFunctionality : MonoBehaviour
{

    //Canvas variables to enable and disable
    ///Character selection screen
    public GameObject characterSelectionC;
    public GameObject kartSelectionC;
    public GameObject loadSelectionC;

    //Main menu
    public GameObject mainMenuC;
    public GameObject optionsMenuC;

    //Main game 
    public GameObject winScreenC;
    public GameObject loseScreenC;
    public GameObject deathScreenC;
    public GameObject pauseMenuC;

    //List of resolutions 
    Resolution[] resolutions = new Resolution[] { };


    [Header("Settings menu")]
    public Slider volumeSlider;
    public AudioMixer audioMixer;
    public TMP_Dropdown resolutionDropdown;



    private void Awake()
    {

        Time.timeScale = 1.0f;
        //  had to remove as crossSave value hasnt been defined/set yet
        //volumeSlider.value = S_CrossSave.volumeValue;
        
        //set resolution dropdown value to be the index of save data resolution in the list

        //resolutionDropdown.value = resolutions.indexOf


    }



    //Back to main menu 
    public void BackToMainMenu()
    {
        SceneManager.LoadSceneAsync(0);
    }

    //Loads option menu
    public void LoadOptions()
    {
        mainMenuC.SetActive(false);
        optionsMenuC.SetActive(true);
    }

    //Settings Options 
    //Set volume of master
    public void SetVolume(float volume)
    {
        audioMixer.SetFloat("volume", volume);
    }

    //Set quality level
    public void SetQuality(int qualityIndex)
    {
        //QualitySettings.SetQualityLevel(qualityIndex);
    }

    //Toggle fullscreen
    public void SetFullscreen (bool isFullscreen)
    {
        Screen.fullScreen = isFullscreen;
    }

    //Sets players resolution
    public void SetResolution(int resolutionIndex)
    {
        Resolution resolution = resolutions[resolutionIndex];
        Screen.SetResolution(resolution.width, resolution.height, Screen.fullScreen);
    }

    //Setting resolution
    void Start()
    {
        resolutions = Screen.resolutions;

        resolutionDropdown.ClearOptions();

        List<string> options = new List<string>();

        int currentResolutionIndex = 0;
        for (int i = 0 ; i < resolutions.Length ; i++)
        {
            string option = resolutions[i].width + " x " + resolutions[i].height;
            options.Add(option);

            if (resolutions[i].width == Screen.currentResolution.width && resolutions[i].height == Screen.currentResolution.height)
            {
                currentResolutionIndex = i;
            }
        }

        resolutionDropdown.AddOptions(options);
        resolutionDropdown.value = currentResolutionIndex;
        resolutionDropdown.RefreshShownValue();
    }

    //From options to menu
    public void BackToMainMenuFromOptions()
    {
        mainMenuC.SetActive(true);
        optionsMenuC.SetActive(false);
    }

    //loads the art showcase scene
    public void PlayArtShowcase()
    {
		SceneManager.LoadSceneAsync(SceneManager.sceneCountInBuildSettings - 1);
    }

    //loads character creation menu 
    public void PlayCharacterCreation()
    {
        SceneManager.LoadSceneAsync(1);
    }

    //To kart selection 
    public void ToKartSelection()
    {
        characterSelectionC.SetActive(false);
        kartSelectionC.SetActive(true);
        loadSelectionC.SetActive(false);
    }

    //To character selection
    public void ToCharacterSelection()
    {
        characterSelectionC.SetActive(true);
        kartSelectionC.SetActive(false);
        loadSelectionC.SetActive(false);
    }

    //To loadout selection 
    public void ToLoadoutSelection()
    {
        characterSelectionC.SetActive(false);
        kartSelectionC.SetActive(false);
        loadSelectionC.SetActive(true);
    }

    //Choose character 1 
    public void ChooseCharacter1()
    {
        //Save player choice
        S_CrossSave.characternum = 1;
    }

    //Choose character 2 
    public void ChooseCharacter2()
    {
        //Save player choice
        S_CrossSave.characternum = 2;
    }

    //Choose slot 1 
    public void ChooseSlot1()
    {
        //Save player choice 
        S_CrossSave.loadoutnumslot1 = 1;
    }

    //Choose slot 2 
    public void ChooseSlot2()
    {
        //Save player choice 
        S_CrossSave.loadoutnumslot2 = 1;
    }

    //Play game 
    public void PlayGame()
    {
        //Loads main scene
        SceneManager.LoadSceneAsync(2);
    }

    //Exits the game
    public void ExitGame()
    {
        Application.Quit();
    }
}
