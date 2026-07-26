using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputReader : MonoBehaviour
{
    private InputSystem_Actions _inputActions;

    public event Action Interacted;
    public event Action Attacked;
    public event Action CatapultReset;

    private void Awake()
    {
        _inputActions = new InputSystem_Actions();
        _inputActions.Enable();
    }

    private void OnEnable()
    {
        _inputActions.Player.Interact.performed += OnInteractPerformed;
        _inputActions.Player.Attack.performed += OnAttackPerformed;
        _inputActions.Player.Reset.performed += OnResetPerformed;
    }

    private void OnResetPerformed(InputAction.CallbackContext context)
    {
        CatapultReset?.Invoke();
    }

    private void OnAttackPerformed(InputAction.CallbackContext context)
    {
        Attacked?.Invoke();
    }

    private void OnInteractPerformed(InputAction.CallbackContext context)
    {
        Interacted?.Invoke();
    }

    private void OnDisable()
    {
        _inputActions.Player.Interact.performed -= OnInteractPerformed;
        _inputActions.Player.Attack.performed -= OnAttackPerformed;
        _inputActions.Player.Reset.performed -= OnResetPerformed;

        _inputActions.Disable();
    }
}