using UnityEngine;

public class EnemyProjectileController : MonoBehaviour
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
        
    if (collision.CompareTag("Player"))
            {
                // Chama o RespawnManager
                RespawnManager respawnManager = FindFirstObjectByType<RespawnManager>();
                if (respawnManager != null)
                {   
                    
                    ScoreManager.Instance?.setFinalScore();
                    ScoreManager.Instance?.ResetScore();
                    respawnManager.PlayerDied();
                    
                }

                // Destroi o player atual
                
            }

        // ScoreManager.Instance?.getScoreInfo();
        // Destroi o projetil
        Destroy(gameObject);
       
    }
}