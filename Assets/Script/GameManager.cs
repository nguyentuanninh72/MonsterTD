using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using FMODUnity;

public class GameManager : MonoBehaviour
{
    [Header("Âm thanh (FMOD)")]
    [SerializeField] private EventReference winEvent;
    [SerializeField] private EventReference gameOverEvent;
    [SerializeField] private InGameMusic bgm;

    [Header("Level")]
    [SerializeField] private LevelList levelList;
    public LevelData CurrentLevel { get; private set; }
    private int levelIndex;
    public int Level => levelIndex + 1;
    public static GameManager Instance;
    [Header("Gold Settings")]
    [SerializeField] private int gold=200;
    [SerializeField] private TMPro.TextMeshProUGUI goldText;

    [Header("Victory")]
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private TMPro.TextMeshProUGUI victoryText;
    [SerializeField] private GameObject nextLevelButton;

    [Header("LifePoint Settings")]
    [SerializeField] private int lifePoint = 50;
    [SerializeField] private TMPro.TextMeshProUGUI lifePointText;

    [Header("Level")]
    public int Lv => SceneManager.GetActiveScene().buildIndex;

    [SerializeField] private GameObject gameOverPanel;
    public bool isGameOver { get; private set; }
    private void Awake()
    {
        if (victoryPanel != null) victoryPanel.SetActive(false);
        Instance = this;
        Time.timeScale = 1f;     

        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        Instance = this;
        Time.timeScale = 1f;

        levelIndex = Mathf.Clamp(LevelSession.CurrentIndex, 0, levelList.levels.Count - 1);
        CurrentLevel = levelList.levels[levelIndex];
        gold = CurrentLevel.startGold;
        lifePoint = CurrentLevel.startLife;
        UpdateUI();
    }
    private void Start()
    {
        FMOD_volume.ApplyAll();
    }
    private void Update()
    {
        
    }

    public void LevelComplete()
    {
        if(bgm!=null) bgm.StopMusic();
        if (isGameOver) return;
        isGameOver = true;
        if (!winEvent.IsNull) RuntimeManager.PlayOneShot(winEvent);

        GameProgress.Unlock(Level + 1);
        bool hasNext = levelIndex + 1 < levelList.levels.Count;
        if (nextLevelButton != null) nextLevelButton.SetActive(hasNext);
        if (victoryPanel != null) victoryPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void NextLevel()
    {
        if (levelIndex + 1 < levelList.levels.Count)
        {
            LevelSession.CurrentIndex = levelIndex + 1;
            ReloadGame();
        }
        else ExitToMenu();
    }

    public bool CanAfford(int cost) =>  gold >= cost;
    public bool SpendGold(int cost)
    {
        if (!CanAfford(cost)) return false;

        gold -= cost;
        UpdateUI();
        return true;
    }
    public void AddGold(int amount)
    {
        gold += amount;
        UpdateUI();
    }
    public void LoseLife(int amount)
    {
        if(isGameOver) return;
        lifePoint -= amount;
        if (lifePoint <= 0)
        {
            lifePoint = 0;
            GameOver();
        }
        UpdateUI();
    }
    private void GameOver()
    {
        if(bgm != null) bgm.StopMusic();
        isGameOver = true;
        if (!gameOverEvent.IsNull) RuntimeManager.PlayOneShot(gameOverEvent);
        Time.timeScale = 0f;
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
    }
    public void Restart() { ReloadGame(); }
    public void ExitToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }
    void ReloadGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    private  void UpdateUI()
    {
        if(goldText != null) goldText.text = "Gold: " + gold.ToString();
        if(lifePointText != null) lifePointText.text = "Life: " + lifePoint.ToString();
    }

}
