using UnityEngine;
using FMODUnity;
public class Enemy : MonoBehaviour
{
    protected SpriteRenderer sr;
    protected Animator anim;

    [Header("Âm thanh đánh barrier (FMOD)")]
    [SerializeField] private EventReference barrierHitEvent;

    [Header("Barrier")]
    [SerializeField] protected float barrierDamage = 10f;          
    [SerializeField] private float barrierAttackSpeed = 1f;     // giây giữa 2 đòn
    [SerializeField] private float barrierCheckDistance = 0.6f;    // nhìn trước bao xa
    [SerializeField] private float barrierCheckRadius = 0.2f;
    [SerializeField] private LayerMask barrierLayer;

    public float HealthRatio => maxHealth <= 0 ? 1f : currentHealth / maxHealth;
    private bool isBlocked;
    protected bool isCasting;
    private float nextBarrierAttack;
    public bool IsDead => isDead;    
    protected virtual float BarrierDamage => barrierDamage;

    [Header("Giới thiệu")]
    [SerializeField] private string enemyName = "Enemy";
    [SerializeField, TextArea] private string description;
    [SerializeField] private Sprite introIcon;
    public string EnemyName => enemyName;
    public string Description => description;
    public Sprite IntroIcon => introIcon;
    public float MaxHealthValue => maxHealth;
    public float BaseSpeed => speed;

    [Header("Enemy Stats")]
    [SerializeField] protected float speed = 2f;
    [SerializeField] protected float maxHealth = 100f;
    [SerializeField] protected int goldReward = 10;
    [SerializeField] protected int lifeDamage = 1;   

    [Header("HP Bar")]
    [SerializeField] private Vector2 hpBarSize = new Vector2(1.5f, 0.25f);
    [SerializeField] private float hpBarOffsetY = 1.5f;
    [SerializeField] private Color hpBarColor = Color.red;

    [Header("Sound")]
    [SerializeField] private AudioClip coinSound;
    [SerializeField, Range(0f, 1f)] private float coinVolume = 1f;

    [Header("Warning")]
    [SerializeField] private AudioClip warningAudio;
    [SerializeField, Range(0f, 1f)] private float warningVolume = 1f;
    [SerializeField] private int wpWarning = 7;
    [SerializeField] private float alertCooldown = 1f;
    [SerializeField, Range(0f, 1f)] private float minWarningVolume = 0.2f;

    [SerializeField] private string enemyId = "slime";   
    public string EnemyId => enemyId;
    public Transform path;
    public WaveRuntime SourceWave { get; set; }

    protected float currentHealth;
    public bool isDead;
    private int currentPointIndex = 0;
    private bool faceRight = true;

    private Transform hpRoot, hpFill;
    private float hpFullWidth;
    private static Sprite barSprite;
    private static float lastAlertTime = -999f;
    protected virtual float CurrentSpeed => speed;                   
    protected virtual float ModifyDamage(float damage) => damage;    // giáp, né...
    protected virtual void OnDamaged(float damage) { }               
    protected virtual void OnDeath() { }                          
    protected virtual void OnUpdate() { }                             

    private float Dx
    {
        get
        {
            if (path == null || currentPointIndex >= path.childCount) return 0f;
            return path.GetChild(currentPointIndex).position.x - transform.position.x;
        }
    }
    public void Heal(float amount)
    {
        if (isDead) return;
        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
        UpdateHpBar();
    }
    protected virtual void Awake()
    {
        sr = GetComponentInChildren<SpriteRenderer>();
        anim = GetComponentInChildren<Animator>();
        currentHealth = maxHealth;
        CreateHpBar();
    }

    protected virtual void Start()
    {
        transform.position = path.GetChild(0).position;
        currentPointIndex = 1;
    }

    private void Update()
    {
        if (isDead) return;
        Move();
        HandleAnimation();
        Warning();
        OnUpdate();
    }

    private void LateUpdate()
    {
        if (hpRoot == null) return;
        hpRoot.position = transform.position + Vector3.up * hpBarOffsetY;
        hpRoot.rotation = Quaternion.identity;
    }

    protected void Move()
    {
        if (isCasting) return;
        if (currentPointIndex >= path.childCount)
        {
            ReachEnd();
            return;
        }

        Transform dest = path.GetChild(currentPointIndex);
        if (Dx > 0.01f && !faceRight) Flip();
        else if (Dx < -0.01f && faceRight) Flip();

        Vector2 dir = ((Vector2)dest.position - (Vector2)transform.position).normalized;
        Barrier barrier = FindBarrierAhead(dir);
        isBlocked = barrier != null;
        if (isBlocked)
        {
            AttackBarrier(barrier);
            return;
        }

        transform.position = Vector2.MoveTowards(transform.position, dest.position, CurrentSpeed * Time.deltaTime);
        if (Vector2.Distance(transform.position, dest.position) < 0.05f)
        {
            currentPointIndex++;
            transform.position = dest.position;
        }
    }
    private Barrier FindBarrierAhead(Vector2 dir)
    {
        Vector2 p = (Vector2)transform.position + dir * barrierCheckDistance;
        foreach (Collider2D c in Physics2D.OverlapCircleAll(p, barrierCheckRadius, barrierLayer))
        {
            Barrier b = c.GetComponentInParent<Barrier>();
            if (b != null) return b;
        }
        return null;
    }
    private void AttackBarrier(Barrier barrier)
    {
        if (Time.time < nextBarrierAttack) return;
        nextBarrierAttack = Time.time + 1/barrierAttackSpeed;
        barrier.TakeDamage(BarrierDamage);
        if (!barrierHitEvent.IsNull) RuntimeManager.PlayOneShot(barrierHitEvent, transform.position);
    }
    public void TakeDamage(float damage)
    {
        if (isDead) return;
        damage = ModifyDamage(damage);
        currentHealth -= damage;
        UpdateHpBar();
        OnDamaged(damage);

        if (currentHealth <= 0) Die();
    }
    private void Die()
    {
        isDead = true;
        OnDeath();

        if (coinSound != null)
            AudioSource.PlayClipAtPoint(coinSound, transform.position, coinVolume * GameAudio.SfxVolume);
        GameManager.Instance.AddGold(goldReward);

        if (EnemyRespawn.Instance != null) EnemyRespawn.Instance.OnEnemyRemoved(SourceWave);
        Destroy(gameObject);
    }

    private void ReachEnd()
    {
        if (isDead) return;
        isDead = true;

        GameManager.Instance.LoseLife(lifeDamage);
        if (EnemyRespawn.Instance != null) EnemyRespawn.Instance.OnEnemyRemoved(SourceWave);
        Destroy(gameObject);
    }

    public float DistanceToEnd()
    {
        if (currentPointIndex >= path.childCount) return 0f;
        float d = Vector2.Distance(transform.position, path.GetChild(currentPointIndex).position);
        for (int i = currentPointIndex; i < path.childCount - 1; i++)
            d += Vector2.Distance(path.GetChild(i).position, path.GetChild(i + 1).position);
        return d;
    }

    private void Flip()
    {
        transform.Rotate(0f, 180f, 0f);
        faceRight = !faceRight;
    }

    private void HandleAnimation()
    {
        if (anim == null) return;
        bool moving = !isCasting && !isBlocked;
        float dxv = 0f, dyv = 0f;
        if (path != null && currentPointIndex < path.childCount)
        {
            Vector2 to = path.GetChild(currentPointIndex).position - transform.position;
            dxv = to.x;
            dyv = to.y;
        }
        bool horizontal = Mathf.Abs(dxv) >= Mathf.Abs(dyv);
        anim.SetBool("LR", moving && horizontal && Mathf.Abs(dxv) > 0.01f);
        anim.SetBool("Up", moving && !horizontal && dyv > 0.01f);
        anim.SetBool("Down", moving && !horizontal && dyv < -0.01f);
    }
    private void Warning()
    {
        if (warningAudio == null || path == null) return;
        if (wpWarning >= path.childCount || currentPointIndex <= wpWarning) return;
        if (Time.time - lastAlertTime < alertCooldown) return;

        float total = 0f;
        for (int i = wpWarning; i < path.childCount - 1; i++)
            total += Vector2.Distance(path.GetChild(i).position, path.GetChild(i + 1).position);
        if (total <= 0.01f) return;

        float t = 1f - Mathf.Clamp01(DistanceToEnd() / total);
        float volume = Mathf.Lerp(minWarningVolume, 1f, t) * warningVolume * GameAudio.SfxVolume;
        AudioSource.PlayClipAtPoint(warningAudio, Camera.main.transform.position, volume);
        lastAlertTime = Time.time;
    }
    private void CreateHpBar()
    {
        hpRoot = new GameObject("HpBar").transform;
        hpRoot.SetParent(transform);
        hpRoot.localScale = new Vector3(1f / Mathf.Abs(transform.lossyScale.x), 1f / Mathf.Abs(transform.lossyScale.y), 1f);
        hpFullWidth = hpBarSize.x;

        GameObject fill = new GameObject("Fill");
        fill.transform.SetParent(hpRoot, false);
        fill.transform.localPosition = new Vector3(-hpFullWidth / 2f, 0f, 0f);
        fill.transform.localScale = new Vector3(hpFullWidth, hpBarSize.y, 1f);

        SpriteRenderer fsr = fill.AddComponent<SpriteRenderer>();
        fsr.sprite = GetBarSprite();
        fsr.color = hpBarColor;
        hpFill = fill.transform;

        if (sr != null)
        {
            fsr.sortingLayerID = sr.sortingLayerID;
            fsr.sortingOrder = sr.sortingOrder + 10;
        }
    }
    private static Sprite GetBarSprite()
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

    private void UpdateHpBar()
    {
        if (hpFill == null) return;
        float ratio = Mathf.Clamp01(currentHealth / maxHealth);
        hpFill.localScale = new Vector3(hpFullWidth * ratio, hpBarSize.y, 1f);
    }
}