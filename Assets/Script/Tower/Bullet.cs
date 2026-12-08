using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float speed = 10f;
    [SerializeField] private float lifetime = 3f;
    [SerializeField] private float dmg = 10f;

    private bool isDamage = false;
    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        rb.linearVelocity = transform.up * speed;
        Destroy(gameObject, lifetime);
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isDamage) return;
        Enemy enemy = other.GetComponent<Enemy>();
        if (other.gameObject.layer == LayerMask.NameToLayer("Enemy"))
        {
            isDamage = true;
            enemy.TakeDamage(dmg);
            Destroy(gameObject);
        }
        
    }
}
