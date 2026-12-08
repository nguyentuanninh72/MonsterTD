using UnityEngine;
using UnityEngine.UI;

public class SoundSettings : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private GameObject blocker;      

    [Header("Nút Music")]
    [SerializeField] private Image musicIcon;
    [SerializeField] private Sprite musicOnSprite;
    [SerializeField] private Sprite musicOffSprite;

    [Header("Nút SFX")]
    [SerializeField] private Image sfxIcon;
    [SerializeField] private Sprite sfxOnSprite;
    [SerializeField] private Sprite sfxOffSprite;

    void Start()
    {
        panel.SetActive(false);
        if (blocker != null) blocker.SetActive(false);
        Refresh();
    }

    // gắn vào SettingButton
    public void TogglePanel()
    {
        bool open = !panel.activeSelf;
        panel.SetActive(open);
        if (blocker != null) blocker.SetActive(open);
    }

    // gắn vào Blocker (bấm ra ngoài)
    public void Close()
    {
        panel.SetActive(false);
        if (blocker != null) blocker.SetActive(false);
    }

    // gắn vào MusicButton
    public void ToggleMusic()
    {
        FMOD_volume.SetMusicOn(!FMOD_volume.MusicOn);
        Refresh();
    }

    // gắn vào SfxButton
    public void ToggleSfx()
    {
        FMOD_volume.SetSfxOn(!FMOD_volume.SfxOn);
        Refresh();
    }

    void Refresh()
    {
        musicIcon.sprite = FMOD_volume.MusicOn ? musicOnSprite : musicOffSprite;
        sfxIcon.sprite = FMOD_volume.SfxOn ? sfxOnSprite : sfxOffSprite;
    }
}