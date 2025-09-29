using UnityEngine;
using UnityEngine.InputSystem;

public class InputHandler : MonoBehaviour
{
    [SerializeField] private DiceManager diceManager;
    [SerializeField] private InputAction throwAction;
    [SerializeField] private InputAction rebindAction;

    private void OnEnable()
    {
        throwAction.Enable();
        rebindAction.Enable();

        throwAction.performed += OnThrowPerformed;
        rebindAction.performed += OnRebindPerformed;
    }

    private void OnDisable()
    {
        throwAction.performed -= OnThrowPerformed;
        rebindAction.performed -= OnRebindPerformed;

        throwAction.Disable();
        rebindAction.Disable();
    }

    private void OnThrowPerformed(InputAction.CallbackContext context)
    {
        diceManager.ThrowAll();
    }

    private void OnRebindPerformed(InputAction.CallbackContext context)
    {
        StartRebind();
    }

    // Смена кнопки броска через rebinding
    private void StartRebind()
    {
        throwAction.Disable();

        var rebind = throwAction.PerformInteractiveRebinding()
            .WithControlsExcluding("Mouse")
            .OnComplete(operation =>
            {
                operation.Dispose();
                throwAction.Enable();
                Debug.Log($"Новое назначение кнопки броска: {throwAction.bindings[0].path}");
            })
            .Start();
    }
}
