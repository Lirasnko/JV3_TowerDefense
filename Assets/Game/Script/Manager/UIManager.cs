using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    [Header("Managers")]
    [SerializeField] private GameManager _gameManager;
    [SerializeField] private WaveManager _waveManager;
    
    [Header("Barre du haut")]
    [SerializeField] private TMP_Text _moneyText;
    [SerializeField] private TMP_Text _livesText;
    [SerializeField] private TMP_Text _waveText;
    [SerializeField] private TMP_Text _timerText;
    
    [Header("Divers")]
    [SerializeField] private TMP_Text _messageText;
    [SerializeField] private TMP_Text _speedText;
    [SerializeField] private GameObject _infoPanel;
    
    [Header("Fin de partie")]
    [SerializeField] private GameObject _endPanel;
    [SerializeField] private TMP_Text _endText;

    private float _messageTimer = 0f;
    private TurretSupport _selectedSupport;

    private void Start()
    {
        _endPanel.SetActive(false);
        _messageText.text = "";
    }

    private void Update()
    {
        _moneyText.text = "Money : " + _gameManager.GetMoney() + " $";
        _livesText.text = "Lives : " + _gameManager.GetLives();
        _waveText.text = "Wave : " + _waveManager.GetWaveNumber() + " / " + _waveManager.GetWaveCount();

        if (_waveManager.IsWaiting())
        {
            _timerText.text = "Next wave : " + Mathf.Ceil(_waveManager.GetCountdown()) + " s";
        }
        else
        {
            _timerText.text = "Enemies : " + _waveManager.GetEnemiesAlive();
        }

        _speedText.text = "Speed x" + Time.timeScale;

        if (_messageTimer > 0f)
        {
            _messageTimer -= Time.unscaledDeltaTime;
            if (_messageTimer <= 0f)
            {
                _messageText.text = "";
            }
        }
    }

    public void ShowMessage(string message)
    {
        _messageText.text = message;
        _messageTimer = 2f;
    }
    
    public void ShowEndScreen(bool bVictory)
    {
        _endPanel.SetActive(true);

        if (bVictory)
        {
            _endText.text = "VICTORY";
        }
        else
        {
            _endText.text = "GAME OVER";
        }
    }

    public void UpdateInfoUI(TurretData data, int newLevel, TurretSupport newSupport)
    {
        if (_infoPanel == null) return;

        _selectedSupport = newSupport;
        
        if (!_infoPanel.activeInHierarchy)
        {
            _infoPanel.SetActive(true);
        }
        
        _infoPanel.GetComponent<InfoUI>().SetTurret(data, newLevel, newSupport);
    }

    public void CloseInfo()
    {
        _infoPanel.SetActive(false);
    }
}
