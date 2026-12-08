using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaveRuntime
{
    public Wave data;
    public int alive;
    public bool finishedSpawning;
    public bool Cleared => finishedSpawning && alive <= 0;
}

public class EnemyRespawn : MonoBehaviour
{
    public static EnemyRespawn Instance;

    [SerializeField] private Transform path;
    [SerializeField] private GameObject playButton;

    private List<WaveRuntime> waves = new List<WaveRuntime>();
    private HashSet<string> shownThisLevel = new HashSet<string>();

    private bool started, allWavesLaunched;
    private int spawningWaves, aliveCount;

    public int CurrentWave { get; private set; }
    public int TotalWaves => waves.Count;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        // GameManager.Awake đã chạy xong nên CurrentLevel có sẵn
        LevelData level = GameManager.Instance.CurrentLevel;
        foreach (Wave w in level.waves)
            waves.Add(new WaveRuntime { data = w });
    }

    public void StartWave()
    {
        if (started) return;
        started = true;
        if (playButton != null) playButton.SetActive(false);
        StartCoroutine(RunWaves());
    }

    IEnumerator RunWaves()
    {
        for (int i = 0; i < waves.Count; i++)
        {
            WaveRuntime wave = waves[i];

            if (i > 0)
            {
                WaveRuntime prev = waves[i - 1];
                float timer = 0f;
                while (!prev.Cleared && timer < wave.data.maxWaitTime)
                {
                    timer += Time.deltaTime;
                    yield return null;
                }
            }

            List<Enemy> newEnemies = GetNewEnemies(wave.data);
            if (newEnemies.Count > 0 && EnemyIntroPanel.Instance != null)
            {
                yield return EnemyIntroPanel.Instance.ShowEnemies(newEnemies);
                foreach (Enemy e in newEnemies) EnemySeen.MarkSeen(e.EnemyId);
            }

            CurrentWave = i + 1;

            if (WaveBanner.Instance != null)
                WaveBanner.Instance.Show(CurrentWave, TotalWaves);
            spawningWaves++;
            StartCoroutine(SpawnWave(wave));
        }

        allWavesLaunched = true;
        CheckVictory();
    }

    IEnumerator SpawnWave(WaveRuntime wave)
    {
        foreach (EnemyGroup group in wave.data.groups)
        {
            if (group.delayBefore > 0f) yield return new WaitForSeconds(group.delayBefore);

            for (int k = 0; k < group.count; k++)
            {
                SpawnEnemy(group.enemyPrefab, wave);
                if (k < group.count - 1) yield return new WaitForSeconds(group.interval);
            }
        }

        wave.finishedSpawning = true;
        spawningWaves--;
        CheckVictory();
    }

    void SpawnEnemy(GameObject prefab, WaveRuntime wave)
    {
        if (prefab == null) { Debug.LogWarning("Có nhóm enemy chưa gán prefab!"); return; }

        GameObject obj = Instantiate(prefab, path.GetChild(0).position, Quaternion.identity);
        Enemy enemy = obj.GetComponent<Enemy>();
        enemy.path = path;
        enemy.SourceWave = wave;

        wave.alive++;
        aliveCount++;
    }

    public void OnEnemyRemoved(WaveRuntime wave)
    {
        aliveCount--;
        if (wave != null) wave.alive--;
        CheckVictory();
    }

    void CheckVictory()
    {
        if (allWavesLaunched && spawningWaves == 0 && aliveCount <= 0
            && !GameManager.Instance.isGameOver)
            GameManager.Instance.LevelComplete();
    }

    List<Enemy> GetNewEnemies(Wave wave)
    {
        List<Enemy> list = new List<Enemy>();
        if (wave.introMode == Wave.IntroMode.Never) return list;

        foreach (EnemyGroup g in wave.groups)
        {
            if (g.enemyPrefab == null) continue;
            Enemy e = g.enemyPrefab.GetComponent<Enemy>();
            if (e == null) continue;

            string id = e.EnemyId;
            if (shownThisLevel.Contains(id)) continue;

            bool show = wave.introMode == Wave.IntroMode.ForceShow || !EnemySeen.HasSeen(id);
            shownThisLevel.Add(id);
            if (show) list.Add(e);
        }
        return list;
    }
}