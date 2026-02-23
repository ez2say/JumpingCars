public interface IRoad
{
    int RoadIndex { get; }
    float RoadHeight { get; }
    void SpawnCar();
    void DespawnCar();
}