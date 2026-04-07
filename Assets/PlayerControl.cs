using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class PlayerControl : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private LayerMask groundLayer; // asignar la capa del suelo en el Inspector
    [SerializeField] private Animator animator; // Animator con parámetro "speed"

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private float moveInput;
    private bool facingRight = true; // asumir que el sprite apunta a la derecha por defecto

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }

        // Mejora la detección de colisiones a alta velocidad
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        // Evita que el jugador rote por colisiones
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
    }

    void Update()
    {
        // Leer entrada en Update
        moveInput = Input.GetAxisRaw("Horizontal"); // -1, 0, 1
    }

    void FixedUpdate()
    {
        // Aplicar velocidad en FixedUpdate usando la propiedad correcta
        rb.linearVelocity = new Vector2(moveInput * speed, rb.linearVelocity.y);

        // Actualizar animador con la velocidad horizontal absoluta
        if (animator != null)
        {
            animator.SetFloat("speed", Mathf.Abs(rb.linearVelocity.x));
        }

        // Gestionar flip según la dirección de movimiento
        HandleFlip();
    }

    private void HandleFlip()
    {
        if (moveInput > 0 && !facingRight)
        {
            Flip();
        }
        else if (moveInput < 0 && facingRight)
        {
            Flip();
        }
    }

    private void Flip()
    {
        facingRight = !facingRight;

        if (spriteRenderer != null)
        {
            // Usar flipX para voltear el sprite (recomendado)
            spriteRenderer.flipX = !facingRight;
        }
        else
        {
            // Fallback: invertir la escala local en X
            Vector3 s = transform.localScale;
            s.x *= -1f;
            transform.localScale = s;
        }
    }
}