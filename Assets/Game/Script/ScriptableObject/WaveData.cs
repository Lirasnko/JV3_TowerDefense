using UnityEngine;

[System.Serializable]
public class WaveGroup
{
    [SerializeField] private EnemyData _enemy;
    [SerializeField] private int _count = 5;
    [SerializeField] private float _spawnInterval = 1f;

    public EnemyData GetEnemy()
    {
        return _enemy;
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

[CreateAssetMenu(fileName = "Wave", menuName = "Tower Defense/Wave Data")]
public class WaveData : ScriptableObject
{
    [SerializeField] private WaveGroup[] _groups;
    
    public WaveGroup[] GetGroups()
    {
        return _groups;
    }
}
