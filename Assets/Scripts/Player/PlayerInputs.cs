using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerInputs : MonoBehaviour
{
    public Transform magicSpawnPoint;
    public PoolManager poolManager;

    private InputAction _shootAction;

    private GameInputActions _gameInputActions;

    private void OnEnable()
    {
        _shootAction = _gameInputActions.Player.Shoot;
        _shootAction.Enable();
        _shootAction.performed += OnShoot;
    }

    private void OnDisable()
    {
        _shootAction.Disable();
    }

    private void Awake()
    {
        _gameInputActions = new GameInputActions();
    }

    private void OnShoot(InputAction.CallbackContext context)
    {
        GameObject obj = poolManager.GetPooledObject();
        if (obj != null)
        {
            obj.SetActive(true);
            MagicSpell currentSpell = obj.GetComponent<MagicSpell>();
            currentSpell.StartSpell();
            obj.transform.SetParent(null);
            obj.transform.position = magicSpawnPoint.position;
        }
    }
}
