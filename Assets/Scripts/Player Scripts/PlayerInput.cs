using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInput : MonoBehaviour
{
    private PlayerController playerController;
    private SnakeInputActions inputActions;
    private Vector2 moveInput;

    private void Awake()
    {
        inputActions = new SnakeInputActions();
    }

    void Start()
    {
        playerController = GetComponent<PlayerController>();

        inputActions.Gameplay.Move.performed += ctx => moveInput = ctx.ReadValue<Vector2>();
        inputActions.Gameplay.Move.canceled += ctx => moveInput = Vector2.zero;

        inputActions.Gameplay.Enable();
    }

    void Update()
    {
        SetMovement();
    }

    void SetMovement()
    {
        int horizontal = Mathf.RoundToInt(moveInput.x);
        int vertical = Mathf.RoundToInt(moveInput.y);

        if (horizontal != 0)
        {
            vertical = 0; // Prevent diagonal movement
        }

        if (vertical != 0)
        {
            playerController.SetInputDirection((vertical == 1) ? PlayerDirection.UP : PlayerDirection.DOWN);
        }
        else if (horizontal != 0)
        {
            playerController.SetInputDirection((horizontal == 1) ? PlayerDirection.RIGHT : PlayerDirection.LEFT);
        }
    }

    private void OnDestroy()
    {
        inputActions.Gameplay.Disable();
    }
}
