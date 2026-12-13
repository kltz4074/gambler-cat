using NUnit.Framework;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Settings : MonoBehaviour
{
    public const string GlobalVolumeKey = "Global Volume";
    public const float DefaultGlobalVolume = 1.0f;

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
        globalVolume = PlayerPrefs.GetFloat(GlobalVolumeKey, DefaultGlobalVolume);
        globalVolumeSlider.SetValueWithoutNotify(globalVolume);
        globalVolumeText.text = globalVolume.ToString("F2");
        AudioListener.volume = globalVolume;

        if (resolutionsDropdown == null)
            return;

        isFullscreen = Screen.fullScreen;

        //Create resolutions array
        resolutions = new List<Resolution>();

        int nativeWidth = Display.main.systemWidth;
        int nativeHeight = Display.main.systemHeight;

        Resolution newResolution = new Resolution();
        newResolution.width = nativeWidth;
        newResolution.height = nativeHeight;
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

        PlayerPrefs.SetFloat(GlobalVolumeKey, globalVolume);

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
