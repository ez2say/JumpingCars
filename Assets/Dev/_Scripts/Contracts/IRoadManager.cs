public interface IRoadManager
{
    void ResetRoads();
    void Initialize();
    void UpdateRoads(float playerHeight);
    IRoad GetRoadAtHeight(float height);
    IRoad GetRoadByIndex(int index);
    float CurrentTopRoadHeight { get; }
}