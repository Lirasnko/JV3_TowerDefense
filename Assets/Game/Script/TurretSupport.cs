using UnityEngine;

public class TurretSupport : MonoBehaviour
{
    [SerializeField] private Color _hoverColor = Color.yellow;
    [SerializeField] private Color _occupiedColor = Color.red;

    private GameObject _turret;
    private Renderer _rend;
    private Color _baseColor;
    private TurretData _turretData;
    private int _level;

    public TurretData GetTurret()
    {
        return _turretData;
    }
    public int GetLevel()
    {
        return _level;
    }
    
    private void Start()
    {
        _rend = GetComponent<Renderer>();
        _baseColor = _rend.material.color;
    }
    
    public bool HasTurret()
    {
        return _turret != null;
    }

    public void Hover()
    {
        if (_turret == null)
        {
            _rend.material.color = _hoverColor;
        }
        else
        {
            _rend.material.color = _occupiedColor;
        }
    }

    public void StopHover()
    {
        _rend.material.color = _baseColor;
    }

    public void BuildTurret(TurretData data, int turretLevel)
    {
        _turretData = data;
        _level = turretLevel;
        Vector3 position = transform.position + Vector3.up * (transform.lossyScale.y / 2f);
        _turret = Instantiate(data.GetTurretLevel(turretLevel).GetPrefab(), position, Quaternion.identity);
        
        _turret.GetComponent<Turret>().Init(data.GetTurretLevel(turretLevel));
    }

    public void DestroyTurret()
    {
        if (!_turret.IsDestroying())
        {
            Destroy(_turret);
            _turret = null;
            _turretData = null;
            _level = 0;
        }
    }
}
