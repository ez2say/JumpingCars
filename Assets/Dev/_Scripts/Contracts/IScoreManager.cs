public interface IScoreManager
{
    int CurrentScore { get; }
    int HighScore { get; }
    void UpdateScore(int currentRoadIndex);
    void ResetScore();
}