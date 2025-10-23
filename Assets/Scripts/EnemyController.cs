using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyController : MonoBehaviour
{
    [Header("Configuração")]
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float rotationSpeed = 200f;

    private Transform target;      // referência ao Player
    private Rigidbody2D rb;


    [Header("Projetil")]
    public GameObject projectilePrefab;
    public Transform shootPoint;       // ponto de onde o inimigo dispara (ex: frente da cabeça)
    public float projectileSpeed = 10f;
    public float fireCooldown = 2f;   // tempo entre tiros em segundos
    public float shootingAngleThreshold = 5f; // ângulo máximo para considerar alinhado (em graus)
    public float shootingDistance = 40f;  // só atira dentro dessa distância
    private float nextFireTime = 0f;
    
    [Header("Recompensa")]
    [SerializeField] private int points = 0;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

    }

    void FixedUpdate()
    {

        if (target == null) return;  


        // Direção do inimigo → player
        Vector2 direction = (target.position - transform.position).normalized;

        // Calcula o ângulo desejado em radianos → graus
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;

        // Rotação suave
        float currentAngle = Mathf.LerpAngle(rb.rotation, angle, rotationSpeed * Time.fixedDeltaTime / 360f);
        rb.rotation = currentAngle;

        // Movimento para frente na direção da "frente" da nave (transform.up)
        rb.linearVelocity = transform.up * moveSpeed;


        Shoot();
    }


    void Shoot()
    {
        
    if (projectilePrefab == null || shootPoint == null || target == null) return;

    // Checa cooldown
    if (Time.time < nextFireTime) return;
    
    // Checa distância
    float distanceToPlayer = Vector2.Distance(transform.position, target.position);
    // Debug.Log(distanceToPlayer);
    if (distanceToPlayer > shootingDistance) return;
    
    // Checa alinhamento da cabeça
    Vector2 directionToPlayer = (target.position - shootPoint.position).normalized;
    Vector2 headForward = shootPoint.up; // direção que a cabeça aponta

    float angle = Vector2.Angle(headForward, directionToPlayer);
    // Debug.Log($"Angle to player: {angle}, Threshold: {shootingAngleThreshold}");
    if (angle > shootingAngleThreshold) return; // não está alinhado
    // Instancia projétil
    Quaternion rotation = shootPoint.rotation * Quaternion.Euler(0, 0, 90f);

    GameObject projectile = Instantiate(projectilePrefab, shootPoint.position, rotation);
    EnemyProjectileController p = projectile.GetComponent<EnemyProjectileController>();
            

    p.Launch(shootPoint.up);  // direção baseada na frente do player


       // Atualiza cooldown
    nextFireTime = Time.time + fireCooldown;
    Debug.Log("Inimigo Disparou");
    }

    public void Die()
{
    EnemyManager manager = FindFirstObjectByType<EnemyManager>();
     if (manager != null)
    {
        manager.OnEnemyKilled(gameObject);
    }
    else
    {
        Destroy(gameObject);
    }
    }

    public void SetTarget(Transform new_target){
        target = new_target;
    }

    public int getEnemyPoints(){
        return points;
    }
}