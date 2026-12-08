using System.Collections;
using UnityEngine;
using TMPro;
using FMODUnity;

public class WaveBanner : MonoBehaviour
{
    public static WaveBanner Instance;

    [SerializeField] private GameObject panel;
    [SerializeField] private TextMeshProUGUI waveText;
    [SerializeField] private CanvasGroup canvasGroup;      // trên panel, để làm mờ dần (tùy chọn)
    [SerializeField] private float showTime = 2f;
    [SerializeField] private float fadeTime = 0.4f;
    [SerializeField] private EventReference waveStartEvent;   // kéo SFX/WaveStart vào

    private Coroutine routine;

    void Awake()
    {
        Instance = this;
        panel.SetActive(false);
    }

    public void Show(int current, int total)
    {
        if (routine != null) StopCoroutine(routine);
        routine = StartCoroutine(ShowRoutine(current, total));
    }

    IEnumerator ShowRoutine(int current, int total)
    {
        waveText.text = "WAVE " + current + " / " + total;
        panel.SetActive(true);
        if (!waveStartEvent.IsNull) RuntimeManager.PlayOneShot(waveStartEvent);
        if (canvasGroup != null) canvasGroup.alpha = 1f;
        // dùng unscaled time để vẫn chạy đúng nếu game đang pause
        yield return new WaitForSecondsRealtime(showTime);

        if (canvasGroup != null)
        {
            for (float t = 0f; t < fadeTime; t += Time.unscaledDeltaTime)
            {
                canvasGroup.alpha = 1f - t / fadeTime;
                yield return null;
            }
        }
        
        panel.SetActive(false);
        routine = null;
    }
}