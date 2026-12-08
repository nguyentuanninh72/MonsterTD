using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TowerInfoPanel : MonoBehaviour
{
    public static TowerInfoPanel Instance;

    [SerializeField] private GameObject panel;        
    [SerializeField] private TextMeshProUGUI infoText;
    [SerializeField] private Image iconImage;
    void Awake()
    {
        Instance = this;
        panel.SetActive(false);
        if (iconImage != null) iconImage.preserveAspect = true;
    }

    public void Show(TowerData data)
    {
        infoText.text = data.towerName + "  -  " + data.cost + " gold\n" + data.description;
        if (iconImage != null)
        {
            iconImage.sprite = data.icon;
            iconImage.enabled = data.icon != null;   
        }
        panel.SetActive(true);
    }

    public void Hide()
    {
        panel.SetActive(false);
    }
    public void ShowText(string text)
    {
        infoText.text = text;
        if (iconImage != null) iconImage.enabled = false;
        panel.SetActive(true);
    }
}