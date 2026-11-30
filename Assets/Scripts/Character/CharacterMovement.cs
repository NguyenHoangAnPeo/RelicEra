using UnityEngine;

public class CharacterMovement : BaseMonoBehaviour, IMovementMotor, IJumpMovement, IEnemyMovement
{
    [Header("References")]
    [SerializeField] protected Rigidbody2D _rigidbody2D;
    public Rigidbody2D Rigidbody2D => _rigidbody2D;

    [SerializeField] protected Transform _player;
    public Transform Player => _player;

    [SerializeField] protected Collider2D _collider2D;
    public Collider2D Collider2D => _collider2D;


    [Header("Movement")]
    [SerializeField] protected float _moveSpeed = 6f;
    public float MoveSpeed => _moveSpeed;

    [SerializeField] protected float _jumpForce = 12f;
    public float JumpForce => _jumpForce;

    [SerializeField] protected float _coyoteTime = 0.1f;

    protected float _coyoteCounter;


    [Header("Ground Check")]
    [SerializeField] protected Transform _groundCheckPoint;
    [SerializeField] protected Vector2 _groundCheckSize = new Vector2(0.8f, 0.12f);
    [SerializeField] protected LayerMask _groundLayer;


    protected bool _isFacingRight = true;
    public bool IsFacingRight => _isFacingRight;

    public Vector2 Velocity =>
        this._rigidbody2D == null
            ? Vector2.zero
            : this._rigidbody2D.linearVelocity;


    protected bool _isGrounded;
    public bool IsGrounded => _isGrounded;

    public bool CanJump => this._coyoteCounter > 0f;


    protected override void LoadComponents()
    {
        base.LoadComponents();

        this.LoadRigibody();
        this.LoadCharacter();
        this.LoadColider();
    }


    protected virtual void FixedUpdate()
    {
        this.UpdateGrounded();
    }


    public virtual void Move(Vector2 direction)
    {
        this.Move(direction, this._moveSpeed);
    }


    public virtual void Move(Vector2 direction, float speed)
    {
        if (this._rigidbody2D == null) return;

        float horizontalDirection = 0f;

        if (direction.x > 0f)
        {
            horizontalDirection = 1f;
        }
        else if (direction.x < 0f)
        {
            horizontalDirection = -1f;
        }

        float horizontalVelocity = horizontalDirection * Mathf.Max(0f, speed);

        this._rigidbody2D.linearVelocity = new Vector2(
            horizontalVelocity,
            this._rigidbody2D.linearVelocity.y
        );

        this.FaceMoveDirection(horizontalDirection);
    }


    public virtual void MoveTo(Vector2 targetPosition, float speed, float stopDistance)
    {
        float currentX = this._rigidbody2D == null
            ? this.transform.position.x
            : this._rigidbody2D.position.x;
        float horizontalDistance = targetPosition.x - currentX;

        if (Mathf.Abs(horizontalDistance) <= stopDistance)
        {
            this.StopHorizontal();
            return;
        }

        this.Move(Vector2.right * Mathf.Sign(horizontalDistance), speed);
    }


    public virtual void StopMovement()
    {
        this.StopHorizontal();
    }


    public virtual void Jump()
    {
        if (!this.CanJump || this._rigidbody2D == null) return;

        this._coyoteCounter = 0f;

        this._rigidbody2D.linearVelocity = new Vector2(
            this._rigidbody2D.linearVelocity.x,
            this._jumpForce
        );
    }


    protected virtual void UpdateGrounded()
    {
        Vector2 checkPosition = this._groundCheckPoint == null
            ? this.transform.position
            : this._groundCheckPoint.position;

        this._isGrounded = Physics2D.OverlapBox(
            checkPosition,
            this._groundCheckSize,
            0f,
            this._groundLayer
        ) != null;

        if (this._isGrounded)
        {
            this._coyoteCounter = this._coyoteTime;
        }
        else
        {
            this._coyoteCounter -= Time.fixedDeltaTime;
        }
    }


    protected virtual void FaceMoveDirection(float horizontalDirection)
    {
        if (this._player == null) return;
        if (Mathf.Approximately(horizontalDirection, 0f)) return;

        bool shouldFaceRight = horizontalDirection > 0f;

        if (shouldFaceRight == this._isFacingRight) return;

        this._isFacingRight = shouldFaceRight;

        Vector3 localScale = this._player.localScale;

        localScale.x = Mathf.Abs(localScale.x) *
                       (this._isFacingRight ? 1f : -1f);

        this._player.localScale = localScale;
    }


    public virtual void StopHorizontal()
    {
        if (this._rigidbody2D == null) return;

        this._rigidbody2D.linearVelocity = new Vector2(
            0f,
            this._rigidbody2D.linearVelocity.y
        );
    }


    public virtual void CutJump(float multiplier)
    {
        if (this._rigidbody2D == null) return;
        if (this._rigidbody2D.linearVelocity.y <= 0f) return;

        float clampedMultiplier = Mathf.Clamp01(multiplier);

        this._rigidbody2D.linearVelocity = new Vector2(
            this._rigidbody2D.linearVelocity.x,
            this._rigidbody2D.linearVelocity.y * clampedMultiplier
        );
    }


    protected virtual void LoadRigibody()
    {
        if (this._rigidbody2D != null) return;

        this._rigidbody2D =
            transform.GetComponentInParent<Rigidbody2D>();
    }


    protected virtual void LoadCharacter()
    {
        if (_player != null || _rigidbody2D == null)
            return;

        _player = _rigidbody2D.transform;
    }


    protected virtual void LoadColider()
    {
        if (this._collider2D != null) return;

        this._collider2D =
            transform.GetComponentInParent<Collider2D>();
    }


    protected virtual void OnDrawGizmosSelected()
    {
        Vector2 checkPosition = this._groundCheckPoint == null
            ? this.transform.position
            : this._groundCheckPoint.position;

        Gizmos.color = Color.yellow;

        Gizmos.DrawWireCube(
            checkPosition,
            this._groundCheckSize
        );
    }
}
