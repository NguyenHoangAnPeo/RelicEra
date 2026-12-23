using System;

public class EnemyPatrolState : IPhysicsState
{
    private readonly EnemyController _enemy;
    private readonly Action _onTargetDetected;

    public EnemyPatrolState(EnemyController enemy, Action onTargetDetected)
    {
        _enemy = enemy;
        _onTargetDetected = onTargetDetected;
    }

    public void Enter()
    {
    }

    public void Update()
    {
        if (_enemy.CanDetectTarget())
            _onTargetDetected?.Invoke();
    }

    public void FixedUpdate()
    {
        _enemy.Patrol();
    }

    public void Exit()
    {
    }
}
