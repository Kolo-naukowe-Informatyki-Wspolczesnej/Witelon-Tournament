using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class MainMenuController : MonoBehaviour
{

    [Serializable]
    public class HelpVideoSlot
    {
        public VideoPlayer videoPlayer;
        public VideoClip clip;
        public bool playOnOpen = true;
        public bool loop = true;
    }

    [Header("Main menu panel")]
    public GameObject menuPanel;

    [Header("Player name panel")]
    public GameObject namePanel;
    public TMP_InputField nameInput;
    public TMP_Text error;

    [Header("Help panel")]
    public GameObject helpPanel;
    public HelpVideoSlot[] helpPageVideos;

    private int pendingLevel = -1;

    public void Level1() => OpenNamePanel(1);
    
    public void Level2() => OpenNamePanel(2);

    public void Level3() => OpenNamePanel(3);

    public void Level4() => OpenNamePanel(4);

    public void Help() => OpenHelpPanel();

    public void Quit() => Application.Quit();

    void Start()
    {
        if (namePanel != null) namePanel.SetActive(false);
        if (error != null) error.text = "";
        StopHelpPageVideos();
    }

    private void OpenNamePanel(int sceneIndex)
    {
        pendingLevel = sceneIndex;
        menuPanel.SetActive(false);
        namePanel.SetActive(true);

        if (error != null) error.text = "";

        nameInput.text = PlayerSession.HasName ? PlayerSession.PlayerName : "";
        nameInput.ActivateInputField();
    }

    public void ConfirmName()
    {
        string name = nameInput.text.Trim();
        
        if (string.IsNullOrEmpty(name))
        {
            if (error != null) error.text = "Nazwa nie mo¿e byæ pusta!";
            return;
        }

        PlayerSession.SetName(name);
        SceneManager.LoadScene(pendingLevel);
    }

    public void CancelName()
    {
        namePanel.SetActive(false);
        menuPanel.SetActive(true);
        pendingLevel = -1;
    }

    private void OpenHelpPanel()
    {
        menuPanel.SetActive(false);
        helpPanel.SetActive(true);
        PlayHelpPageVideos();
    }

    public void CloseHelpPanel()
    {
        StopHelpPageVideos();
        helpPanel.SetActive(false);
        menuPanel.SetActive(true);
    }

    public void PlayHelpPageVideos()
    {
        if (helpPageVideos == null) return;

        foreach (var slot in helpPageVideos)
        {
            if (slot == null || slot.videoPlayer == null) continue;

            if (slot.clip != null)
            {
                slot.videoPlayer.clip = slot.clip;
            }

            slot.videoPlayer.isLooping = slot.loop;

            if (slot.playOnOpen)
            {
                slot.videoPlayer.Play();
            }
        }
    }

    public void StopHelpPageVideos()
    {
        if (helpPageVideos == null) return;

        foreach (var slot in helpPageVideos)
        {
            if (slot != null && slot.videoPlayer != null)
            {
                slot.videoPlayer.Stop();
            }
        }
    }
}
