using UnityEngine;

public class EnemyChase : BaseMonoBehaviour
{
    [SerializeField] protected EnemyController _enemyController;

    [Header("Chase")]
    [SerializeField, Min(0f)] protected float _loseTargetRange = 7f;
    [SerializeField, Min(0f)] protected float _chaseSpeed = 4f;
    [SerializeField, Min(0f)] protected float _stopDistance = 0.8f;

    public virtual bool ShouldLoseTarget()
    {
        if (_enemyController == null || _enemyController.Target == null)
            return true;

        float sqrDistance = ((Vector2)_enemyController.Target.position -
            (Vector2)_enemyController.transform.position).sqrMagnitude;
        return sqrDistance >= _loseTargetRange * _loseTargetRange;
    }

    public virtual void Chase()
    {
        if (_enemyController == null || _enemyController.Movement == null)
            return;

        IEnemyMovement movement = _enemyController.Movement;
        Transform target = _enemyController.Target;
        if (target == null)
        {
            movement.StopMovement();
            return;
        }

        int direction = target.position.x > _enemyController.transform.position.x ? 1 : -1;
        EnemyPatrol patrol = _enemyController.EnemyPatrol;
        if (patrol != null && !patrol.HasGroundAhead(direction))
        {
            movement.StopMovement();
            return;
        }

        movement.MoveTo(target.position, _chaseSpeed, _stopDistance);
    }

    protected override void LoadComponents()
    {
        base.LoadComponents();
        if (_enemyController == null)
            _enemyController = GetComponentInParent<EnemyController>(true);
    }
}
