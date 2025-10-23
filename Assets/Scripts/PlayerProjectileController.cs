using UnityEngine;

public class PlayerProjectileController : MonoBehaviour
{
    public float speed = 20f;
    public float lifetime = 2f; // tempo de vida em segundos

    private bool hitEnemy = false;

    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        Destroy(gameObject, lifetime);

    }   

    void OnDestroy()
    {   

        if (!hitEnemy){
        // Debug.Log("Errou");

        ScoreManager.Instance?.ResetCombo();
    }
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
            hitEnemy = true;
            enemy.Die(); // chama o método Die do inimigo
            ScoreManager.Instance?.AddPoints(enemy.getEnemyPoints());

        }
        }
        else if (collision.CompareTag("Projectile"))
            {
                hitEnemy = true;
                // Destroi o player atual
                
            }

        // ScoreManager.Instance?.getScoreInfo();
        // Destroi o projetil
        Destroy(gameObject);
       
    }
}