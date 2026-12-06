using UnityEngine;

public class ShopUI : MonoBehaviour
{
    [SerializeField] private TurretData[] _turrets;
    [SerializeField] private ShopButton _buttonPrefab;
    [SerializeField] private Transform _buttonParent;
    
    [Header("Managers")]
    [SerializeField] private BuildManager _buildManager;
    [SerializeField] private GameManager _gameManager;

    private void Start()
    {
        for (int i = 0; i < _turrets.Length; i++)
        {
            ShopButton button = Instantiate(_buttonPrefab, _buttonParent);
            button.Setup(_turrets[i], _buildManager, _gameManager);
            
            button.transform.SetSiblingIndex(i);
        }
    }
}
