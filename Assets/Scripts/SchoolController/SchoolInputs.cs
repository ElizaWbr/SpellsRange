using UnityEngine;
using UnityEngine.InputSystem;
public class SchoolInputs : MonoBehaviour
{
    public enum States { YELLOW, PINK, BLUE }

    private InputAction _yellowAction;
    private InputAction _pinkAction;
    private InputAction _blueAction;

    private GameInputActions _gameInputActions;

    private void OnEnable()
    {
        _yellowAction = _gameInputActions.Player.Yellow;
        _pinkAction = _gameInputActions.Player.Pink;
        _blueAction = _gameInputActions.Player.Blue;

        _yellowAction.Enable();
        _pinkAction.Enable();
        _blueAction.Enable();

        _yellowAction.performed += OnYellow;
        _pinkAction.performed += OnPink;
        _blueAction.performed += OnBlue;
    }

    private void OnDisable()
    {
        _yellowAction.Disable();
        _pinkAction.Disable();
        _blueAction.Disable();
    }

    private void Awake()
    {
        SetInputActions();
    }

    public void SetInputActions()
    {
        _gameInputActions = new GameInputActions();
    }

    private void OnYellow(InputAction.CallbackContext context)
    {
        SwitchStates(States.YELLOW);
    }

    private void OnPink(InputAction.CallbackContext context)
    {
        SwitchStates(States.PINK);
    }

    private void OnBlue(InputAction.CallbackContext context)
    {
        SwitchStates(States.BLUE);
    }
    protected virtual void SwitchStates(States state) 
    {
        Debug.Log(state);
    }
}
