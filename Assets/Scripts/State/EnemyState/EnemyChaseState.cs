public class EnemyChaseState : IPhysicsState
{
    private readonly EnemyController _enemy;

    public EnemyChaseState(EnemyController enemy)
    {
        _enemy = enemy;
    }

    public void Enter() { }

    public void Update()
    {
        if (_enemy.EnemyChase.ShouldLoseTarget())
        {
            _enemy.StateMachine.ChangeState(_enemy.PatrolState);
            return;
        }

        if (_enemy.IsTargetInAttackRange())
            _enemy.StateMachine.ChangeState(_enemy.AttackState);
    }

    public void FixedUpdate() => _enemy.EnemyChase.Chase();

    public void Exit() { }
}
