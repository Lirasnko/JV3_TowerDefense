using UnityEngine;

public class Enemy : MonoBehaviour
{
    private EnemyData _data;
    private int _health;
    
    private GameManager _gameManager;
    private WaveManager _waveManager;
    private Waypoints _waypoints;
    
    private int _waypointIndex = 0;
    private bool _bIsDead = false;

    public void Init(GameManager newGameManager, WaveManager newWaveManager, Waypoints newWaypoints, EnemyData newData)
    {
        _gameManager = newGameManager;
        _waveManager = newWaveManager;
        _waypoints = newWaypoints;
        
        _data = newData;
        _health = _data.GetMaxHealth();
    }

    private void Update()
    {
        Transform target = _waypoints.GetPoint(_waypointIndex);
        
        transform.position = Vector3.MoveTowards(transform.position, target.position, _data.GetSpeed() * Time.deltaTime);
        transform.LookAt(target.position);

        if (Vector3.Distance(transform.position, target.position) < 0.05f)
        {
            _waypointIndex++;
            if (_waypointIndex >= _waypoints.GetCount())
            {
                ReachEnd();
            }
        }
    }

    public void TakeDamage(int amount)
    {
        if (_bIsDead) return;
        _health -= amount;
        if (_health <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        _bIsDead = true;
        _gameManager.AddMoney(_data.GetReward());
        _waveManager.EnemyRemoved();
        Destroy(gameObject);
    }

    private void ReachEnd()
    {
        _bIsDead = true;
        _gameManager.LoseLife(_data.GetDamage());
        _waveManager.EnemyRemoved();
        Destroy(gameObject);
    }
}
