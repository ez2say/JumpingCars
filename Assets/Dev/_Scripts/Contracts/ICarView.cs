public interface ICarView : IMovable, IPoolable
{
    void Initialize(IRoad road, bool moveRight);
    IRoad GetCurrentRoad();
}