public class EnemyRecoveryState : IPhysicsState
{
    private readonly EnemyController _enemy;
    private float _remaining;

    public EnemyRecoveryState(EnemyController enemy)
    {
        _enemy = enemy;
    }

    public void Enter() => _remaining = _enemy.RecoveryDuration;

    public void Update()
    {
        _remaining -= UnityEngine.Time.deltaTime;
        if (_remaining > 0f) return;

        if (_enemy.EnemyChase.ShouldLoseTarget())
            _enemy.StateMachine.ChangeState(_enemy.PatrolState);
        else if (_enemy.IsTargetInAttackRange())
            _enemy.StateMachine.ChangeState(_enemy.AttackState);
        else
            _enemy.StateMachine.ChangeState(_enemy.ChaseState);
    }

    public void Exit() { }

    public void FixedUpdate() => _enemy.Movement?.StopMovement();
}
