using UnityEngine;

public interface IEnemyMovement
{
    void Move(Vector2 direction, float speed);
    void MoveTo(Vector2 targetPosition, float speed, float stopDistance);
    void StopMovement();
}
