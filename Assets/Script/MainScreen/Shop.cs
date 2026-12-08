using UnityEngine;
using UnityEngine.UI;

public class ShopMenu : MonoBehaviour
{
    [System.Serializable]
    public class Tab
    {
        public Button tabButton;     
        public GameObject page;      
    }

    [SerializeField] private GameObject shopPanel;
    [SerializeField] private Tab[] tabs;

    [Header("Màu tab")]
    [SerializeField] private Color activeColor = Color.white;
    [SerializeField] private Color inactiveColor = new Color(0.6f, 0.6f, 0.6f, 1f);

    void Start()
    {
        for (int i = 0; i < tabs.Length; i++)
        {
            int index = i;  
            tabs[i].tabButton.onClick.AddListener(() => SelectTab(index));
        }

        shopPanel.SetActive(false);
    }

    public void Open()
    {
        shopPanel.SetActive(true);
        SelectTab(0);   
    }
    public void Close()
    {
        shopPanel.SetActive(false);
    }
    public void SelectTab(int index)
    {
        for (int i = 0; i < tabs.Length; i++)
        {
            bool active = i == index;
            tabs[i].page.SetActive(active);

            Image img = tabs[i].tabButton.GetComponent<Image>();
            if (img != null) img.color = active ? activeColor : inactiveColor;
        }
    }
}