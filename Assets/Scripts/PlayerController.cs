using UnityEngine;
using UnityEngine.InputSystem;


[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    // public PlayerProperties properties;

    [Header("Movimento")]
    public float acceleration = 5f;
    public float maxSpeed = 10f;
    public float rotationSpeed = 10f;
    public float drag = 0.1f;

    private Rigidbody2D rb;

    private Vector2 moveInput;   // W/S
    private float rotationInput; // A/D


    [Header("Projetil")]
    public GameObject projectilePrefab;
    public Transform shootPoint; // lugar de onde o tiro sai 
    private float nextFireTime = 0f;
    private float fireCooldown = 1f;

    void Awake()
    {   
        
        rb = GetComponent<Rigidbody2D>();

    }

    void FixedUpdate()
    {
        Move();
        Rotate();
        ApplyDrag();
    }

    // -----------------------------
    void Move()
    {
        Vector2 force = transform.up * moveInput.y * acceleration; // só eixo vertical importa
        rb.linearVelocity += force * Time.fixedDeltaTime;

        // Limita velocidade
        if (rb.linearVelocity.magnitude > maxSpeed)
        {
            rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
        }
    }

    void Rotate()
    {
        float rotationAmount = rotationInput * rotationSpeed * Time.fixedDeltaTime;
        transform.Rotate(0, 0, rotationAmount);
    }


    void ApplyDrag()
    {
        rb.linearVelocity *= (1 - drag * Time.fixedDeltaTime);
    }

        
    public void OnMove(InputAction.CallbackContext context)
            {
                moveInput = context.ReadValue<Vector2>();
            }

    public void OnRotate(InputAction.CallbackContext context)
        {
            rotationInput = context.ReadValue<float>();
        }

    public void OnShoot(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            // Verifica se já passou o tempo de recarga
            if (Time.time < nextFireTime)
                return;

            Debug.Log("Pew Pew!");
            if (projectilePrefab == null || shootPoint == null) return;
            Quaternion rotation = shootPoint.rotation * Quaternion.Euler(0, 0, 90f);

            GameObject projectile = Instantiate(projectilePrefab, shootPoint.position, rotation);
            PlayerProjectileController p = projectile.GetComponent<PlayerProjectileController>();
            

            p.Launch(shootPoint.up);  // direção baseada na frente do player
            nextFireTime = Time.time + fireCooldown;
        }
    }

}