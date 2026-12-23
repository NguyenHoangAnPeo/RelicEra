public interface IState
{
    void Enter();
    void Update();
    void Exit();
}

public interface IPhysicsState : IState
{
    void FixedUpdate();
}
