using UnityEngine;

public class SafeArea : MonoBehaviour
{
    private RectTransform _rectTransform;
    private Rect appliedArea;

    private void Awake()
    {
        _rectTransform = GetComponent<RectTransform>();
    }

    private void Update()
    {
        if (Screen.safeArea != appliedArea)
        {
            Apply();
        }
    }

    private void Apply()
    {
        appliedArea = Screen.safeArea;
        
        Vector2 min = appliedArea.min;
        Vector2 max = appliedArea.max;
        min.x /= Screen.width;
        min.y /= Screen.height;
        max.x /= Screen.width;
        max.y /= Screen.height;
        
        _rectTransform.anchorMin = min;
        _rectTransform.anchorMax = max;
    }
}
