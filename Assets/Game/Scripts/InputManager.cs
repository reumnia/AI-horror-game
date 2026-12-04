
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using static GameInputAction;

public class InputManager : MonoBehaviour, IPlayerActions
{
    public UnityEvent OnInteractInput;
    public UnityEvent OnFlashlightInput;
    private GameInputAction _inputAction;
    public Vector2 Move{ get; private set;}
    public Vector2 Look{ get; private set;}
    public bool SprintHeld{ get; private set;}
    private void Awake()
    {
        _inputAction = new GameInputAction();
        _inputAction.Player.SetCallbacks(this);
    }
    private void OnEnable() => _inputAction.Player.Enable();
    private void OnDisable() => _inputAction.Player.Disable();
    public void OnMove(InputAction.CallbackContext context)
    => Move = context.ReadValue<Vector2>();
    public void OnLook(InputAction.CallbackContext context)
    => Look = context.ReadValue<Vector2>();
    public void OnSprint(InputAction.CallbackContext context)
    => SprintHeld = !context.canceled;
    public void OnInteract(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            OnInteractInput?.Invoke();
        }
    }

    public void OnFlashlight(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            OnFlashlightInput?.Invoke();
        }
    }
}
