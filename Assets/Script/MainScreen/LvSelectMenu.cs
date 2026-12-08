using UnityEngine;
using FMODUnity;
using FMOD.Studio;

public class LevelSelectMenu : MonoBehaviour
{
    [Header("Debug (chỉ có tác dụng trong Editor / Development Build)")]
    [SerializeField] private bool unlockAllLevels = false;

    [Header("Âm thanh (FMOD)")]
    [SerializeField] private EventReference menuMusic;      
    [SerializeField] private EventReference clickEvent;

    private EventInstance musicInstance;
    void Awake()
    {
        GameProgress.SetUnlockAll(unlockAllLevels);
    }
    void Start()
    {
        Time.timeScale = 1f;
        FMOD_volume.ApplyAll();

        if (!menuMusic.IsNull)
        {
            musicInstance = RuntimeManager.CreateInstance(menuMusic);
            musicInstance.start();
        }
    }
    void OnDestroy()
    {
        if (musicInstance.isValid())
        {
            musicInstance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
            musicInstance.release();
        }
    }
    public void PlayClick()
    {
        if (!clickEvent.IsNull) RuntimeManager.PlayOneShot(clickEvent);
    }
    public void ResetProgress()
    {
        GameProgress.ResetAll();
        UnityEngine.SceneManagement.SceneManager.LoadScene(0);
    }
}