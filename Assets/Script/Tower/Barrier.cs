using UnityEngine;

public class Barrier : Tower
{
    [Header("Chống chịu")]
    [SerializeField] private float maxHealth = 200f;

    [Header("Thanh máu")]
    [SerializeField] private Vector2 hpBarSize = new Vector2(1f, 0.15f);
    [SerializeField] private float hpBarOffsetY = 0.8f;
    [SerializeField] private Color hpBarColor = Color.green;

    private float currentHealth;
    private Transform hpRoot, hpFill;
    private static Sprite barSprite;

    void Awake()
    {
        currentHealth = maxHealth;
    }

    // Tạo thanh máu ở Start, không phải Awake: bản ghost khi đặt tower bị tắt script
    void Start()
    {
        CreateHpBar();
    }

    public void TakeDamage(float damage)
    {
        damage = Mathf.Max(1f, damage );   // tối thiểu 1 để barrier không bất tử
        currentHealth -= damage;
        UpdateHpBar();

        if (currentHealth <= 0f) Destroy(gameObject);   
    }

    void LateUpdate()
    {
        if (hpRoot == null) return;
        hpRoot.position = transform.position + Vector3.up * hpBarOffsetY;
        hpRoot.rotation = Quaternion.identity;
    }

    void CreateHpBar()
    {
        hpRoot = new GameObject("HpBar").transform;
        hpRoot.SetParent(transform);
        hpRoot.localScale = new Vector3(1f / Mathf.Abs(transform.lossyScale.x),
                                        1f / Mathf.Abs(transform.lossyScale.y), 1f);

        GameObject fill = new GameObject("Fill");
        fill.transform.SetParent(hpRoot, false);
        fill.transform.localPosition = new Vector3(-hpBarSize.x / 2f, 0f, 0f);
        fill.transform.localScale = new Vector3(hpBarSize.x, hpBarSize.y, 1f);

        SpriteRenderer fsr = fill.AddComponent<SpriteRenderer>();
        fsr.sprite = GetBarSprite();
        fsr.color = hpBarColor;
        hpFill = fill.transform;

        SpriteRenderer sr = GetComponentInChildren<SpriteRenderer>();
        if (sr != null)
        {
            fsr.sortingLayerID = sr.sortingLayerID;
            fsr.sortingOrder = sr.sortingOrder + 10;
        }
    }

    void UpdateHpBar()
    {
        if (hpFill == null) return;
        float ratio = Mathf.Clamp01(currentHealth / maxHealth);
        hpFill.localScale = new Vector3(hpBarSize.x * ratio, hpBarSize.y, 1f);
    }

    static Sprite GetBarSprite()
    {
        if (barSprite != null) return barSprite;
        Texture2D tex = new Texture2D(1, 1, TextureFormat.RGBA32, false);
        tex.SetPixel(0, 0, Color.white);
        tex.Apply();
        tex.hideFlags = HideFlags.HideAndDontSave;
        barSprite = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0f, 0.5f), 1f);
        barSprite.hideFlags = HideFlags.HideAndDontSave;
        return barSprite;
    }
}