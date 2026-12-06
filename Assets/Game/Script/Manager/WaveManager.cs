using System.Collections;
using UnityEngine;

public class WaveManager : MonoBehaviour
{
    [SerializeField] private GameManager _gameManager;
    [SerializeField] private Waypoints _waypoints;
    
    private LevelData _level;
    private float _countdown;
    
    private int _currentWave = 0;
    private int _enemiesAlive = 0;
    private bool _bIsSpawning = false;

    private void Start()
    {
        _level = _gameManager.GetLevel();
        _countdown = _level.GetFirstCountdown();
    }
    
    public int GetWaveNumber()
    {
        return _currentWave;
    }

    public int GetWaveCount()
    {
        return _level.GetWaveCount();
    }
    public int GetEnemiesAlive()
    {
        return _enemiesAlive;
    }
    public float GetCountdown()
    {
        return _countdown;
    }

    public void EnemyRemoved()
    {
        _enemiesAlive--;
    }

    private void Update()
    {
        if (_gameManager.IsGameOver()) return;
        
        if (_bIsSpawning || _enemiesAlive > 0) return;

        if (_currentWave >= _level.GetWaveCount())
        {
            _gameManager.EndGame(true);
            return;
        }
        
        _countdown -= Time.deltaTime;
        if (_countdown <= 0f)
        {
            StartCoroutine(SpawnWave());
            _countdown = _level.GetTimeBetweenWaves();
        }
    }

    public void StartWaveNow()
    {
        _countdown = 0f;
    }

    public bool IsWaiting()
    {
        return !_bIsSpawning && _enemiesAlive == 0 && _currentWave < _level.GetWaveCount();
    }

    private IEnumerator SpawnWave()
    {
        _bIsSpawning = true;
        WaveData wave = _level.GetWave(_currentWave);
        _currentWave++;
        foreach (WaveGroup group in wave.GetGroups())
        {
            for (int i = 0; i < group.GetCount(); i++)
            {
                SpawnEnemy(group.GetEnemy());
                yield return new WaitForSeconds(group.GetSpawnInterval());
            }
        }
        _bIsSpawning = false;
    }

    private void SpawnEnemy(EnemyData data)
    {
        Transform start = _waypoints.GetPoint(0);
        GameObject enemyObj =  Instantiate(data.GetPrefab(), start.position, start.rotation);

        Enemy enemy = enemyObj.GetComponent<Enemy>();
        enemy.Init(_gameManager, this, _waypoints, data);

        _enemiesAlive++;
    }
}
