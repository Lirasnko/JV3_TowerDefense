using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject _menuPanel;
    [SerializeField] private GameObject _mapPanel;
    [SerializeField] private GameObject _levelPanel;
    
    private GameObject _currentPanel;
    private GameObject _backPanel;

    private string _selectedMapSceneName;
    private LevelData _selectedLevelData;

    public string GetSelectedMapSceneName()
    {
        return _selectedMapSceneName;
    }
    public void SetSelectedMap(string sceneName)
    {
        _selectedMapSceneName = sceneName;
    }
    public void SetSelectedLevelData(LevelData levelData)
    {
        _selectedLevelData = levelData;
    }

    private void Start()
    {
        Time.timeScale = 1;
        _currentPanel = _menuPanel;
        _backPanel = _menuPanel;
    }

    public void NextPanel()
    {
        if (_currentPanel == _mapPanel)
        {
            _backPanel = _mapPanel;
            _currentPanel = _levelPanel;
        }
        else if (_currentPanel == _menuPanel)
        {
            _backPanel = _menuPanel;
            _currentPanel = _mapPanel;
        }
        
        _backPanel.SetActive(false);
        _currentPanel.SetActive(true);
    }

    public void BackPanel()
    {
        if (_currentPanel == _mapPanel)
        {
            _backPanel = null;
            _currentPanel = _menuPanel;
            _mapPanel.SetActive(false);
        }
        else if (_currentPanel == _levelPanel)
        {
            _backPanel = _menuPanel;
            _currentPanel = _mapPanel;
            _levelPanel.SetActive(false);
        }
        
        _currentPanel.SetActive(true);
    }

    public void Play()
    {
        void OnLoaded(Scene scene, LoadSceneMode mode)
        {
            SceneManager.sceneLoaded -= OnLoaded;
            GameManager gm = Object.FindAnyObjectByType<GameManager>();
            gm.SetLevel(_selectedLevelData);
        }
        SceneManager.sceneLoaded += OnLoaded;
        SceneManager.LoadScene(_selectedMapSceneName);
    }

    public void Quit()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}
