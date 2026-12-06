using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameManager _gameManager;
    [SerializeField] private string _menuSceneName = "MainMenu";
    
    [Header("Panels")]
    [SerializeField] private GameObject _pausePanel;
    
    private bool _bIsPaused = false;
    private float _previousTimeScale = 1f;

    private void Start()
    {
        _pausePanel.SetActive(false);
    }

    private void Update()
    {
        if (Keyboard.current == null) return;
        
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (_bIsPaused)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }
    }

    public void Pause()
    {
        if (_gameManager.IsGameOver()) return;
        
        _bIsPaused = true;
        _previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;
        _pausePanel.SetActive(true);
    }

    public void Resume()
    {
        _bIsPaused = false;
        Time.timeScale = _previousTimeScale;
        _pausePanel.SetActive(false);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(_menuSceneName);
    }
}
