using UnityEngine;

[CreateAssetMenu(fileName = "Turret Level", menuName = "Tower Defense/Turret Level Data")]
public class TurretLevelData : ScriptableObject
{
    [Header("Shop")]
    [SerializeField] private int _cost = 50;
    [SerializeField] private int _sell = 40;
    [SerializeField] private GameObject _prefab;

    [Header("Shoot")]
    [SerializeField] private float _range = 5f;
    [SerializeField] private float _fireRate = 2f;
    [SerializeField] private int _damage = 2;
    [SerializeField] private GameObject _projectilePrefab;

    public int GetCost()
    {
        return _cost;
    }
    public int GetSell()
    {
        return _sell;
    }
    public GameObject GetPrefab()
    {
        return _prefab;
    }
    public float GetRange()
    {
        return _range;
    }
    public float GetFireRate()
    {
        return _fireRate;
    }
    public int GetDamage()
    {
        return _damage;
    }
    public GameObject GetProjectilePrefab()
    {
        return _projectilePrefab;
    }
    
}
