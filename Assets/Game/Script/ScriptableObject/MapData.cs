using UnityEngine;

[CreateAssetMenu(fileName = "Map", menuName = "Tower Defense/Map Data")]
public class MapData : ScriptableObject
{
    [SerializeField] private string _mapSceneName;
    [SerializeField] private LevelData[] _levels;

    public string GetMapSceneName()
    {
        return _mapSceneName;
    }
    public LevelData[] GetLevels()
    {
        return _levels;
    }
}
