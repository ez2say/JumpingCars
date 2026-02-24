public struct PlayerCollisionEvent
{
    public CarView Car;
}

public struct PlayerJumpEvent
{
    public float JumpHeight;
}

public struct CarSpawnEvent
{
    public IRoad Road;
    public CarView Car;
}