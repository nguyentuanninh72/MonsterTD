using UnityEngine;

public static class GameAudio
{
    public static float MusicVolume => PlayerPrefs.GetFloat("music", 1f);
    public static float SfxVolume => PlayerPrefs.GetFloat("sfx", 1f);

    public static void SetMusic(float v) { PlayerPrefs.SetFloat("music", v); }
    public static void SetSfx(float v) { PlayerPrefs.SetFloat("sfx", v); }
}
