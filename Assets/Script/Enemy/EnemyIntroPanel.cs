using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class EnemyIntroPanel : MonoBehaviour
{
    public static EnemyIntroPanel Instance;

    [SerializeField] private GameObject panel;
    [SerializeField] private Image iconImage;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI infoText;

    private Queue<Enemy> queue = new Queue<Enemy>();

    void Awake()
    {
        Instance = this;
        panel.SetActive(false);
    }

    // EnemyRespawn gọi và chờ cho tới khi người chơi xem hết
    public IEnumerator ShowEnemies(List<Enemy> enemies)
    {
        queue = new Queue<Enemy>(enemies);
        Time.timeScale = 0f;          
        panel.SetActive(true);
        ShowNext();
        while (panel.activeSelf) yield return null;   // chờ đóng panel
        Time.timeScale = 1f;
    }

    void ShowNext()
    {
        if (queue.Count == 0)
        {
            panel.SetActive(false);
            return;
        }

        Enemy e = queue.Dequeue();
        nameText.text = e.EnemyName;
        infoText.text = e.Description + "\n\nHP: " + e.MaxHealthValue + "   Speed: " + e.BaseSpeed;

        iconImage.sprite = e.IntroIcon;
        iconImage.enabled = e.IntroIcon != null;
    }

    public void OnContinue()
    {
        ShowNext();
    }
}