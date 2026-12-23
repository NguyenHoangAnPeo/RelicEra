public class StateMachine
{
    public IState CurrentState { get; private set; }

    public void ChangeState(IState newState)
    {
        if (CurrentState == newState) return;

        CurrentState?.Exit();

        CurrentState = newState;

        CurrentState?.Enter();

        UnityEngine.Debug.Log("Changed State: "+newState);
    }

    public void Update()
    {
        CurrentState?.Update();
    }

    public void FixedUpdate()
    {
        if (CurrentState is IPhysicsState physicsState)
            physicsState.FixedUpdate();
    }
}
