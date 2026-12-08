using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class SpellManager : MonoBehaviour
{
    public static SpellManager Instance;

    [SerializeField] private LayerMask pathZoneLayer;   // chọn PathZone
    [SerializeField] private Color validColor = new Color(1f, 0.6f, 0.1f, 0.35f);
    [SerializeField] private Color invalidColor = new Color(1f, 0.2f, 0.2f, 0.35f);
    [SerializeField] private float spawnMargin = 2f;    // máy bay xuất hiện cách mép trên màn hình bao xa

    private SpellData selected;
    private SpriteRenderer indicator;
    private Dictionary<SpellData, float> nextUse = new Dictionary<SpellData, float>();
    private static Sprite circleSprite;

    public bool IsTargeting => selected != null;

    void Awake() { Instance = this; }

    public float CooldownLeft(SpellData s)
    {
        return nextUse.TryGetValue(s, out float t) ? Mathf.Max(0f, t - Time.time) : 0f;
    }

    public void BeginTargeting(SpellData spell)
    {
        if (GameManager.Instance.isGameOver) return;
        Cancel();

        if (BuildManager.Instance != null) BuildManager.Instance.CancelBuildPublic();
        if (CooldownLeft(spell) > 0f) return;
        if (!GameManager.Instance.CanAfford(spell.cost)) { return; }

        selected = spell;

        GameObject go = new GameObject("SpellIndicator");
        indicator = go.AddComponent<SpriteRenderer>();
        indicator.sprite = GetCircleSprite();
        indicator.sortingOrder = 50;
        go.transform.localScale = Vector3.one * spell.radius * 2f;   
    }
    void Update()
    {
        if (selected == null) return;
        if (GameManager.Instance.isGameOver) { Cancel(); return; }

        Vector3 pos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        pos.z = 0f;
        indicator.transform.position = pos;

        bool valid = Physics2D.OverlapPoint(pos, pathZoneLayer) != null;
        indicator.color = valid ? validColor : invalidColor;

        if (Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.Escape)) { Cancel(); return; }

        if (Input.GetMouseButtonDown(0) && !EventSystem.current.IsPointerOverGameObject() && valid)
            Cast(pos);
    }
    void Cast(Vector2 target)
    {
        SpellData spell = selected;
        if (!GameManager.Instance.SpendGold(spell.cost)) { Cancel(); return; }

        nextUse[spell] = Time.time + spell.cooldown;

        Camera cam = Camera.main;
        float topY = cam.transform.position.y + cam.orthographicSize + spawnMargin;
        GameObject plane = Instantiate(spell.airplanePrefab, new Vector3(target.x, topY, 0f), Quaternion.identity);
        plane.GetComponent<Jet>().Init(target, spell);

        Cancel();
    }
    public void Cancel()
    {
        if (indicator != null) Destroy(indicator.gameObject);
        indicator = null;
        selected = null;
    }
    static Sprite GetCircleSprite()
    {
        if (circleSprite != null) return circleSprite;
        int size = 128;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        float r = size / 2f;
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
                tex.SetPixel(x, y, Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(r, r)) <= r
                    ? Color.white : Color.clear);
        tex.Apply();
        tex.hideFlags = HideFlags.HideAndDontSave;
        circleSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        circleSprite.hideFlags = HideFlags.HideAndDontSave;
        return circleSprite;
    }
}