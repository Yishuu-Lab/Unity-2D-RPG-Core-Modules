using System.Collections;
using UnityEngine;

/// <summary>
/// Player core controller (integrates input, movement, dash, facing direction, and animation logic)
/// </summary>
public class PlayerController : Singleton<PlayerController>
{
    public bool FacingLeft { get { return facingLeft; } }
   
    [Header("Config")]
    [SerializeField] private float moveSpeed = 1f;
    [SerializeField] private float dashSpeedMultiplier = 4f;
    [SerializeField] private float dashDuration = 0.2f;
    [SerializeField] private float dashCooldown = 0.25f;

    [Header("VFX & Visual")]
    [SerializeField] private Animator myAnimator;
    [SerializeField] private SpriteRenderer mySpriteRender;
    [SerializeField] private TrailRenderer myTrailRenderer;
 

    private PlayerControls playerControls;
    private Vector2 movement;
    private Rigidbody2D rb;

   
  

    private float startingMoveSpeed;
    private bool facingLeft = false;
    private bool isDashing = false;
    private int animIsMovingHash;

    

    #region Lifecycle Methods
    protected override void Awake()
    {
        base.Awake();

        playerControls = new PlayerControls();

        rb = GetComponent<Rigidbody2D>();

        ValidateComponents();

        CacheAnimationHashes();
    }

    private void Start()
    {
        playerControls.PlayerCombat.Dash.performed += _ => Dash();

        startingMoveSpeed = moveSpeed;

    }

    private void OnEnable()
    {
        playerControls?.Enable();
    }

    private void OnDisable()
    {
        playerControls?.Disable();
    }

    private void Update()
    {
        PlayerInput();
    }

    private void FixedUpdate()
    {
        AdjustPlayerFacingDirection();
        Move();
    }
    #endregion


    // {
    //     return weaponCollider;
    // }


    private void PlayerInput()
    {
        if (playerControls == null) return;

        movement = playerControls.PlayerMovement.Move.ReadValue<Vector2>();

        movement = movement.normalized;

        UpdateAnimationParams();
    }


    private void Move()
    {
        Vector2 targetPosition = rb.position + movement * (moveSpeed * Time.fixedDeltaTime);
        rb.MovePosition(targetPosition);
    }


    private void AdjustPlayerFacingDirection()
    {
        if (Camera.main == null || mySpriteRender == null) return;

        Vector3 mouseScreenPos = Input.mousePosition;
        Vector3 playerScreenPos = Camera.main.WorldToScreenPoint(transform.position);

        if (mouseScreenPos.x < playerScreenPos.x)
        {
            mySpriteRender.flipX = true;
            facingLeft = true;
        }
        else
        {
            mySpriteRender.flipX = false;
            facingLeft = false;
        }
    }


    private void Dash()
    {
        if (isDashing) return;
       
        isDashing = true;
        moveSpeed *= dashSpeedMultiplier;
        myTrailRenderer.emitting = true;
        StartCoroutine(EndDashRoutine());
    }


    private void ValidateComponents()
    {
        if (rb == null) Debug.LogError($"[{nameof(PlayerController)}] Rigidbody2D component not found!", this);
        if (myAnimator == null) Debug.LogError($"[{nameof(PlayerController)}] Animator component not found!", this);
        if (mySpriteRender == null) Debug.LogError($"[{nameof(PlayerController)}] SpriteRenderer component not found!", this);
        if (myTrailRenderer == null) Debug.LogWarning($"[{nameof(PlayerController)}] TrailRenderer component not assigned, dash trail effect will be disabled!", this);
    }


    private void CacheAnimationHashes()
    {
        animIsMovingHash = Animator.StringToHash("IsMoving");
    }

 
    private void UpdateAnimationParams()
    {
        if (myAnimator == null) return;
        bool isMoving = movement.magnitude > 0.01f;
        myAnimator.SetBool(animIsMovingHash, isMoving);
    }


    private IEnumerator EndDashRoutine()
    {
        yield return new WaitForSeconds(dashDuration);

        moveSpeed = startingMoveSpeed;
      
        if (myTrailRenderer != null)
        {
            myTrailRenderer.emitting = false;
        }

        yield return new WaitForSeconds(dashCooldown);

        isDashing = false;
    }
}