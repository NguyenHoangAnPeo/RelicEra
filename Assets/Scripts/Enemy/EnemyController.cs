using UnityEngine;

public class EnemyController : BaseMonoBehaviour
{
    protected enum EnemyState
    {
        Patrol, //Tuan tra
        Chase   //Duoi theo
    }

    [Header("References")]
    [SerializeField] protected Transform _target;
    public Transform Target => _target;

    [SerializeField] protected MonoBehaviour _movement;
    public IEnemyMovement Movement => _enemyMovement;

    protected IEnemyMovement _enemyMovement;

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
        LoadHealth();
        LoadEnemyPatrol();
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

        float distance = Vector2.Distance(transform.position, _target.position);

        if (_state == EnemyState.Patrol && distance <= _detectionRange)
            _state = EnemyState.Chase;
        else if (_state == EnemyState.Chase && distance >= _loseTargetRange)
            _state = EnemyState.Patrol;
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

        Vector2 offset = _target.position - transform.position;
        int chaseDirection = offset.x > 0f ? 1 : -1;
        if (_enemyPatrol != null && !_enemyPatrol.HasGroundAhead(chaseDirection))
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
    }

    protected virtual void LoadHealth()
    {
        if (_health != null)
            return;

        _health = GetComponentInChildren<Health>(true);
    }

    protected virtual void LoadEnemyPatrol()
    {
        if (_enemyPatrol != null)
            return;

        _enemyPatrol = GetComponentInChildren<EnemyPatrol>();
    }
}
