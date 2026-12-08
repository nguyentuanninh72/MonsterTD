using UnityEngine;
using UnityEngine.UI;

public class SettingsMenu : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    void Start()
    {
        musicSlider.value = FMOD_volume.MusicSliderValue;
        sfxSlider.value = FMOD_volume.SfxSliderValue;
        FMOD_volume.ApplyAll();

        musicSlider.onValueChanged.AddListener(FMOD_volume.SetMusic);
        sfxSlider.onValueChanged.AddListener(FMOD_volume.SetSfx);

        panel.SetActive(false);
    }
    public void Open()
    {
        panel.SetActive(true);
        Time.timeScale = 0f;  
    }

    public void Close()
    {
        panel.SetActive(false);
        if (!GameManager.Instance.isGameOver) Time.timeScale = 1f;
    }
    public void Restart()
    {
        GameManager.Instance.Restart();
    }
}