using UnityEngine;
using TMPro;

public class WaveProgressUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI waveText;

    private void Update()
    {
        if (EnemyRespawn.Instance != null)
        {
            waveText.text = "Wave: " + EnemyRespawn.Instance.CurrentWave + "/" + EnemyRespawn.Instance.TotalWaves;
        }
    }
}
