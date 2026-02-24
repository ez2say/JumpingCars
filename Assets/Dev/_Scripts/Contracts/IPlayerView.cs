using UnityEngine;

public interface IPlayerView : IMovable, IJumpable
{

    Transform transform { get; }
    GameObject gameObject { get; }
    void Initialize(IRoad startRoad);
    void CheckGround();
    IRoad GetCurrentRoad();
}