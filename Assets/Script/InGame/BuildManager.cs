using UnityEngine;
using UnityEngine.EventSystems;
using FMODUnity;

public class BuildManager : MonoBehaviour
{
    public static BuildManager Instance;
    private Color[] originalColors;
    [Header("Layers")]
    [SerializeField] private LayerMask pathZoneLayer;
    [SerializeField] private LayerMask buildZoneLayer;  
    [SerializeField] private LayerMask blockedLayer;    
    [SerializeField] private LayerMask towerLayer;      
    [SerializeField] private Color invalidColor = new Color(1f, 0.3f, 0.3f);

    [SerializeField] private EventReference placeEvent;
    private TowerData selected;
    private GameObject ghost;
    private SpriteRenderer[] ghostRenderers;
    private float footprintRadius;
    public bool isBuilding => selected != null;

    void Awake()
    {
        Instance = this;
    }
    public void CancelBuildPublic() { CancelBuild(); }
    public void SelectTower(TowerData data)
    {
        if (GameManager.Instance.isGameOver) return; 
        CancelBuild();
        if (SpellManager.Instance != null) SpellManager.Instance.Cancel();
        if (!GameManager.Instance.CanAfford(int.Parse(data.cost)))
        {
            Debug.Log("Không đủ gold!");
            return;
        }

        selected = data;
        footprintRadius = GetFootprintRadius(data.prefab);

        ghost = Instantiate(data.prefab);
        DisableGhost(ghost);

        Tower ghostTower = ghost.GetComponent<Tower>();
        if (ghostTower != null) ghostTower.ShowRange(true);

        ghostRenderers = ghost.GetComponentsInChildren<SpriteRenderer>();

        originalColors = new Color[ghostRenderers.Length];
        for (int i = 0; i < ghostRenderers.Length; i++)
            originalColors[i] = ghostRenderers[i].color;
    }

    void Update()
    {
        if(GameManager.Instance.isGameOver) { CancelBuild(); return; }
        if (selected == null) return;

        Vector3 pos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        pos.z = 0;
        ghost.transform.position = pos;

        bool valid = CanPlace(pos);
        SetGhostState(valid);

        if (Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.Escape))
        {
            CancelBuild();
            return;
        }

        if (Input.GetMouseButtonDown(0) && !EventSystem.current.IsPointerOverGameObject())
        {
            if (!valid) return;
            if (!placeEvent.IsNull)
                RuntimeManager.PlayOneShot(placeEvent, pos);   
            Place(pos);
        }
    }
    bool CanPlace(Vector2 pos)
    {
        bool onPath = selected.placeOnPath;
        LayerMask zone = onPath ? pathZoneLayer : buildZoneLayer;
        if (Physics2D.OverlapPoint(pos, zone) == null) return false;
        for (int i = 0; i < 8; i++)
        {
            float a = i * Mathf.PI / 4f;
            Vector2 edge = pos + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * footprintRadius;
            if (Physics2D.OverlapPoint(edge, zone) == null) return false;
        }
        if (!onPath && Physics2D.OverlapCircle(pos, footprintRadius, blockedLayer) != null) return false;
        if (Physics2D.OverlapCircle(pos, footprintRadius, towerLayer) != null) return false;

        return true;
    }

    void Place(Vector3 pos)
    {
        if (!GameManager.Instance.SpendGold(int.Parse(selected.cost)))
        {
            CancelBuild();
            return;
        }

        GameObject obj = Instantiate(selected.prefab, pos, Quaternion.identity);
        Tower t = obj.GetComponent<Tower>();
        if (t != null) t.Data = selected;
        CancelBuild();
    }

    void CancelBuild()
    {
        if (ghost != null) Destroy(ghost);
        ghost = null;
        ghostRenderers = null;
        selected = null;
    }

    float GetFootprintRadius(GameObject prefab)
    {
        CircleCollider2D circle = prefab.GetComponent<CircleCollider2D>();
        if (circle == null)
        {
            Debug.LogWarning("Prefab tower chưa có Circle Collider 2D làm footprint!");
            return 0.5f;
        }
        Vector3 s = prefab.transform.lossyScale;
        return circle.radius * Mathf.Max(Mathf.Abs(s.x), Mathf.Abs(s.y));
    }

    void DisableGhost(GameObject g)
    {
        foreach (MonoBehaviour mb in g.GetComponentsInChildren<MonoBehaviour>()) mb.enabled = false;
        foreach (Collider2D c in g.GetComponentsInChildren<Collider2D>()) c.enabled = false;
    }

    void SetGhostState(bool valid)
    {
        for (int i = 0; i < ghostRenderers.Length; i++)
        {
            Color c = originalColors[i];

            if (valid) c.a = originalColors[i].a * 0.5f;       
            else
            {
                c = originalColors[i] * invalidColor;   
                c.a = originalColors[i].a;              
            }

            ghostRenderers[i].color = c;
        }
    }
}