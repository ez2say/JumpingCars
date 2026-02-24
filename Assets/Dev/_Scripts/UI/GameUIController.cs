using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;


public class GameUIController : MonoBehaviour, IGameUIController
{
    [SerializeField] private TextMeshProUGUI _scoreText;
    [SerializeField] private TextMeshProUGUI _highScoreText;
    private Button _restartButton;
    private IScoreManager _scoreManager;
    private IGameManager _gameManager;

    [Inject]
    public void Construct(IScoreManager scoreManager, IGameManager gameManager)
    {
        _scoreManager = scoreManager;
        _gameManager = gameManager;
    }

    private void Start()
    {
        _restartButton = GetComponentInChildren<Button>();

        _restartButton.onClick.AddListener(OnRestartClicked);
    }

    private void Update()
    {
        if (_scoreManager != null)
        {
            UpdateDisplay(_scoreManager.CurrentScore, _scoreManager.HighScore);
        }
    }

    public void UpdateDisplay(int score, int highScore)
    {
        _scoreText.text = $"Score: {score}";
        _highScoreText.text = $"Best: {highScore}";
    }
    private void OnRestartClicked()
    {
        _gameManager.RespawnPlayer();
    }
}