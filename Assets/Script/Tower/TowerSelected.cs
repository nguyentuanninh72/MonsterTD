using UnityEngine;
using UnityEngine.EventSystems;

public class TowerSelector : MonoBehaviour
{
    [SerializeField] private LayerMask towerLayer;   

    private Tower selectedTower;   

    void Update()
    {
        if (GameManager.Instance.isGameOver) return;
        if (BuildManager.Instance.isBuilding)
        {
            Deselect();
            return;
        }
        if (BuildManager.Instance.isBuilding || (SpellManager.Instance != null && SpellManager.Instance.IsTargeting))
        {
            Deselect();
            return;
        }
        if (Input.GetMouseButtonDown(0) && !EventSystem.current.IsPointerOverGameObject())
        {
            Vector2 pos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Collider2D hit = Physics2D.OverlapPoint(pos, towerLayer);

            Tower tower = hit != null ? hit.GetComponentInParent<Tower>() : null;

            if (tower == selectedTower) return;  
            Deselect();
            if (tower != null)
            {
                selectedTower = tower;
                selectedTower.ShowRange(true);
                if (tower.Data != null && TowerInfoPanel.Instance != null) TowerInfoPanel.Instance.Show(tower.Data);
            }
        }
    }

    void Deselect()
    {
        if (selectedTower != null) selectedTower.ShowRange(false);
        selectedTower = null;
        if (TowerInfoPanel.Instance != null) TowerInfoPanel.Instance.Hide();
    }
}