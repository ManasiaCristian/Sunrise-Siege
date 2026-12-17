using System;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerInputHandler : MonoBehaviour, Input.IPlayerActions
{
    private Input inputActions;
    private PlayerSound playerSound;

    public Vector2 MoveInput { get; private set; }
    public Vector2 RotationInput { get; private set; }
    public bool SprintActive { get; private set; }

    public bool JumpHeld { get; private set; }
    public bool FireHeld { get; private set; }

    public event Action PauseInput;
    public event Action AxeSwingInput;
    public event Action InteractInput;
    public event Action JumpActionPerformed;

    private void Awake()
    {
        playerSound = GetComponent<PlayerSound>();
        if (playerSound == null)
        {
            Debug.LogError("PlayerSound component not found on PlayerInputHandler's GameObject!", this);
        }
    }

    private void OnEnable()
    {
        if (inputActions == null)
        {
            inputActions = new Input();
            inputActions.Player.SetCallbacks(this);
        }
        inputActions.Enable();
    }

    private void OnDisable()
    {
        if (inputActions != null)
        {
            inputActions.Player.RemoveCallbacks(this);
            inputActions.Disable();
        }
    }

    public void OnMovement(InputAction.CallbackContext ctx)
    {
        if (PauseMenu.IsGamePaused) return;
        MoveInput = ctx.ReadValue<Vector2>();
    }

    public void OnRotation(InputAction.CallbackContext ctx)
    {
        if (PauseMenu.IsGamePaused) return;
        RotationInput = ctx.ReadValue<Vector2>();
    }

    public void OnSprint(InputAction.CallbackContext ctx)
    {
        if (PauseMenu.IsGamePaused) return;
        if (ctx.started) SprintActive = true;
        else if (ctx.canceled) SprintActive = false;
    }

    public void OnJump(InputAction.CallbackContext ctx)
    {
        if (PauseMenu.IsGamePaused) return;
        if (ctx.started)
        {
            JumpHeld = true;
            JumpActionPerformed?.Invoke();
            playerSound?.PlayJumpSound();
        }
        else if (ctx.canceled)
        {
            JumpHeld = false;
        }
    }

    public void OnFire(InputAction.CallbackContext ctx)
    {
        if (PauseMenu.IsGamePaused) return;
        if (ctx.started) FireHeld = true;
        else if (ctx.canceled) FireHeld = false;
    }

    public void OnAxeSwing(InputAction.CallbackContext ctx)
    {
        if (PauseMenu.IsGamePaused) return;
        if (ctx.performed)
        {
            AxeSwingInput?.Invoke();
        }
    }

    public void OnPause(InputAction.CallbackContext ctx)
    {
        if (ctx.performed)
        {
            Debug.Log("Pause action performed via PlayerInputHandler!");
            PauseInput?.Invoke();
        }
    }

    public void OnInteract(InputAction.CallbackContext ctx)
    {
        if (PauseMenu.IsGamePaused) return;
        if (ctx.performed)
        {
            Debug.Log("Interact action performed via PlayerInputHandler!");
            InteractInput?.Invoke();
            playerSound?.PlayInteractSound();
        }
    }
}