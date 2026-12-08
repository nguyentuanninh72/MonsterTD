using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class SpellButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private SpellData data;
    [SerializeField] private Image iconImage;
    [SerializeField] private TextMeshProUGUI costText;
    [SerializeField] private Image cooldownOverlay;
    private Button button;
    void Awake() { button = GetComponent<Button>(); }
    void Start()
    {
        if (GameManager.Instance != null && GameManager.Instance.Level < data.unlockLevel)
        {
            gameObject.SetActive(false);   
            return;
        }
        if (data != null && iconImage != null) iconImage.sprite = data.icon;
        button.onClick.AddListener(() => SpellManager.Instance.BeginTargeting(data));
    }
    void Update()
    {
        if (data == null || SpellManager.Instance == null) return;
        float cd = SpellManager.Instance.CooldownLeft(data);
        button.interactable = cd <= 0f;
        if (costText != null)
            costText.text = cd > 0f ? Mathf.CeilToInt(cd) + "s" : data.cost + "g";
        if (cooldownOverlay != null)
        {
            float fill = data.cooldown > 0f ? cd / data.cooldown : 0f;
            cooldownOverlay.fillAmount = fill;
            cooldownOverlay.enabled = cd > 0f;
        }
    }
    public void OnPointerEnter(PointerEventData e)
    {
        if (data == null) return;
        TowerInfoPanel.Instance.ShowText(data.spellName + "  -  " + data.cost + " gold\n" + data.description);
    }
    public void OnPointerExit(PointerEventData e) { TowerInfoPanel.Instance.Hide(); }
}