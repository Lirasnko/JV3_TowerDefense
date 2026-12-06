using UnityEngine;

[CreateAssetMenu(fileName = "EnemyData", menuName = "Tower Defense/Enemy Data")]
public class EnemyData : ScriptableObject
{
    [Header("Apparence")]
    [SerializeField] private string _enemyName = "Enemy";
    [SerializeField] private GameObject _prefab;
    
    [Header("Stats")]
    [SerializeField] private float _speed = 3f;
    [SerializeField] private int _maxHealth = 10;
    [SerializeField] private int _reward = 10;
    [SerializeField] private int _damage = 1;

    public string GetEnemyName()
    {
        return _enemyName;
    }
    public GameObject GetPrefab()
    {
        return _prefab;
    }
    public float GetSpeed()
    {
        return _speed;
    }
    public int GetMaxHealth()
    {
        return _maxHealth;
    }
    public int GetReward()
    {
        return _reward;
    }
    public int GetDamage()
    {
        return _damage;
    }
}
