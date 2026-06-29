// Wraps generated PlayerInputActions and enables the action map.
using UnityEngine;
using UnityEngine.InputSystem;

[DefaultExecutionOrder(-100)]
public class PlayerInputProvider : MonoBehaviour
{
    private PlayerInputActions inputActions;
    private bool mapEnabled;

    public InputAction MoveAction => inputActions?.Player.Move;
    public InputAction DashAction => inputActions?.Player.Dash;
    public InputAction AttackAction => inputActions?.Player.Attack;
    public InputAction SpecialAction => inputActions?.Player.Special;
    public InputAction CastAction => inputActions?.Player.Cast;

    void Awake()
    {
        inputActions = new PlayerInputActions();
    }

    void OnEnable()
    {
        EnableMap();
    }

    void OnDisable()
    {
        DisableMap();
    }

    void OnDestroy()
    {
        DisableMap();
        inputActions?.Dispose();
        inputActions = null;
    }

    public void EnableMap()
    {
        if (inputActions == null || mapEnabled) return;
        inputActions.Enable();
        mapEnabled = true;
    }

    public void DisableMap()
    {
        if (inputActions == null || !mapEnabled) return;
        inputActions.Disable();
        mapEnabled = false;
    }
}
