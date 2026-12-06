using System;
using UnityEngine;
using UnityEngine.UI;

public class SelectionZone : MonoBehaviour
{
    [Header("Selector")]
    [SerializeField] private MainMenu _mainMenu;
    [SerializeField] private bool _bIsMap;
    [SerializeField] private MapData[] _maps;
    [SerializeField] private int _ligns;
    [SerializeField] private int _columns;
    [SerializeField] private int _spacing;

    [Header("Buttons")]
    [SerializeField] private GameObject _previousButton;
    [SerializeField] private GameObject _nextButton;
    
    [Header("Zone")]
    [SerializeField] private GameObject _buttonZone;
    
    [Header("Prefab")]
    [SerializeField] private HorizontalBox _horizontalBoxPrefab;
    
    private int _pageIndex = 0;

    private float _lignHeight;
    private float _buttonWidth;
    
    private void Start()
    {
        //Set the height and width of buttons
        _lignHeight = (_buttonZone.GetComponent<RectTransform>().rect.height - (_spacing * (_ligns - 1))) / _ligns;
        _buttonWidth = (_buttonZone.GetComponent<RectTransform>().rect.width - (_spacing * (_columns - 1))) / _columns;
        Actualise();
    }

    public void NextPage()
    {
        _pageIndex++;
        Actualise();
    }
    public void PreviousPage()
    {
        _pageIndex--;
        Actualise();
    }

    private void Actualise()
    {
        //Clean
        HorizontalBox[] box = _buttonZone.GetComponentsInChildren<HorizontalBox>();
        for (int i = 0; i < box.Length; i++)
        {
            SelectorButton[] buttons = box[i].gameObject.GetComponents<SelectorButton>();
            for (int j = 0; j < buttons.Length; j++)
            {
                Destroy(buttons[j].gameObject);
            }
            Destroy(box[i].gameObject);
        }
        
        int pageNumber = 0;
        int lignNumber = 0;
        
        //Set the index of the map selected
        int indexMap = -1;
        if (!_bIsMap)
        {
            for (int i = 0; i < _maps.Length; i++)
            {
                if (_maps[i].GetMapSceneName() == _mainMenu.GetSelectedMapSceneName())
                {
                    indexMap = i;
                }
            }
        }
        
        if (_bIsMap)
        {
            //Set the numbers of page of maps
            pageNumber = (_maps.Length + (_ligns * _columns) - 1) / (_ligns * _columns);
            //Set the numbers of lign for this page of Maps
            if (_pageIndex == pageNumber - 1)
            {
                lignNumber = (_maps.Length + _columns) / _columns - ((pageNumber - 1) * _ligns);
            }
            else
            {
                lignNumber = _ligns;
            }
        }
        else
        {
            //Set the numbers of page of level for the map selected
            pageNumber = (_maps[indexMap].GetLevels().Length + (_ligns * _columns) - 1) / (_ligns * _columns);
            //Set the numbers of lign for this page of Levels
            if (_pageIndex == pageNumber - 1)
            {
                lignNumber = (_maps[indexMap].GetLevels().Length + _columns) / _columns - ((pageNumber - 1) * _ligns);
            }
            else
            {
                lignNumber = _ligns;
            }
        }

        //Create HorizontalBox of the page
        for (int i = 0; i < lignNumber; i++)
        {
            int buttonNumber = 0;
            
            HorizontalBox hBox = Instantiate(_horizontalBoxPrefab, _buttonZone.GetComponent<RectTransform>());
            
            //Set the numbers of button for this lign
            if (_bIsMap)
            {
                if (_pageIndex < pageNumber &&  i < lignNumber)
                {
                    buttonNumber = (_maps.Length + _columns) - _columns * (lignNumber + ((pageNumber - 1) * _ligns));
                }
                else
                {
                    buttonNumber = _columns;
                }
            }
            else
            {
                if (_pageIndex == pageNumber - 1 &&  i < lignNumber)
                {
                    buttonNumber = (_maps[indexMap].GetLevels().Length + _columns) - _columns * (lignNumber + ((pageNumber - 1) * _ligns));
                }
                else
                {
                    buttonNumber = _columns;
                }
            }
            
            hBox.Setup(_bIsMap, _maps, buttonNumber, indexMap, i, _pageIndex, _ligns, _columns, _lignHeight, _buttonWidth, _mainMenu);
        }
        
        _previousButton.GetComponent<Button>().interactable = _pageIndex > 0;
        _nextButton.GetComponent<Button>().interactable = _pageIndex < pageNumber - 1;
    }
}
