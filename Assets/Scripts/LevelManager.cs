using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// This is our "blueprint" for placing a single vehicle.
// [System.Serializable] allows us to see and edit this in the Inspector.
[Serializable]
public class VehiclePlacement
{
    public GameObject vehiclePrefab; // The prefab of the vehicle to place (e.g., Car_H_2)
    public int gridX; // The X coordinate on the 6x6 grid (0-5)
    public int gridY; // The Y coordinate on the 6x6 grid (0-5)
    public Sprite vehicleSprite; // The specific color/sprite for this vehicle instance
}

[Serializable]
public class LevelData
{
    public VehiclePlacement[] vehiclePlacements;
}

public class LevelManager : Singleton<LevelManager>
{
    [Header("Level Configuration")] [SerializeField]
    private LevelData[] _levels;

    [Header("UI Panels")] [SerializeField] private GameObject _winScreenPanel;

    [SerializeField] private GameObject _gameCompletePanel; // For when all levels are done

    [Header("Level Data")] [SerializeField]
    private int _currentLevelIndex; // Current level (0-2)

    [Header("Audio")] [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip levelCompleteClip;

    public int _moveCount;

    private readonly int _exitCoordinateX = 5;

    private bool _isGameWon;
    private GameObject _playerCar;
    private float _timer;

    private void Start()
    {
        if (_winScreenPanel != null)
            _winScreenPanel.SetActive(false);
        if (_gameCompletePanel != null)
            _gameCompletePanel.SetActive(false);

        BuildLevel();

        _playerCar = GameObject.FindWithTag("Player");
        if (_playerCar == null)
            Debug.LogError("Win condition error: No GameObject with tag 'Player' found in the scene!");

        _timer = 0f;
        _moveCount = 0;

        InGameUIController.Instance.UpdateLevel(_currentLevelIndex + 1);
        InGameUIController.Instance.UpdateTimer(_timer);
        InGameUIController.Instance.UpdateMoves(_moveCount);
    }

    private void Update()
    {
        if (_isGameWon || !_playerCar) return;

        _timer += Time.deltaTime;
        InGameUIController.Instance.UpdateTimer(_timer);

        var playerCarPosition = new Vector2Int(
            Mathf.RoundToInt(_playerCar.transform.position.x),
            Mathf.RoundToInt(_playerCar.transform.position.y)
        );

        if (playerCarPosition.x == _exitCoordinateX)
        {
            if (!_winScreenPanel.activeSelf && !_gameCompletePanel.activeSelf)
                audioSource.PlayOneShot(levelCompleteClip);

            if (_currentLevelIndex < _levels.Length - 1)
            {
                _isGameWon = true;
                if (_winScreenPanel) _winScreenPanel.SetActive(true);
            }
            else
            {
                if (_gameCompletePanel != null)
                    _gameCompletePanel.SetActive(true);
            }
        }
    }

    private void BuildLevel()
    {
        // Clear existing vehicles
        ClearLevel();

        // Get current level data
        var currentLevel = _levels[_currentLevelIndex];

        // Loop through each placement instruction in current level
        foreach (var placement in currentLevel.vehiclePlacements)
        {
            // Step 1: Calculate the world position for the vehicle.
            var position = new Vector3(
                placement.gridX + GridGenerator.Instance.offsetX,
                placement.gridY + GridGenerator.Instance.offsetY,
                0
            );

            // Step 2: Instantiate the vehicle prefab at the calculated position.
            var vehicleObject = Instantiate(placement.vehiclePrefab, position, Quaternion.identity);

            // Step 3: Get the 'Vehicle' component from the newly created object.
            var vehicleScript = vehicleObject.GetComponent<Vehicle>();

            // Step 4: Call the SetSprite function to give the vehicle its color.
            if (vehicleScript != null)
                vehicleScript.SetSprite(placement.vehicleSprite);
        }
    }

    private void ClearLevel()
    {
        // Find and destroy all existing vehicles
        var vehicles = GameObject.FindGameObjectsWithTag("Vehicle");
        foreach (var vehicle in vehicles) DestroyImmediate(vehicle);

        // Also destroy player car
        var playerCar = GameObject.FindWithTag("Player");
        if (playerCar != null) DestroyImmediate(playerCar);
    }


    // Button Functions
    public void RestartLevel()
    {
        _isGameWon = false;
        _timer = 0f;
        _moveCount = 0;

        if (_winScreenPanel != null)
            _winScreenPanel.SetActive(false);

        BuildLevel();

        _playerCar = GameObject.FindWithTag("Player");

        InGameUIController.Instance.UpdateLevel(_currentLevelIndex + 1);
        InGameUIController.Instance.UpdateTimer(_timer);
        InGameUIController.Instance.UpdateMoves(_moveCount);
    }

    public void NextLevel()
    {
        audioSource.PlayOneShot(levelCompleteClip);

        if (_currentLevelIndex < _levels.Length - 1)
        {
            _currentLevelIndex++;
            _isGameWon = false;
            _timer = 0f;
            _moveCount = 0;

            if (_winScreenPanel != null)
                _winScreenPanel.SetActive(false);

            BuildLevel();

            _playerCar = GameObject.FindWithTag("Player");

            InGameUIController.Instance.UpdateLevel(_currentLevelIndex + 1);
            InGameUIController.Instance.UpdateTimer(_timer);
            InGameUIController.Instance.UpdateMoves(_moveCount);
        }
        else
        {
            // All levels completed
            if (_gameCompletePanel != null)
                _gameCompletePanel.SetActive(true);
        }
    }

    public void BackToMenu()
    {
        // Load main menu scene - replace "MainMenu" with your scene name
        SceneManager.LoadScene("MainMenu");
    }

    public void PlayAgain()
    {
        _currentLevelIndex = 0;
        RestartLevel();

        if (_gameCompletePanel != null)
            _gameCompletePanel.SetActive(false);
    }
}