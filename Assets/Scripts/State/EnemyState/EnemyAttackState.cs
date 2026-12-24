public class EnemyAttackState : IPhysicsState
{
    private readonly EnemyController _enemy;
    private float _remaining;

    public EnemyAttackState(EnemyController enemy)
    {
        _enemy = enemy;
    }

    public void Enter()
    {
        _remaining = 0f;
        _enemy.Movement?.StopMovement();
    }

    public void Update()
    {
        if (_remaining > 0f)
        {
            _remaining -= UnityEngine.Time.deltaTime;
            if (_remaining <= 0f)
                _enemy.StateMachine.ChangeState(_enemy.RecoveryState);
            return;
        }

        if (_enemy.EnemyChase.ShouldLoseTarget())
        {
            _enemy.StateMachine.ChangeState(_enemy.PatrolState);
            return;
        }

        if (!_enemy.IsTargetInAttackRange())
        {
            _enemy.StateMachine.ChangeState(_enemy.ChaseState);
            return;
        }

        if (_enemy.TryBeginAttack(out _remaining) && _remaining <= 0f)
            _enemy.StateMachine.ChangeState(_enemy.RecoveryState);
    }

    public void Exit() { }

    public void FixedUpdate() => _enemy.Movement?.StopMovement();
}
