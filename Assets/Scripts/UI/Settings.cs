using NUnit.Framework;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Settings : MonoBehaviour
{

    public bool isFullscreen;
    public List<Resolution> resolutions;

    public float globalVolume;

    //UI Elements
    public Slider globalVolumeSlider;
    public TMP_Text globalVolumeText;

    public TMP_Dropdown resolutionsDropdown;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Full screen by default
        isFullscreen = true;
        Screen.fullScreenMode = FullScreenMode.FullScreenWindow;

        //Load global volume from player prefs
        globalVolume = PlayerPrefs.GetFloat("Global Volume", 1.0f);
        globalVolumeSlider.value = globalVolume;
        globalVolumeText.text = globalVolume.ToString("F2");

        //Create resolutions array
        resolutions = new List<Resolution>();

        int nativeWidth = Display.main.systemWidth;
        int nativeHeight = Display.main.systemHeight;

        Resolution newResolution = new Resolution();
        newResolution.width = nativeWidth;
        newResolution.height = nativeWidth;
        resolutions.Add(newResolution);

        newResolution.width = 1920;
        newResolution.height = 1080;
        resolutions.Add(newResolution);

        newResolution.width = 2560;
        newResolution.height = 1440;
        resolutions.Add(newResolution);

        newResolution.width = 3840;
        newResolution.height = 2160;
        resolutions.Add(newResolution);

        newResolution.width = 1366;
        newResolution.height = 768;
        resolutions.Add(newResolution);

    }


    public void OnChangeGlobalVolume()
    {
        globalVolume = globalVolumeSlider.value;
        globalVolumeText.text = globalVolume.ToString("F2");

        PlayerPrefs.SetFloat("Global Volume", globalVolume);

        AudioListener.volume = globalVolume;
    }

    public void OnChangeResolution()
    {
        Resolution resolution = resolutions[resolutionsDropdown.value];
        Screen.SetResolution(resolution.width, resolution.height, false);

        PlayerPrefs.SetInt("Resolution", resolutionsDropdown.value);
    }

    public void OnChangeFullscreen()
    {
        if (isFullscreen)
        {
            isFullscreen = false;
            Screen.fullScreenMode = FullScreenMode.Windowed;
        }
        else
        {
            isFullscreen = true;
            Screen.fullScreenMode = FullScreenMode.FullScreenWindow;
        }
    }

}
