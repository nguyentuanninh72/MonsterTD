using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TowerButton : MonoBehaviour
{
    [SerializeField] private TowerData data;
    [SerializeField] private Image iconImage;

    void Start()
    {
        LevelData lv = GameManager.Instance != null ? GameManager.Instance.CurrentLevel : null;
        if (lv != null && lv.availableTowers.Count > 0 && !lv.availableTowers.Contains(data))
        {
            gameObject.SetActive(false);   // Grid Layout tự xếp lại các nút còn lại
            return;
        }
        Refresh();
        GetComponent<Button>().onClick.AddListener(OnClick);
    }

    void OnValidate()
    {
        Refresh();
    }

    void Refresh()
    {
        if (data == null) return;
        if (iconImage != null) iconImage.sprite = data.icon;
    }
    void OnClick()
    {
        BuildManager.Instance.SelectTower(data);
    }
}