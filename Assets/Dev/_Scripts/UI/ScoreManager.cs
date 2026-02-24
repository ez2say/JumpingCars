using UnityEngine;
using Zenject;

public class ScoreManager : IInitializable,IScoreManager
{
    [Inject] private IPlayerView _player;

    private int _currentScore;
    private int _highScore;
    private int _lastRoadIndex;

    public int CurrentScore => _currentScore;
    public int HighScore => _highScore;

    public void Initialize()
    {
        _highScore = PlayerPrefs.GetInt("HighScore", 0);
        _lastRoadIndex = 0;
    }

    public void UpdateScore(int currentRoadIndex)
    {
        if (currentRoadIndex > _lastRoadIndex)
        {
            _currentScore = currentRoadIndex;
            _lastRoadIndex = currentRoadIndex;

            if (_currentScore > _highScore)
            {
                _highScore = _currentScore;
                PlayerPrefs.SetInt("HighScore", _highScore);
                PlayerPrefs.Save();
            }
        }
    }

    public void ResetScore()
    {
        _currentScore = 0;
        _lastRoadIndex = 0;
    }
}
