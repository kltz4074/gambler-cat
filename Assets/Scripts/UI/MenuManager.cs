using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    public LoadingScreen loadingScreen;
    private bool gameStarted;

    public TMP_Text[] menuTexts;
    public GameObject settingsPanel;

    public int nrOptions;
    private int selectedPanel;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameStarted = false;
        selectedPanel = 0;

        loadingScreen.FadeOut();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.W))
        {
            OnPressW();
        }

        if (Input.GetKeyDown(KeyCode.S))
        {
            OnPressS();
        }

        if (Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            OnPressEnter();
        }
    }

    public void StartGame()
    {
        if (!gameStarted)
        {
            gameStarted = true;
            loadingScreen.FadeIn();
        }
    }

    void OnPressEnter()
    {
        if(selectedPanel == 0)
        {
            StartGame();
        }
    }

    void OnPressW()
    {
        if(selectedPanel > 0)
        {
            selectedPanel--;
            OnClickButton(selectedPanel);
        }
    }

    void OnPressS()
    {
        if (selectedPanel < nrOptions - 1)
        {
            selectedPanel++;
            OnClickButton(selectedPanel);
        }
    }

    public void OnClickButton(int index)
    {
        selectedPanel = index;

        if (index == 1)
        {
            settingsPanel.SetActive(true);
        }
        else
        {
            settingsPanel.SetActive(false);
        }


        //For each text in the main menu
        for(int i = 0; i < menuTexts.Length; i++)
        {
            //Get the text
            TMP_Text theText = menuTexts[i];

            //Get the string
            string theString = theText.text;

            //If the string has the > as first char
            if (theString[0] == '>')
            {
                //Remove < and the space
                theString = theString.Substring(2);
            }

            //Update text
            theText.text = theString;
        }

        menuTexts[index].text = "> " + menuTexts[index].text;
    }

    
}
