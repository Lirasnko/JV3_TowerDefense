using UnityEngine;

public class HorizontalBox : MonoBehaviour
{
    [SerializeField] private SelectorButton _selectorButtonPrefab;
    [SerializeField] private GameObject _buttonParent;

    public void Setup(bool bIsMap, MapData[] newMaps, int buttonNumber, int mapIndex, int lignIndex, int page, int ligns, int columns, float height, float buttonWidth, MainMenu newMainMenu)
    {
        _buttonParent.GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height);
        for (int j = 0; j < buttonNumber; j++)
        {
            SelectorButton button = Instantiate(_selectorButtonPrefab, _buttonParent.GetComponent<RectTransform>());
            if (bIsMap)
            {
                button.Setup(bIsMap, newMaps[j].GetMapSceneName(), null, buttonWidth, newMainMenu);
            }
            else
            {
                button.Setup(bIsMap, null , newMaps[mapIndex].GetLevels()[(page * ligns * columns) + (lignIndex * columns) + j], buttonWidth, newMainMenu);
            }
        }
    }
}
