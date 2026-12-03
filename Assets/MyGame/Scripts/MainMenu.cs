using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;

public class MainMenu : MonoBehaviour
{
    private const string BackgroundMusicVolumeKey = "BackgroundMusicVolume";

    public GameObject powerUpMenu;
    public GameObject targetMenu;
    public GameObject defaultMenu;
    public GameObject backButton;
    public AudioSource buttonClickSound;
    public AudioSource backgroundMusic;
    public Slider backgroundMusicSlider;
    public TMP_Text highScoreText;

    private void Start()
    {
        float volume = PlayerPrefs.GetFloat(BackgroundMusicVolumeKey, backgroundMusic.volume);
        backgroundMusic.volume = volume;
        backgroundMusicSlider.value = volume;
        backgroundMusicSlider.onValueChanged.AddListener(SetBackgroundMusicVolume);
        int savedHighScore = PlayerPrefs.GetInt("HighScore", 0);
        highScoreText.text = "Highscore: " + savedHighScore;
    }

    public void SetBackgroundMusicVolume(float volume)
    {
        backgroundMusic.volume = volume;
        PlayerPrefs.SetFloat(BackgroundMusicVolumeKey, volume);
    }

    public void ShowPowerUpMenu()
    {
        buttonClickSound.Play();
        powerUpMenu.SetActive(true);
        targetMenu.SetActive(false);
        defaultMenu.SetActive(false);
        backButton.SetActive(true);
    }

    public void ShowTargetMenu()
    {
        buttonClickSound.Play();
        powerUpMenu.SetActive(false);
        targetMenu.SetActive(true);
        defaultMenu.SetActive(false);
        backButton.SetActive(true);
    }

    public void ShowDefaultMenu()
    {
        buttonClickSound.Play();
        powerUpMenu.SetActive(false);
        targetMenu.SetActive(false);
        defaultMenu.SetActive(true);
        backButton.SetActive(false);
    }
}

