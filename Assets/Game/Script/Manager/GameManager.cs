using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private UIManager _uiManager;

    [SerializeField] private LevelData _level;

    private int _money;
    private int _lives;
    
    private bool _bIsGameOver = false;

    private void Awake()
    {
        Time.timeScale = 1f;
        
        _money = _level.GetStartMoney();
        _lives = _level.GetStartLives();
    }

    public LevelData GetLevel()
    {
        return _level;
    }
    public int GetMoney()
    {
        return _money;
    }
    public int GetLives()
    {
        return _lives;
    }
    public bool IsGameOver()
    {
        return _bIsGameOver;
    }

    public void SetLevel(LevelData level)
    {
        _level = level;
    }

    public bool Spend(int cost)
    {
        if (_money < cost)
        {
            return false;
        }
        _money -= cost;
        return true;
    }

    public void AddMoney(int amount)
    {
        _money += amount;
    }

    public void LoseLife(int amount)
    {
        if (_bIsGameOver)  return;
        
        _lives -= amount;
        if (_lives <= 0)
        {
            _lives = 0;
            EndGame(false);
        }
    }

    public void EndGame(bool bIsWin)
    {
        if (_bIsGameOver) return;
        _bIsGameOver = true;
        Time.timeScale = 0f;
        
        _uiManager.ShowEndScreen(bIsWin);
    }

    public void ToggleSpeed()
    {
        if (_bIsGameOver) return;

        if (Time.timeScale == 1f)
        {
            Time.timeScale = 2f;
        }
        else
        {
            Time.timeScale = 1f;
        }
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    
}
