using FMOD.Studio;
using FMODUnity;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SettingsMenu : MonoBehaviour
{
    [Header("UI Panels")]
    [SerializeField] private GameObject overlay;
    [SerializeField] private GameObject settingPanel;

    [Header("Buttons")]
    [SerializeField] private Button continueButton;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private Button openSettingsButton;

    [Header("Audio Sliders")]
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    private VCA musicVCA;
    private VCA sfxVCA;
    private bool isPaused = false;

    private const string MUSIC_PREF = "MusicVolume";
    private const string SFX_PREF = "SFXVolume";

    private void Start()
    {
        // Kết nối VCA của FMOD
        musicVCA = RuntimeManager.GetVCA("vca:/MusicVCA");
        sfxVCA = RuntimeManager.GetVCA("vca:/SFXVCA");

        // Nạp và áp dụng âm lượng đã lưu
        float savedMusic = PlayerPrefs.GetFloat(MUSIC_PREF, 0.8f);
        float savedSFX = PlayerPrefs.GetFloat(SFX_PREF, 0.8f);

        if (musicSlider != null)
        {
            musicSlider.value = savedMusic;
            musicSlider.onValueChanged.AddListener(SetMusicVolume);
        }

        if (sfxSlider != null)
        {
            sfxSlider.value = savedSFX;
            sfxSlider.onValueChanged.AddListener(SetSFXVolume);
        }

        SetMusicVolume(savedMusic);
        SetSFXVolume(savedSFX);

        if (continueButton != null)
            continueButton.onClick.AddListener(CloseSettings);

        if (restartButton != null)
            restartButton.onClick.AddListener(RestartGame);

        if (quitButton != null)
            quitButton.onClick.AddListener(QuitGame);

        if (openSettingsButton != null)
            openSettingsButton.onClick.AddListener(OpenSettings);

        isPaused = false;
        if (overlay != null) overlay.SetActive(false);
        if (settingPanel != null) settingPanel.SetActive(false);
        Time.timeScale = 1f;
        RuntimeManager.StudioSystem.setParameterByName("IsPaused", 0f);
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (isPaused)
                CloseSettings();
            else
                OpenSettings();
        }
    }

    public void OpenSettings()
    {
        isPaused = true;
        if (overlay != null) overlay.SetActive(true);
        if (settingPanel != null) settingPanel.SetActive(true);
        Time.timeScale = 0f;

        if (SFXManager.Instance != null)
        {
            SFXManager.Instance.UpdateFootsteps(false, 0f);
            SFXManager.Instance.PlayUIClick();
        }

        RuntimeManager.StudioSystem.setParameterByName("IsPaused", 1f);
    }

    public void CloseSettings()
    {
        isPaused = false;
        if (overlay != null) overlay.SetActive(false);
        if (settingPanel != null) settingPanel.SetActive(false);
        Time.timeScale = 1f;

        if (SFXManager.Instance != null)
        {
            SFXManager.Instance.PlayUIClose();
        }

        RuntimeManager.StudioSystem.setParameterByName("IsPaused", 0f);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        RuntimeManager.StudioSystem.setParameterByName("IsPaused", 0f);
        if (SFXManager.Instance != null)
        {
            SFXManager.Instance.PlayUIClick();
        }

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitGame()
    {
        Time.timeScale = 1f;
        if (SFXManager.Instance != null)
        {
            SFXManager.Instance.PlayUIClick();
        }

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
    public void SetMusicVolume(float value)
    {
        musicVCA.setVolume(value);
        PlayerPrefs.SetFloat(MUSIC_PREF, value);
    }

    public void SetSFXVolume(float value)
    {
        sfxVCA.setVolume(value);
        PlayerPrefs.SetFloat(SFX_PREF, value);
    }
}