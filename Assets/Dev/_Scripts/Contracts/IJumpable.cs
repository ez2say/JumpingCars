public interface IJumpable
{
    void HandleJump(bool isPressed, bool isHeld);

    bool IsGrounded { get; }
}