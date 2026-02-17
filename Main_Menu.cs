// reference: https://medium.com/@Brian_David/scene-loading-in-unity-a-comprehensive-guide-for-creating-main-menus-ui-elements-842d8ed3d364

using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

/* This script is used to handle the main menu */
public class Main_Menu : MonoBehaviour
{

    public void goToMainMenu()
    {
        // load main menu scene
        SceneManager.LoadScene(0);
    }

    public void goToTutorial()
    {
        // load tutorial scene
        SceneManager.LoadScene(1);
    }

    public void setDifficulty()
    {
        // load difficulty selection scene
        SceneManager.LoadScene(4);
    }

    public void LoadEasy()
    {
        // load easy game scene
        SceneManager.LoadScene(5);
    }

    public void LoadMedium()
    {
        // load medium game scene
        SceneManager.LoadScene(6);
    }

    public void LoadHard()
    {
        // load hard game scene
        SceneManager.LoadScene(7);
    }

    public void CloseTutorialMenu()
    {
        // checks if the tutorial menu is active
        if (GameObject.Find("TutorialMenu") != null && GameObject.Find("TutorialMenu").activeSelf == true)
        {
            // sets the tutorial menu to inactive
            GameObject.Find("TutorialMenu").SetActive(false);
            // sets the close menu to inactive
            GameObject.Find("CloseMenu").SetActive(false);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
