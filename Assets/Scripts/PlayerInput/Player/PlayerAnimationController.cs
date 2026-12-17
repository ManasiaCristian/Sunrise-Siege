using UnityEngine;

[RequireComponent(typeof(PlayerInputHandler), typeof(PlayerWandController))]
public class PlayerAnimationController : MonoBehaviour
{
    [Header("Animators")]
    [SerializeField] private Animator animator;
    [SerializeField] private Animator weaponAnimator;
    [SerializeField] private Animator axeAnimator;

    private PlayerInputHandler inputHandler;
    private PlayerWandController wandController;
    private PlayerAxeController axeController;
    private PlayerSound playerSound;

    private static readonly int Horizontal = Animator.StringToHash("Horizontal");
    private static readonly int Vertical = Animator.StringToHash("Vertical");
    private static readonly int Shoot = Animator.StringToHash("Shoot");
    private static readonly int EquipWand = Animator.StringToHash("EquipWand");
    private static readonly int AxeSwingGroundedAnim = Animator.StringToHash("AxeSwingGrounded");
    private static readonly int AxeSwingMidAirAnim = Animator.StringToHash("AxeSwingMidAir");
    private static readonly int Dead = Animator.StringToHash("Dead");
    private const string LocomotionStateName = "Blend Tree";

    private void Awake()
    {
        inputHandler = GetComponent<PlayerInputHandler>();
        wandController = GetComponent<PlayerWandController>();
        axeController = GetComponent<PlayerAxeController>();
        playerSound = GetComponent<PlayerSound>();

        if (wandController != null)
        {
            wandController.ShootAnimationRequested += OnShootAnimationRequested;
            wandController.WandEquipAnimationRequested += OnWandEquipRequested;
        }
        if (axeController != null)
        {
            axeController.AxeSwingStarted += OnAxeSwingGrounded;
            axeController.AxeSwingMidAirStarted += OnAxeSwingMidAir;
        }

        if (animator == null) animator = GetComponent<Animator>();
        if (weaponAnimator == null && wandController?.GetAttackPoint()?.parent != null) weaponAnimator = wandController.GetAttackPoint().parent.GetComponentInParent<Animator>();
        if (axeAnimator == null && axeController?.GetAttackPoint()?.parent != null) axeAnimator = axeController.GetAttackPoint().parent.GetComponentInParent<Animator>();
    }

    private void OnDisable()
    {
        if (wandController != null)
        {
            wandController.ShootAnimationRequested -= OnShootAnimationRequested;
            wandController.WandEquipAnimationRequested -= OnWandEquipRequested;
        }
        if (axeController != null)
        {
            axeController.AxeSwingStarted -= OnAxeSwingGrounded;
            axeController.AxeSwingMidAirStarted -= OnAxeSwingMidAir;
        }
    }

    private void Update()
    {
        if (inputHandler == null || animator == null) return;
        Vector2 move = inputHandler.MoveInput;
        animator.SetFloat(Horizontal, move.x);
        animator.SetFloat(Vertical, move.y);
    }
    private void OnShootAnimationRequested()
    {
        if (weaponAnimator != null && weaponAnimator.gameObject.activeInHierarchy)
        {
            weaponAnimator.SetTrigger(Shoot);
            playerSound?.WandFireProjectileAnimEvent();
        }
    }

    private void OnWandEquipRequested()
    {
        if (weaponAnimator != null && weaponAnimator.gameObject.activeInHierarchy)
        {
            weaponAnimator.SetTrigger(EquipWand);
            playerSound?.WandEquipReadyAnimEvent();
        }
    }

    private void OnAxeSwingGrounded()
    {
        if (axeAnimator != null && axeAnimator.gameObject.activeInHierarchy)
        {
            playerSound?.PlayAxeSwingStartSound();
            axeAnimator.SetTrigger(AxeSwingGroundedAnim);
        }
    }

    private void OnAxeSwingMidAir()
    {
        if (axeAnimator != null && axeAnimator.gameObject.activeInHierarchy)
        {
            playerSound?.PlayAxeSwingStartSound();
            axeAnimator.SetTrigger(AxeSwingMidAirAnim);
        }
    }

    public void PlayDeath()
    {
        if (animator != null)
        {
            animator.SetTrigger(Dead);
        }
    }

    public void Revive()
    {
        if (animator != null)
        {
            animator.Play(LocomotionStateName, 0, 0f);
        }
    }

    public void AxeDamageGrounded()
    {
        axeController?.ApplyAxeDamage(false);
    }

    public void AxeDamageMidAir()
    {
        axeController?.ApplyAxeDamage(true);
    }

    public void WandEquipped()
    {
        wandController?.WandNowReady();
    }

    public void FireWandProjectile()
    {
        wandController?.PerformActualShot();
    }
}