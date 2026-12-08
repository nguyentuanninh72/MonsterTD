using UnityEngine;
using FMOD.Studio;
using FMODUnity;

public class InGameMusic : MonoBehaviour
{
    [SerializeField] private EventReference musicEvent;   

    private EventInstance instance;

    void Start()
    {
        FMOD_volume.ApplyAll();   

        if (musicEvent.IsNull) return;
        instance = RuntimeManager.CreateInstance(musicEvent);
        instance.start();
    }
    public void StopMusic(bool fade = true)
    {
        if (!instance.isValid()) return;
        instance.stop(fade ? FMOD.Studio.STOP_MODE.ALLOWFADEOUT : FMOD.Studio.STOP_MODE.IMMEDIATE);
    }
    void OnDestroy()
    {
        if (!instance.isValid()) return;
        instance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
        instance.release();
    }
}