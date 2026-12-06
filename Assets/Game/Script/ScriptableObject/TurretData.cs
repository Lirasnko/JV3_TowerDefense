using UnityEngine;

[CreateAssetMenu(fileName = "Turret", menuName = "Tower Defense/Turret Data")]
public class TurretData : ScriptableObject
{
    [Header("Turret")]
    [SerializeField] private string _turretName = "Turret";
    [SerializeField] private Color _buttonColor = new Color(0.2f, 0.45f, 0.75f);
    [SerializeField] private TurretLevelData[] _turretLevels;

    public string GetName()
    {
        return _turretName;
    }
    public Color GetButtonColor()
    {
        return _buttonColor;
    }
    public TurretLevelData GetTurretLevelZero()
    {
        return _turretLevels[0];
    }
    public TurretLevelData GetTurretLevel(int index)
    {
        return _turretLevels[index];
    }
    public int GetTurretLevelCount()
    {
        return _turretLevels.Length;
    }
}
