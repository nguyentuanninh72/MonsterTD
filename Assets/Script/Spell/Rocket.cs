using UnityEngine;
using FMODUnity;
public class Rocket : MonoBehaviour
{
    [Header("Âm thanh (FMOD)")]
    [SerializeField] private EventReference explosionEvent;

    [SerializeField] private float speed = 12f;
    [SerializeField] private LayerMask enemyLayer;          
    [SerializeField] private GameObject explosionEffect;     // tùy chọn

    private Vector2 landing;
    private float radius, damage;
    private bool ready;
    public void Init(Vector2 landingPoint, float explosionRadius, float explosionDamage)
    {
        landing = landingPoint;
        radius = explosionRadius;
        damage = explosionDamage;
        ready = true;
    }
    void Update()
    {
        if (!ready) return;
        transform.position = Vector2.MoveTowards(transform.position, landing, speed * Time.deltaTime);
        if (Vector2.Distance(transform.position, landing) < 0.05f) Explode();
    }

    void Explode()
    {
        ready = false;
        foreach (Collider2D hit in Physics2D.OverlapCircleAll(landing, radius, enemyLayer))
        {
            Enemy e = hit.GetComponentInParent<Enemy>();
            if (e != null) e.TakeDamage(damage);
        }
        if (!explosionEvent.IsNull) RuntimeManager.PlayOneShot(explosionEvent, landing);
        if (explosionEffect != null) Instantiate(explosionEffect, landing, Quaternion.identity);
        Destroy(gameObject);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}