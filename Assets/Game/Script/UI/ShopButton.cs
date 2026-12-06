using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopButton : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private Image _background;
    [SerializeField] private TMP_Text _label;
    
    private TurretData _data;
    private BuildManager _buildManager;
    private GameManager _gameManager;

    public void Setup(TurretData newData, BuildManager newBuildManager, GameManager newGameManager)
    {
        _data = newData;
        _buildManager = newBuildManager;
        _gameManager = newGameManager;
        
        _label.text = _data.GetName() + "\n<size=24>" + _data.GetTurretLevelZero().GetCost() + " $</size>";
        _background.color = _data.GetButtonColor();
        
        _button.onClick.AddListener(OnClick);
    }

    private void OnClick()
    {
        _buildManager.SelectTurret(_data);
    }

    private void Update()
    {
        _button.interactable = _gameManager.GetMoney() >= _data.GetTurretLevelZero().GetCost();
    }
}
