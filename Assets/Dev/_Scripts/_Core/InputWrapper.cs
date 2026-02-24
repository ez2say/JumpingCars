using UnityEngine;
using UnityEngine.InputSystem;

public class InputWrapper : IInputWrapper
{
    private GameInputActions _inputActions;
    private bool _isTouchJump;
    private float _touchStartTime;

    public InputWrapper()
    {
        _inputActions = new GameInputActions();
        _inputActions.Gameplay.Enable();
    }

    public bool IsJumpPressed()
    {
        if (_inputActions.Gameplay.Jump.WasPressedThisFrame())
            return true;

        if (Touchscreen.current != null)
        {
            foreach (var touch in Touchscreen.current.touches)
            {
                if (touch.press.wasPressedThisFrame)
                {
                    _isTouchJump = true;
                    _touchStartTime = Time.time;
                    return true;
                }
            }
        }

        return false;
    }

    public bool IsJumpHeld()
    {

        if (_inputActions.Gameplay.Jump.IsPressed())
            return true;

        if (_isTouchJump && Touchscreen.current != null)
        {
            foreach (var touch in Touchscreen.current.touches)
            {
                if (touch.press.isPressed)
                    return true;

                if (touch.press.wasReleasedThisFrame)
                    _isTouchJump = false;
            }
        }

        return false;
    }

    public void Dispose()
    {
        _inputActions?.Dispose();
    }
}