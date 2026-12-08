using FMODUnity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShootTower : Tower
{
    [Header("Tấn công")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private LayerMask enemyLayer;
    [SerializeField] private float range = 10f;
    [SerializeField] private float attackSpeed = 1f;

    private Coroutine effectRoutine;
    [Header("Hiệu ứng khi bắn")]
    [SerializeField] private GameObject fireEffect;          
    [SerializeField] private float effectDuration = 0.08f;

    [Header("Âm thanh (FMOD)")]
    [SerializeField] private EventReference shootEvent;    
    [SerializeField] private EventReference reloadEvent;   
    [SerializeField] private float reloadDelay = 0.1f;     

    [Header("Âm thanh phát hiện (FMOD)")]
    [SerializeField] private EventReference detectEvent;                 
    [SerializeField, Range(0f, 1f)] private float detectChance = 0.4f;   
    [SerializeField] private float detectCooldown = 2f;                  
    private HashSet<Enemy> inRange = new HashSet<Enemy>();
    private static float nextDetectSound;

    private float nextAttack;

    protected override float RangeToShow => range;
    protected override void Tick()
    {
        CheckDetect();
        if (Time.time < nextAttack) return;
        Transform target = ChooseTarget();
        if (target == null) return;
        Fire(target);
        nextAttack = Time.time + 1f / attackSpeed;
        if (!reloadEvent.IsNull)
            StartCoroutine(PlayReload());
    }
    protected virtual Transform ChooseTarget()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, range, enemyLayer);
        Transform best = null;
        float minDistToEnd = Mathf.Infinity;

        foreach (Collider2D col in hits)
        {
            Enemy enemy = col.GetComponentInParent<Enemy>();
            if (enemy == null) continue;

            float d = enemy.DistanceToEnd();
            if (d < minDistToEnd)
            {
                minDistToEnd = d;
                best = enemy.transform;
            }
        }
        return best;
    }
    protected virtual void Fire(Transform target)
    {
        Vector2 dir = target.position - transform.position;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg -90f;
        Quaternion rot = Quaternion.Euler(0, 0, angle);

        transform.rotation = rot;
        Instantiate(bulletPrefab, firePoint.position, rot);
        ShowFireEffect();
        if (!shootEvent.IsNull) RuntimeManager.PlayOneShot(shootEvent, transform.position);
    }
    IEnumerator PlayReload()
    {
        yield return new WaitForSeconds(reloadDelay);
        if (this != null && enabled) RuntimeManager.PlayOneShot(reloadEvent, transform.position);
    }
    void ShowFireEffect()
    {
        if (fireEffect == null) return;
        if (effectRoutine != null) StopCoroutine(effectRoutine);
        effectRoutine = StartCoroutine(EffectRoutine());
    }
    IEnumerator EffectRoutine()
    {
        fireEffect.SetActive(true);
        yield return new WaitForSeconds(effectDuration);
        fireEffect.SetActive(false);
        effectRoutine = null;
    }
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.white;
        Gizmos.DrawWireSphere(transform.position, range);
    }
    void CheckDetect()
    {
        if (detectEvent.IsNull) return;
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, range, enemyLayer);
        HashSet<Enemy> now = new HashSet<Enemy>();
        bool someoneNew = false;

        foreach (Collider2D col in hits)
        {
            Enemy e = col.GetComponentInParent<Enemy>();
            if (e == null) continue;
            now.Add(e);
            if (!inRange.Contains(e)) someoneNew = true;   // enemy này vừa vào tầm
        }
        inRange = now;   
        if (someoneNew && Time.time >= nextDetectSound && Random.value < detectChance)
        {
            RuntimeManager.PlayOneShot(detectEvent, transform.position);
            nextDetectSound = Time.time + detectCooldown;
        }
    }
}