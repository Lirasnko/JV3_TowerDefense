using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    [SerializeField] private float _moveSpeed = 15f;
    [SerializeField] private float _zoomSpeed = 2f;
    
    [Header("Screen Border")]
    [SerializeField] private bool _bUsesScreenEdges = true;
    [SerializeField] private float _edgeSize = 20f;
    
    [Header("Limits")]
    [SerializeField] private float _minHeight = 6f;
    [SerializeField] private float _maxHeight = 30f;
    [SerializeField] private float _limitX = 20f;
    [SerializeField] private float _minZ = -30f;
    [SerializeField] private float _maxZ = 15f;

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        Mouse mouse = Mouse.current;
        if (keyboard == null || mouse == null) return;

        Vector3 direction = Vector3.zero;

        if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) direction.z += 1f;
        if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) direction.z -= 1f;
        if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) direction.x -= 1f;
        if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) direction.x += 1f;

        if (_bUsesScreenEdges)
        {
            Vector2 mousePosition = mouse.position.ReadValue();

            if (mousePosition.y >= Screen.height - _edgeSize) direction.z += 1f;
            if (mousePosition.y <= _edgeSize) direction.z -= 1f;
            if (mousePosition.x <= _edgeSize) direction.x -= 1f;
            if (mousePosition.x >= Screen.width - _edgeSize) direction.x += 1f;
        }
        
        Vector3 position = transform.position + direction.normalized * (_moveSpeed * Time.unscaledDeltaTime);

        float scroll = mouse.scroll.ReadValue().y;
        if (scroll > 0f) position.y -= _zoomSpeed;
        if (scroll < 0f) position.y += _zoomSpeed;
        
        position.x = Mathf.Clamp(position.x, -_limitX, _limitX);
        position.y = Mathf.Clamp(position.y, _minHeight, _maxHeight);
        position.z = Mathf.Clamp(position.z, _minZ, _maxZ);
        
        transform.position = position;
    }
}
