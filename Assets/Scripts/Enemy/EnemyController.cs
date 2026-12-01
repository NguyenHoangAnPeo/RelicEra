
using UnityEngine;

public class EnemyController : BaseMonoBehaviour
{
    protected enum EnemyState
    {
        Patrol,
        Chase
    }

    [Header("References")]
    [SerializeField] protected Transform _target;
    public Transform Target => _target;

    [SerializeField] protected MonoBehaviour _movement;
    protected IEnemyMovement _enemyMovement;
    public IEnemyMovement Movement => _enemyMovement;

    [SerializeField] protected Health _health;
    public Health Health => _health;

    [SerializeField] protected EnemyPatrol _enemyPatrol;
    public EnemyPatrol EnemyPatrol => _enemyPatrol;

    [Header("Patrol")]
    [SerializeField, Min(0f)] protected float _patrolDistance = 2f;
    public float PatrolDistance => _patrolDistance;

    [SerializeField, Min(0f)] protected float _patrolSpeed = 1.5f;
    public float PatrolSpeed => _patrolSpeed;

    [Header("Chase")]
    [SerializeField, Min(0f)] protected float _detectionRange = 5f;
    public float DetectionRange => _detectionRange;

    [SerializeField, Min(0f)] protected float _loseTargetRange = 7f;
    public float LoseTargetRange => _loseTargetRange;

    [SerializeField, Min(0f)] protected float _chaseSpeed = 4f;
    public float ChaseSpeed => _chaseSpeed;

    [SerializeField, Min(0f)] protected float _stopDistance = 0.8f;
    public float StopDistance => _stopDistance;

    protected EnemyState _state;
    protected Vector2 _patrolOrigin;
    protected int _patrolDirection = 1;

    protected override void LoadComponents()
    {
        base.LoadComponents();

        LoadMovement();

        if (_health == null)
            _health = GetComponentInChildren<Health>(true);

        if (_enemyPatrol == null)
            _enemyPatrol = GetComponentInChildren<EnemyPatrol>(true);
    }

    protected override void Awake()
    {
        base.Awake();
        CacheMovement();
    }

    protected override void ResetValue()
    {
        base.ResetValue();

        _patrolOrigin = transform.position;
        _state = EnemyState.Patrol;
        _patrolDirection = 1;
    }

    protected virtual void Update()
    {
        if (_enemyMovement == null)
            return;

        if (_health != null && _health.IsDead)
        {
            _enemyMovement.StopMovement();
            return;
        }

        UpdateState();
    }

    protected virtual void FixedUpdate()
    {
        if (_enemyMovement == null || (_health != null && _health.IsDead))
            return;

        switch (_state)
        {
            case EnemyState.Patrol:
                Patrol();
                break;

            case EnemyState.Chase:
                ChaseTarget();
                break;
        }
    }

    protected virtual void UpdateState()
    {
        if (_target == null)
        {
            _state = EnemyState.Patrol;
            return;
        }

        switch (_state)
        {
            case EnemyState.Patrol:
                if (CanDetectTarget())
                    _state = EnemyState.Chase;
                break;

            case EnemyState.Chase:
                if (ShouldLoseTarget())
                    _state = EnemyState.Patrol;
                break;
        }
    }

    protected virtual bool CanDetectTarget()
    {
        float sqrDistance = ((Vector2)_target.position -
            (Vector2)transform.position).sqrMagnitude;

        if (sqrDistance > _detectionRange * _detectionRange)
            return false;

        return _enemyPatrol == null ||
            _enemyPatrol.IsTargetInFront(_target.position);
    }

    protected virtual bool ShouldLoseTarget()
    {
        float sqrDistance = ((Vector2)_target.position -
            (Vector2)transform.position).sqrMagnitude;

        return sqrDistance >= _loseTargetRange * _loseTargetRange;
    }

    protected virtual void Patrol()
    {
        if (_enemyPatrol != null)
        {
            _enemyPatrol.Patrol(_patrolSpeed);
            return;
        }

        float leftBound = _patrolOrigin.x - _patrolDistance;
        float rightBound = _patrolOrigin.x + _patrolDistance;

        if (_patrolDirection > 0 && transform.position.x >= rightBound)
            _patrolDirection = -1;
        else if (_patrolDirection < 0 && transform.position.x <= leftBound)
            _patrolDirection = 1;

        _enemyMovement.Move(Vector2.right * _patrolDirection, _patrolSpeed);
    }

    protected virtual void ChaseTarget()
    {
        if (_target == null)
        {
            _enemyMovement.StopMovement();
            return;
        }

        int chaseDirection = _target.position.x > transform.position.x ? 1 : -1;

        if (_enemyPatrol != null &&
            !_enemyPatrol.HasGroundAhead(chaseDirection))
        {
            _enemyMovement.StopMovement();
            return;
        }

        _enemyMovement.MoveTo(_target.position, _chaseSpeed, _stopDistance);
    }

    protected virtual void LoadMovement()
    {
        if (_movement != null)
            return;

        MonoBehaviour[] components = GetComponentsInChildren<MonoBehaviour>(true);

        foreach (MonoBehaviour component in components)
        {
            if (component is IEnemyMovement)
            {
                _movement = component;
                return;
            }
        }
    }

    protected virtual void CacheMovement()
    {
        _enemyMovement = _movement as IEnemyMovement;

        if (_enemyMovement == null)
            Debug.LogError("EnemyController: Movement does not implement IEnemyMovement.", this);
    }
}
