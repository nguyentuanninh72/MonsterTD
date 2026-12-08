using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class LevelButton : MonoBehaviour
{
    [SerializeField] private int level = 1;              
    [SerializeField] private TextMeshProUGUI label;
    [SerializeField] private GameObject lockIcon;        

    void Start()
    {
        bool unlocked = GameProgress.IsLevelUnlocked(level);

        Button btn = GetComponent<Button>();
        btn.interactable = unlocked;

        if (label != null) label.text = unlocked ? level.ToString() : "";
        if (lockIcon != null) lockIcon.SetActive(!unlocked);

        btn.onClick.AddListener(() =>
        {
            LevelSession.CurrentIndex = level - 1;  
            UnityEngine.SceneManagement.SceneManager.LoadScene(1); 
        });
    }
}