
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SettingsManager : MonoBehaviour
{
    [Header("Mouse Sensitivity")]
    [SerializeField] private Slider sensitivitySlider;
    [SerializeField] private TMP_Text sensitivityValue;

    [Header("Music Volume")]
    [SerializeField] private Slider musicVolumeSlider;
    [SerializeField] private TMP_Text musicVolumeValue;

    [Header("Gameplay References (Optional)")]
    [SerializeField] private MouseLook mouseLook;
    [SerializeField] private AudioSource backgroundMusic;

    private void Start()
    {
        LoadSettings();

        sensitivitySlider.onValueChanged.AddListener(
            SetSensitivity);

        musicVolumeSlider.onValueChanged.AddListener(
            SetMusicVolume);
    }

    public void LoadSettings()
    {
        float sensitivity = PlayerPrefs.GetFloat(
            "MouseSensitivity", 0.15f);

        float volume = PlayerPrefs.GetFloat(
            "MusicVolume", 0.4f);

        sensitivitySlider.SetValueWithoutNotify(sensitivity);
        musicVolumeSlider.SetValueWithoutNotify(volume);

        SetSensitivity(sensitivitySlider.value);
        SetMusicVolume(musicVolumeSlider.value);
    }

    public void SetSensitivity(float value)
    {
        value = Mathf.Clamp(value, 0.05f, 0.5f);

        PlayerPrefs.SetFloat("MouseSensitivity", value);

        sensitivityValue.text = value.ToString("F2");

        // Apply sensitivity immediately during gameplay
        if (mouseLook != null)
        {
            mouseLook.SetSensitivity(value);
        }

        PlayerPrefs.Save();
    }

    public void SetMusicVolume(float value)
    {
        value = Mathf.Clamp01(value);

        PlayerPrefs.SetFloat("MusicVolume", value);

        musicVolumeValue.text =
            Mathf.RoundToInt(value * 100) + "%";

        // Apply volume immediately during gameplay
        if (backgroundMusic != null)
        {
            backgroundMusic.volume = value;
        }

        PlayerPrefs.Save();
    }

    public void ResetSettings()
    {
        sensitivitySlider.SetValueWithoutNotify(0.15f);
        musicVolumeSlider.SetValueWithoutNotify(0.4f);

        SetSensitivity(0.15f);
        SetMusicVolume(0.4f);
    }

    private void OnDestroy()
    {
        if (sensitivitySlider != null)
        {
            sensitivitySlider.onValueChanged.RemoveListener(
                SetSensitivity);
        }

        if (musicVolumeSlider != null)
        {
            musicVolumeSlider.onValueChanged.RemoveListener(
                SetMusicVolume);
        }
    }
}
