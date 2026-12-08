using UnityEngine;

public static class GameProgress
{
    private static bool unlockAllRequested;

    public static void SetUnlockAll(bool value)
    {
        unlockAllRequested = value;
    }

    // chỉ có tác dụng trong Editor / Development Build; bản Release luôn false
    public static bool UnlockAll
    {
        get
        {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            return unlockAllRequested;
#else
            return false;
#endif
        }
    }
    public static int SavedUnlockedLevel => PlayerPrefs.GetInt("unlockedLevel", 1);
    public static bool IsLevelUnlocked(int level)
    {
        return UnlockAll || level <= SavedUnlockedLevel;
    }

    public static void Unlock(int level)
    {
        if (level > SavedUnlockedLevel)
        {
            PlayerPrefs.SetInt("unlockedLevel", level);
            PlayerPrefs.Save();
        }
    }
    public static void ResetAll()
    {
        PlayerPrefs.SetInt("unlockedLevel", 1);
        PlayerPrefs.Save();
    }
}