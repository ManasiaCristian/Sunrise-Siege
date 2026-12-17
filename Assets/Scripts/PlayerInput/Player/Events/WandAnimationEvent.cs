using UnityEngine;
public class WandAnimationEvent : MonoBehaviour
{
    private PlayerAnimationController playerAnimController;

    void Awake()
    {
        playerAnimController = GetComponentInParent<PlayerAnimationController>();
    }

    public void TriggerWandEquippedReady()
    {
        playerAnimController?.WandEquipped();
    }

    public void TriggerFireWandProjectile()
    {
        playerAnimController?.FireWandProjectile();
    }
}