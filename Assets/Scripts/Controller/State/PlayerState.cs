public abstract class PlayerState
{
    public void Update()
    {
        CheckStateTransitions();
        RunState();
    }

    protected virtual void CheckStateTransitions() { }
    protected abstract void RunState();

    public static bool IsGrounded()
    {
        return false;
    }
}