using UnityEngine;

[CreateAssetMenu(fileName = "Level", menuName = "Tower Defense/Level Data")]
public class LevelData : ScriptableObject
{
    [Header("Start")]
    [SerializeField] private string _levelName = "Level 1";
    [SerializeField] private int _startMoney = 150;
    [SerializeField] private int _startLives = 20;

    [Header("Waves")]
    [SerializeField] private float _firstCountdown = 5f;
    [SerializeField] private float _timeBetweenWaves = 10f;
    [SerializeField] private WaveData[] _waves;

    public string GetLevelName()
    {
        return _levelName;
    }
    public int GetStartMoney()
    {
        return _startMoney;
    }
    public int GetStartLives()
    {
        return _startLives;
    }
    public float GetFirstCountdown()
    {
        return _firstCountdown;
    }
    public float GetTimeBetweenWaves()
    {
        return _timeBetweenWaves;
    }
    public int GetWaveCount()
    {
        return _waves.Length;
    }
    public WaveData GetWave(int index)
    {
        return _waves[index];
    }
}
