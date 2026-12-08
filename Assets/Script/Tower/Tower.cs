using UnityEngine;

public abstract class Tower : MonoBehaviour
{
    [Header("Hiển thị tầm đánh")]
    [SerializeField] private Color rangeColor = new Color(1f, 1f, 1f, 0.2f);

    private GameObject rangeObj;
    private static Sprite circleSprite;
    public TowerData Data { get; set; }

    protected virtual float RangeToShow => 0f;
    void Update()
    {
        Tick();
    }

    // Logic mỗi frame của từng loại tower. Con ghi đè nếu cần.
    protected virtual void Tick() { }

    public void ShowRange(bool show)
    {
        if (RangeToShow <= 0f) return;

        if (show && rangeObj == null) CreateRangeIndicator();
        if (rangeObj == null) return;

        if (show)
        {
            float parentScale = Mathf.Abs(transform.lossyScale.x);
            rangeObj.transform.localScale = Vector3.one * (RangeToShow * 2f / parentScale);
        }
        rangeObj.SetActive(show);
    }

    void CreateRangeIndicator()
    {
        rangeObj = new GameObject("RangeIndicator");
        rangeObj.transform.SetParent(transform);
        rangeObj.transform.localPosition = Vector3.zero;

        SpriteRenderer sr = rangeObj.AddComponent<SpriteRenderer>();
        sr.sprite = GetCircleSprite();
        sr.color = rangeColor;

        SpriteRenderer towerSr = GetComponentInChildren<SpriteRenderer>();
        if (towerSr != null && towerSr.gameObject != rangeObj)
        {
            sr.sortingLayerID = towerSr.sortingLayerID;
            sr.sortingOrder = towerSr.sortingOrder - 1;
        }
    }

    static Sprite GetCircleSprite()
    {
        if (circleSprite != null) return circleSprite;

        int size = 128;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        float r = size / 2f;
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(r, r));
                tex.SetPixel(x, y, d <= r ? Color.white : Color.clear);
            }
        tex.Apply();
        tex.hideFlags = HideFlags.HideAndDontSave;

        circleSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
        circleSprite.hideFlags = HideFlags.HideAndDontSave;
        return circleSprite;
    }
}