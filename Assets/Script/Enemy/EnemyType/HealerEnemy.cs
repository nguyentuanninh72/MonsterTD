using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealerEnemy : Enemy
{
    [Header("Heal")]
    [SerializeField] private float healRange = 4f;
    [SerializeField] private int maxTargets = 3;
    [SerializeField, Range(0f, 1f)] private float healAmount = 50;  
    [SerializeField] private float cooldown = 8f;
    [SerializeField, Range(0f, 1f)] private float firstCastThreshold = 0.5f;  
    [SerializeField] private float castDuration = 1f;      
    [SerializeField] private float healAtTime = 0.5f;      
    [SerializeField] private LayerMask enemyLayer;
    [SerializeField] private string healTrigger = "Heal";

    private bool hasCastedOnce;
    private float nextHealTime;

    protected override void OnUpdate()
    {
        if (isCasting || Time.time < nextHealTime) return;

        float threshold = hasCastedOnce ? 0.999f : firstCastThreshold;
        List<Enemy> targets = FindTargets(threshold);
        if (targets.Count > 0) StartCoroutine(CastHeal());
    }

    private List<Enemy> FindTargets(float threshold)
    {
        List<Enemy> list = new List<Enemy>();
        foreach (Collider2D col in Physics2D.OverlapCircleAll(transform.position, healRange, enemyLayer))
        {
            Enemy e = col.GetComponentInParent<Enemy>();
            if (e == null || e.IsDead || list.Contains(e)) continue;
            if (e.HealthRatio < threshold) list.Add(e);
        }

        // đảm bảo bản thân được xét kể cả khi collider không nằm trong layer quét
        if (!IsDead && HealthRatio < threshold && !list.Contains(this)) list.Add(this);

        list.Sort((a, b) => a.HealthRatio.CompareTo(b.HealthRatio));
        if (list.Count > maxTargets) list.RemoveRange(maxTargets, list.Count - maxTargets);
        return list;
    }

    private IEnumerator CastHeal()
    {
        isCasting = true;
        hasCastedOnce = true;
        nextHealTime = Time.time + cooldown;   
        if (anim != null) anim.SetTrigger(healTrigger);

        yield return new WaitForSeconds(healAtTime);

        // chọn lại mục tiêu đúng lúc hồi để bỏ qua con đã chết trong lúc cast
        if (!IsDead)
        {
            foreach (Enemy e in FindTargets(0.999f))
                e.Heal(healAmount);
        }

        yield return new WaitForSeconds(Mathf.Max(0f, castDuration - healAtTime));
        isCasting = false;
    }

    protected override void OnDeath()
    {
        StopAllCoroutines();
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, healRange);
    }
}