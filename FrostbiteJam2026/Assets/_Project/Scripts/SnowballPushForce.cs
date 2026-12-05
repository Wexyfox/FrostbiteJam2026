using UnityEngine;
using UnityEngine.InputSystem;

public class SnowballPushForce : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Rigidbody _rigidbody;
    [SerializeField] private Transform _cameraTransform;

    private GameActions _inputActions;
    private Vector2 _inputVector;
    private float _pushForce;

    private void Awake()
    {
        _inputActions = new GameActions();
    }

    private void OnEnable()
    {
        _inputActions.Snowball.Push.performed += Push;
        _inputActions.Snowball.Push.canceled += Release;
        _inputActions.Snowball.Enable();
    }

    private void OnDisable()
    {
        _inputActions.Snowball.Push.performed -= Push;
        _inputActions.Snowball.Push.canceled -= Release;
        _inputActions.Snowball.Disable();
    }

    private void Push(InputAction.CallbackContext context)
    {
        _inputVector = context.ReadValue<Vector2>();
    }

    private void Release(InputAction.CallbackContext context)
    {
        _inputVector = Vector2.zero;
    }

    private void FixedUpdate()
    {
        Vector3 rawForceVector = new Vector3(_inputVector.x , 0f, _inputVector.y);
        Vector3 forceVector = (rawForceVector.x * _cameraTransform.right) + (rawForceVector.z * _cameraTransform.forward);
        _rigidbody.AddForce(forceVector * Time.fixedDeltaTime * _pushForce, ForceMode.Force);
    }

    public void UpdatePushForce(float updatedPushForce)
    {
        _pushForce = updatedPushForce;
    }
}
