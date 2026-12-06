using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SelectorButton : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private TMP_Text _label;
    
    private MainMenu _mainMenu;
    private bool _bIsMap;
    private string _mapName;
    private LevelData _data;

    public void Setup(bool bIsMap, string newMapName, LevelData newData, float width, MainMenu newMainMenu)
    {
        _mainMenu = newMainMenu;
        _bIsMap = bIsMap;
        _mapName = newMapName;
        _data = newData;
        _button.GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width);

        if (_bIsMap)
        {
            _label.text = _mapName;
        }
        else
        {
            _label.text = _data.GetLevelName();
        }
        
        _button.onClick.AddListener(OnClick);
    }

    private void OnClick()
    {
        if (_bIsMap)
        {
            _mainMenu.SetSelectedMap(_mapName);
            _mainMenu.NextPanel();
        }
        else
        {
            _mainMenu.SetSelectedLevelData(_data);
            _mainMenu.Play();
        }
    }
}
