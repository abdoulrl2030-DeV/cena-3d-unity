using UnityEngine;

/// <summary>
/// Gerencia a movimentação do jogador em 8 direções
/// </summary>
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float acceleration = 0.5f;
    [SerializeField] private float deceleration = 0.5f;
    [SerializeField] private bool usePixelPerfect = false;

    private Rigidbody2D rigidbody;
    private Animator animator;
    private Vector2 inputDirection = Vector2.zero;
    private Vector2 currentVelocity = Vector2.zero;
    private Vector2 lastDirection = Vector2.down;

    private Health health;
    private bool canMove = true;

    private void Awake()
    {
        rigidbody = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        health = GetComponent<Health>();

        if (rigidbody == null)
            Debug.LogError("PlayerMovement precisa de um Rigidbody2D!");
        if (animator == null)
            Debug.LogError("PlayerMovement precisa de um Animator!");
    }

    private void Start()
    {
        if (health != null)
        {
            health.OnDeath += OnDeath;
        }
    }

    private void Update()
    {
        if (!canMove || health == null || !health.IsAlive)
        {
            inputDirection = Vector2.zero;
            return;
        }

        GetInput();
        UpdateAnimation();
    }

    private void FixedUpdate()
    {
        if (!canMove || health == null || !health.IsAlive)
        {
            currentVelocity = Vector2.Lerp(currentVelocity, Vector2.zero, deceleration * Time.fixedDeltaTime);
            rigidbody.velocity = currentVelocity;
            return;
        }

        ApplyMovement();
    }

    /// <summary>
    /// Obtém o input do jogador
    /// </summary>
    private void GetInput()
    {
        inputDirection.x = Input.GetAxis("Horizontal");
        inputDirection.y = Input.GetAxis("Vertical");

        // Normaliza para evitar movimento diagonal mais rápido
        if (inputDirection.magnitude > 1f)
        {
            inputDirection = inputDirection.normalized;
        }

        // Atualiza a última direção se há movimento
        if (inputDirection != Vector2.zero)
        {
            lastDirection = inputDirection.normalized;
        }
    }

    /// <summary>
    /// Aplica o movimento físico
    /// </summary>
    private void ApplyMovement()
    {
        if (inputDirection == Vector2.zero)
        {
            // Desacelera
            currentVelocity = Vector2.Lerp(currentVelocity, Vector2.zero, deceleration * Time.fixedDeltaTime);
        }
        else
        {
            // Acelera
            currentVelocity = Vector2.Lerp(currentVelocity, inputDirection * moveSpeed, acceleration * Time.fixedDeltaTime);
        }

        if (usePixelPerfect)
        {
            currentVelocity.x = Mathf.Round(currentVelocity.x * 100f) / 100f;
            currentVelocity.y = Mathf.Round(currentVelocity.y * 100f) / 100f;
        }

        rigidbody.velocity = currentVelocity;
    }

    /// <summary>
    /// Atualiza as animações baseado na entrada
    /// </summary>
    private void UpdateAnimation()
    {
        if (animator == null)
            return;

        // Calcula a velocidade para a animação
        float speed = inputDirection.magnitude;
        animator.SetFloat(Constants.ANIM_SPEED, speed);

        // Define a direção para o blendtree
        animator.SetFloat(Constants.ANIM_DIRECTION_X, lastDirection.x);
        animator.SetFloat(Constants.ANIM_DIRECTION_Y, lastDirection.y);
    }

    /// <summary>
    /// Força uma direção específica (útil para knockback, etc)
    /// </summary>
    public void ForceDirection(Vector2 direction)
    {
        lastDirection = direction.normalized;
    }

    /// <summary>
    /// Ativa/desativa o movimento
    /// </summary>
    public void SetCanMove(bool value)
    {
        canMove = value;
        if (!canMove)
        {
            inputDirection = Vector2.zero;
            currentVelocity = Vector2.zero;
            rigidbody.velocity = Vector2.zero;
        }
    }

    /// <summary>
    /// Retorna a velocidade atual
    /// </summary>
    public Vector2 GetCurrentVelocity() => currentVelocity;

    /// <summary>
    /// Retorna a última direção
    /// </summary>
    public Vector2 GetLastDirection() => lastDirection;

    /// <summary>
    /// Callback para quando o personagem morre
    /// </summary>
    private void OnDeath()
    {
        SetCanMove(false);
    }

    private void OnDestroy()
    {
        if (health != null)
        {
            health.OnDeath -= OnDeath;
        }
    }
}
