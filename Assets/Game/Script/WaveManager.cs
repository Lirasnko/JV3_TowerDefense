using System.Collections;
using UnityEngine;

[System.Serializable]
public class Wave
{
    [SerializeField] private GameObject _enemyPrefab;
    [SerializeField] private int _count = 5;
    [SerializeField] private float _spawnInterval = 1f;

    public GameObject GetEnemyPrefab()
    {
        return _enemyPrefab;
    }

    public int GetCount()
    {
        return _count;
    }

    public float GetSpawnInterval()
    {
        return _spawnInterval;
    }
}
public class WaveManager : MonoBehaviour
{
    [SerializeField] private GameManager _gameManager;
    [SerializeField] private Waypoints _waypoints;
    
    [SerializeField] private Wave[] _waves;
    [SerializeField] private float _timeBetweenWaves = 10f;
    [SerializeField] private float _countdown = 5f;
    
    private int _currentWave = 0;
    private int _enemiesAlive = 0;
    private bool _bIsSpawning = false;
    
    public int GetWaveNumber()
    {
        return _currentWave;
    }

    public int GetWaveCount()
    {
        return _waves.Length;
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

        if (_currentWave >= _waves.Length)
        {
            _gameManager.EndGame(true);
            return;
        }
        
        _countdown -= Time.deltaTime;
        if (_countdown <= 0f)
        {
            StartCoroutine(SpawnWave());
            _countdown = _timeBetweenWaves;
        }
    }

    public void StartWaveNow()
    {
        _countdown = 0f;
    }

    public bool IsWaiting()
    {
        return !_bIsSpawning && _enemiesAlive == 0 && _currentWave < _waves.Length;
    }

    private IEnumerator SpawnWave()
    {
        _bIsSpawning = true;
        Wave wave = _waves[_currentWave];
        _currentWave++;
        for (int i = 0; i < wave.GetCount(); i++)
        {
            SpawnEnemy(wave.GetEnemyPrefab());
            yield return new WaitForSeconds(wave.GetSpawnInterval());
        }
        _bIsSpawning = false;
    }

    private void SpawnEnemy(GameObject prefab)
    {
        Transform start = _waypoints.GetPoint(0);
        GameObject enemyObj =  Instantiate(prefab, start.position, start.rotation);

        Enemy enemy = enemyObj.GetComponent<Enemy>();
        enemy.Init(_gameManager, this, _waypoints);

        _enemiesAlive++;
    }
}
