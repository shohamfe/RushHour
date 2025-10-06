using TMPro;
using UnityEngine;

public class InGameUIController : Singleton<InGameUIController>
{
    [Header("UI Text Fields")] [SerializeField]
    private TextMeshProUGUI _levelText;

    [SerializeField] private TextMeshProUGUI _timerText;
    [SerializeField] private TextMeshProUGUI _movesText;

    // --- Button Click Handlers ---
    // restart level
    public void OnRestartButtonPressed()
    {
        if (LevelManager.Instance != null) LevelManager.Instance.RestartLevel();
    }

    // menu button
    public void OnMenuButtonPressed()
    {
        LevelManager.Instance.BackToMenu();
    }


    // --- Data Display Functions ---
    public void UpdateLevel(int levelNumber)
    {
        if (_levelText != null)
            _levelText.text = "Level: " + levelNumber;
    }

    public void UpdateTimer(float time)
    {
        if (_timerText)
        {
            var minutes = Mathf.FloorToInt(time / 60);
            var seconds = Mathf.FloorToInt(time % 60);

            _timerText.text = "Time: " + minutes.ToString("D2") + ":" + seconds.ToString("D2");
        }
    }

    public void UpdateMoves(int moveCount)
    {
        if (_movesText != null)
            _movesText.text = "Moves:\n" + moveCount;
    }
}