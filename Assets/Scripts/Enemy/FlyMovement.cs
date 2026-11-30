using UnityEngine;

public class FlyMovement : BaseMonoBehaviour, IEnemyMovement
{
    [Header("References")]
    [SerializeField] protected Rigidbody2D _rigidbody2D;
    [SerializeField] protected Transform _visualRoot;

    protected bool _isFacingRight = true;
    public bool IsFacingRight => _isFacingRight;

    protected override void LoadComponents()
    {
        base.LoadComponents();

        if (_rigidbody2D == null)
            _rigidbody2D = GetComponentInParent<Rigidbody2D>();

        if (_visualRoot == null && _rigidbody2D != null)
            _visualRoot = _rigidbody2D.transform;
    }

    protected override void ResetValue()
    {
        base.ResetValue();
        if (_visualRoot != null)
            _isFacingRight = _visualRoot.localScale.x >= 0f;
    }

    public virtual void Move(Vector2 direction, float speed)
    {
        if (_rigidbody2D == null)
            return;

        Vector2 normalizedDirection = direction.normalized;
        _rigidbody2D.linearVelocity = normalizedDirection * Mathf.Max(0f, speed);
        FaceMoveDirection(normalizedDirection.x);
    }

    public virtual void MoveTo(Vector2 targetPosition, float speed, float stopDistance)
    {
        if (_rigidbody2D == null)
            return;

        Vector2 offset = targetPosition - _rigidbody2D.position;
        if (offset.magnitude <= stopDistance)
        {
            StopMovement();
            return;
        }

        Move(offset, speed);
    }

    public virtual void StopMovement()
    {
        if (_rigidbody2D == null)
            return;

        _rigidbody2D.linearVelocity = Vector2.zero;
    }

    protected virtual void FaceMoveDirection(float horizontalDirection)
    {
        if (_visualRoot == null || Mathf.Approximately(horizontalDirection, 0f))
            return;

        bool shouldFaceRight = horizontalDirection > 0f;
        if (shouldFaceRight == _isFacingRight)
            return;

        _isFacingRight = shouldFaceRight;
        Vector3 localScale = _visualRoot.localScale;
        localScale.x = Mathf.Abs(localScale.x) * (_isFacingRight ? 1f : -1f);
        _visualRoot.localScale = localScale;
    }
}
