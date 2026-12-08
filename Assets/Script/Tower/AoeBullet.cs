using System.Collections.Generic;
using UnityEngine;

public class AoeBullet : MonoBehaviour
{
    [SerializeField] private float speed = 8f;
    [SerializeField] private float lifeTime = 3f;
    [SerializeField] private float damage = 30f;
    [SerializeField] private float explosionRadius = 2f;   
    [SerializeField] private LayerMask enemyLayer; 


    [Header("Explosion Effect")]
    [SerializeField] private GameObject explosionEffect;  

    private bool exploded = false;

    void Start()
    {
        GetComponent<Rigidbody2D>().linearVelocity = transform.up * speed;
        // Invoke(nameof(ExplodeAt), lifeTime);   
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Enemy enemy = other.GetComponentInParent<Enemy>();
        if (enemy != null)
        {
            ExplodeAt(enemy.transform.position);
        }
    }

    void ExplodeAt(Vector3 explosionPosition)
    {
        if (exploded) return;   
        exploded = true;

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, explosionRadius, enemyLayer);
        HashSet<Enemy> damaged = new HashSet<Enemy>();
        foreach (Collider2D hit in hits)
        {
            Enemy enemy = hit.GetComponentInParent<Enemy>();
            if (enemy != null && damaged.Add(enemy)) enemy.TakeDamage(damage);
        }

        if (explosionEffect != null)
        { 
            GameObject explosion = Instantiate(explosionEffect, explosionPosition, Quaternion.identity);
            Destroy(explosion, 2f);
        }   

        Destroy(gameObject);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}