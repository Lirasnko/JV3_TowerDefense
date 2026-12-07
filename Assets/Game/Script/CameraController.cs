using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    [SerializeField] private float _moveSpeed = 15f;
    [SerializeField] private float _zoomSpeed = 2f;
    
    [Header("Screen Border")]
    [SerializeField] private bool _bUsesScreenEdges = true;
    [SerializeField] private float _edgeSize = 20f;
    
    [Header("Phone")]
    [SerializeField] private VirtualJoystick _joystick;
    [SerializeField] private float pinchSpeed = 25f;
    
    [Header("Limits")]
    [SerializeField] private float _minHeight = 6f;
    [SerializeField] private float _maxHeight = 30f;
    [SerializeField] private float _limitX = 20f;
    [SerializeField] private float _minZ = -30f;
    [SerializeField] private float _maxZ = 15f;

    private bool _bIsPinching = false;
    private float _lastPinchDistance = 0f;

    public bool IsPinching()
    {
        return _bIsPinching;
    }
    
    private void Update()
    {
        Vector3 direction = Vector3.zero;
        float zoom = 0f;
        
        Keyboard keyboard = Keyboard.current;
        if (keyboard != null)
        {
            if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) direction.z += 1f;
            if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) direction.z -= 1f;
            if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) direction.x -= 1f;
            if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) direction.x += 1f;
        }
        
        Mouse mouse = Mouse.current;
        if (mouse != null)
        {
            if (_bUsesScreenEdges && !Application.isMobilePlatform)
            {
                Vector2 mousePosition = mouse.position.ReadValue();

                if (mousePosition.y >= Screen.height - _edgeSize) direction.z += 1f;
                if (mousePosition.y <= _edgeSize) direction.z -= 1f;
                if (mousePosition.x <= _edgeSize) direction.x -= 1f;
                if (mousePosition.x >= Screen.width - _edgeSize) direction.x += 1f;
            }

            float scroll = mouse.scroll.ReadValue().y;
            if (scroll > 0f) zoom += _zoomSpeed;
            if (scroll < 0f) zoom -= _zoomSpeed;
        }

        if (_joystick != null)
        {
            Vector2 stick = _joystick.GetDirection();
            direction.x += stick.x;
            direction.y += stick.y;
        }

        zoom += ReadPinch();

        Vector3 position = transform.position + Vector3.ClampMagnitude(direction, 1f) * (_moveSpeed * Time.unscaledDeltaTime);
        position.y -= zoom;
        
        position.x = Mathf.Clamp(position.x, -_limitX, _limitX);
        position.y = Mathf.Clamp(position.y, _minHeight, _maxHeight);
        position.z = Mathf.Clamp(position.z, _minZ, _maxZ);
        
        transform.position = position;
    }

    private float ReadPinch()
    {
        Touchscreen touchscreen = Touchscreen.current;

        if (touchscreen == null || !touchscreen.touches[0].isInProgress || !touchscreen.touches[1].isInProgress)
        {
            _bIsPinching = false;
            return 0f;
        }

        if (_joystick != null && _joystick.IsPressed())
        {
            _bIsPinching = false;
            return 0f;
        }

        Vector2 finger0 = touchscreen.touches[0].position.ReadValue();
        Vector2 finger1 = touchscreen.touches[1].position.ReadValue();
        float distance = Vector2.Distance(finger0, finger1);

        if (!_bIsPinching)
        {
            _bIsPinching = true;
            _lastPinchDistance = distance;
            return 0f;
        }

        float zoom = (distance - _lastPinchDistance) / Screen.height * pinchSpeed;
        _lastPinchDistance = distance;
        return zoom;
    }
}
