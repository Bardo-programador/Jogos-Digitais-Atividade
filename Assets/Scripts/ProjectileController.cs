using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float speed = 20f;
    public float lifetime = 2f; // tempo de vida em segundos

    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    public void Launch(Vector2 direction)
    {
        rb.linearVelocity = direction * speed;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        
        if (collision.CompareTag("Enemy"))
        {
            // Destroi o inimigo
        EnemyController enemy = collision.GetComponent<EnemyController>();
        if (enemy != null)
        {
            enemy.Die(); // chama o método Die do inimigo
        }
        }
        else if (collision.CompareTag("Player"))
            {
                // Chama o RespawnManager
                RespawnManager respawnManager = FindFirstObjectByType<RespawnManager>();
                if (respawnManager != null)
                {   
                    respawnManager.PlayerDied();
                    
                }

                // Destroi o player atual
                
            }
            
        // Destroi o projetil
        Destroy(gameObject);
    }
}