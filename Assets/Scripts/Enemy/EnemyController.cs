using UnityEngine;

public class EnemyController : BaseMonoBehaviour
{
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

    [SerializeField] protected EnemyChase _enemyChase;
    public EnemyChase EnemyChase => _enemyChase;

    [SerializeField] protected AttackController _attackController;
    public AttackController AttackController => _attackController;

    protected readonly StateMachine _stateMachine = new StateMachine();
    public StateMachine StateMachine => _stateMachine;
    private EnemyPatrolState _patrolState;
    private EnemyChaseState _chaseState;
    private EnemyAttackState _attackState;
    private EnemyRecoveryState _recoveryState;
    public EnemyPatrolState PatrolState => _patrolState;
    public EnemyChaseState ChaseState => _chaseState;
    public EnemyAttackState AttackState => _attackState;
    public EnemyRecoveryState RecoveryState => _recoveryState;

    [Header("Chase")]
    [SerializeField, Min(0f)] protected float _detectionRange = 5f;
    public float DetectionRange => _detectionRange;
    [Header("Attack")]
    [SerializeField, Min(0f)] protected float _attackRange = 1f;
    public float AttackRange => _attackRange;
    [SerializeField, Range(1f, 2f)] protected float _attackRecoveryDuration = 1.5f;
    public float RecoveryDuration => _attackRecoveryDuration;

    protected override void LoadComponents()
    {
        base.LoadComponents();
        LoadMovement();
        if (_health == null)
            _health = GetComponentInChildren<Health>(true);
        if (_enemyPatrol == null)
            _enemyPatrol = GetComponentInChildren<EnemyPatrol>(true);
        if (_enemyChase == null)
            _enemyChase = GetComponentInChildren<EnemyChase>(true);
        if (_attackController == null)
            _attackController = GetComponentInChildren<AttackController>(true);
    }

    protected override void Awake()
    {
        base.Awake();
        CacheMovement();
        if (_enemyChase == null)
            _enemyChase = gameObject.AddComponent<EnemyChase>();
        _patrolState = new EnemyPatrolState(this, () => _stateMachine.ChangeState(_chaseState));
        _chaseState = new EnemyChaseState(this);
        _attackState = new EnemyAttackState(this);
        _recoveryState = new EnemyRecoveryState(this);
        _stateMachine.ChangeState(_patrolState);
    }

    protected virtual void Update()
    {
        if (_enemyMovement == null) return;
        if (_health != null && _health.IsDead)
        {
            _enemyMovement.StopMovement();
            return;
        }
        _stateMachine.Update();
    }

    protected virtual void FixedUpdate()
    {
        if (_enemyMovement == null || (_health != null && _health.IsDead))
            return;
        _stateMachine.FixedUpdate();
    }

    public bool TryBeginAttack(out float duration)
    {
        duration = 0f;
        if (_attackController == null || !_attackController.TryAttack())
            return false;

        WeaponController weapon = _attackController.CurrentWeapon;
        duration = weapon != null && weapon.WeaponData != null
            ? weapon.WeaponData.AttackDuration
            : 0f;
        return true;
    }

    public virtual bool CanDetectTarget()
    {
        if (_target == null) return false;
        float sqrDistance = ((Vector2)_target.position - (Vector2)transform.position).sqrMagnitude;
        if (sqrDistance > _detectionRange * _detectionRange) return false;
        return _enemyPatrol == null || _enemyPatrol.IsTargetInFront(_target.position);
    }

    public virtual bool IsTargetInAttackRange()
    {
        if (_target == null) return false;
        float sqrDistance = ((Vector2)_target.position - (Vector2)transform.position).sqrMagnitude;
        return sqrDistance <= _attackRange * _attackRange;
    }

    protected virtual void LoadMovement()
    {
        if (_movement != null) return;
        foreach (MonoBehaviour component in GetComponentsInChildren<MonoBehaviour>(true))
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
