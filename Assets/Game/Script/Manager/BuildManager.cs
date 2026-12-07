using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class BuildManager : MonoBehaviour
{
    [SerializeField] private GameManager _gameManager;
    [SerializeField] private UIManager _uiManager;
    [SerializeField] private CameraController _cameraController;

    private TurretData _selectedTurret;
    private TurretSupport _hoveredSupport;
    private bool _pressOnMap = false;

    private void Update()
    {
        Pointer pointer = Pointer.current;
        if (pointer == null) return;

        if (pointer.press.wasPressedThisFrame)
        {
            _pressOnMap = true;
        }
        
        if (EventSystem.current && EventSystem.current.IsPointerOverGameObject())
        {
            _pressOnMap = false;
            SetHoveredSupport(null);
            return;
        }

        if (_cameraController.IsPinching())
        {
            _pressOnMap = false;
        }
        
        Ray ray = Camera.main.ScreenPointToRay(pointer.position.ReadValue());
        TurretSupport support = null;

        if (Physics.Raycast(ray, out RaycastHit hit, 500f))
        {
            support = hit.collider.GetComponent<TurretSupport>();
        }
        
        SetHoveredSupport(support);

        if (_hoveredSupport && _pressOnMap && pointer.press.wasReleasedThisFrame)
        {
            Build(_hoveredSupport);
        }
    }

    private void SetHoveredSupport(TurretSupport newSupport)
    {
        if (newSupport == _hoveredSupport) return;

        if (_hoveredSupport)
        {
            _hoveredSupport.StopHover();
        }

        _hoveredSupport = newSupport;

        if (_hoveredSupport)
        {
            _hoveredSupport.Hover();
        }
    }

    public void SelectTurret(TurretData data)
    {
        _selectedTurret = data;
        _uiManager.ShowMessage(data.GetName() + " selected (" + data.GetTurretLevelZero().GetCost() + " $");
    }

    private void Build(TurretSupport support)
    {
        if (!_selectedTurret)
        {
            _uiManager.ShowMessage("Choose a turret first !");
            return;
        }

        if (support.HasTurret())
        {
            _uiManager.UpdateInfoUI(support.GetTurret(), support.GetLevel(), support);
            return;
        }
        
        if (!_gameManager.Spend(_selectedTurret.GetTurretLevelZero().GetCost()))
        {
            _uiManager.ShowMessage("Not enough money !");
            return;
        }
        
        support.BuildTurret(_selectedTurret, 0);
        support.Hover();
    }

    public void UpgradeTurret(TurretSupport support)
    {
        TurretData data = support.GetTurret();
        int level = support.GetLevel();
        if (!_gameManager.Spend(_selectedTurret.GetTurretLevel(level + 1).GetCost()))
        {
            support.DestroyTurret();
            support.BuildTurret(data, level + 1);
            _uiManager.UpdateInfoUI(support.GetTurret(), support.GetLevel(), support);
        }
    }
}
