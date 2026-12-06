using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InfoUI : MonoBehaviour
{
    [SerializeField] private TMP_Text _nameText;
    [SerializeField] private TMP_Text _levelText;
    [SerializeField] private TMP_Text _rangeText;
    [SerializeField] private TMP_Text _fireRateText;
    [SerializeField] private TMP_Text _damageText;
    [SerializeField] private TMP_Text _sellLabel;
    [SerializeField] private BuildManager _buildManager;
    [SerializeField] private GameManager _gameManager;
    [SerializeField] private UIManager _uiManager;
    
    [Header("Upgrade Button")]
    [SerializeField] private Button _button;
    [SerializeField] private Image _background;
    [SerializeField] private TMP_Text _label;
    
    private TurretData _turret;
    private int _level;
    private TurretSupport _support;

    private void Start()
    {
        _button.onClick.AddListener(OnClick);
    }
    private void Update()
    {
        _nameText.text = _turret.GetName();
        _levelText.text = "Level : " + _level;
        _rangeText.text = "Range : " + _turret.GetTurretLevel(_level).GetRange();
        _fireRateText.text = "Fire rate : " + _turret.GetTurretLevel(_level).GetFireRate();
        _damageText.text = "Damage : " + _turret.GetTurretLevel(_level).GetDamage();
        _sellLabel.text = "Sell : " + _turret.GetTurretLevel(_level).GetSell() + " $";
        if (_level == _turret.GetTurretLevelCount() - 1)
        {
            _button.interactable = false;
            _background.color = Color.gray;
            _label.text = "MAX";
        }
        else
        {
            _button.interactable = (_gameManager.GetMoney() >= _turret.GetTurretLevel(_level + 1).GetCost());
            _background.color = Color.yellow;
            _label.text = "Level up " + _turret.GetTurretLevel(_level + 1).GetCost() + " $";
        }
    }

    private void OnClick()
    {
        _buildManager.UpgradeTurret(_support);
    }

    public void SetTurret(TurretData data, int newLevel, TurretSupport newSupport)
    {
        _turret = data;
        _level = newLevel;
        _support = newSupport;
    }

    public void SellTurret()
    {
        _support.DestroyTurret();
        _gameManager.AddMoney(_turret.GetTurretLevel(_level).GetSell());
        _uiManager.CloseInfo();
    }
}
