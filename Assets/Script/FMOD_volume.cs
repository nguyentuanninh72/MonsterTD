using FMODUnity;
using UnityEngine;

public static class FMOD_volume
{
    const string MusicKey = "music";
    const string SfxKey = "sfx";

    public static float Music => PlayerPrefs.GetFloat(MusicKey, 1f);
    public static float Sfx => PlayerPrefs.GetFloat(SfxKey, 1f);
    public static bool MusicOn => PlayerPrefs.GetInt("musicOn", 1) == 1;
    public static bool SfxOn => PlayerPrefs.GetInt("sfxOn", 1) == 1;
    public static float MusicSliderValue => MusicOn ? Music : 0f;
    public static float SfxSliderValue => SfxOn ? Sfx : 0f;

    public static void SetMusicOn(bool on)
    {
        PlayerPrefs.SetInt("musicOn", on ? 1 : 0);
        if (on && Music <= 0f) PlayerPrefs.SetFloat(MusicKey, 1f);
        Apply("vca:/Music", on ? Music : 0f);
    }
    public static void SetSfxOn(bool on)
    {
        PlayerPrefs.SetInt("sfxOn", on ? 1 : 0);
        if (on && Sfx <= 0f) PlayerPrefs.SetFloat(SfxKey, 1f);
        Apply("vca:/SFX", on ? Sfx : 0f);
    }
    public static void SetMusic(float v)
    {
        PlayerPrefs.SetFloat(MusicKey, v);
        if (v > 0f) PlayerPrefs.SetInt("musicOn", 1);   // kéo lên là bật lại
        else PlayerPrefs.SetInt("musicOn", 0);
        Apply("vca:/Music", MusicOn ? v : 0f);
    }
    public static void SetSfx(float v)
    {
        PlayerPrefs.SetFloat(SfxKey, v);
        if (v > 0f) PlayerPrefs.SetInt("sfxOn", 1);
        else PlayerPrefs.SetInt("sfxOn", 0);
        Apply("vca:/SFX", SfxOn ? v : 0f);
    }
    // gọi lúc vào scene để áp giá trị đã lưu
    public static void ApplyAll()
    {
        Apply("vca:/Music", MusicOn ? Music : 0f);
        Apply("vca:/SFX", SfxOn ? Sfx : 0f);
    }

    static void Apply(string path, float v)
    {
        FMOD.Studio.VCA vca;
        if (RuntimeManager.StudioSystem.getVCA(path, out vca) == FMOD.RESULT.OK)
            vca.setVolume(v);
        else
            Debug.LogWarning("Không tìm thấy VCA: " + path);
    }
}
