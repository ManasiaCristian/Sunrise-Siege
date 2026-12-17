using UnityEngine;

public class AxeAnimationEvent : MonoBehaviour
{
    private PlayerAnimationController playerAnimController;

    void Awake()
    {
        playerAnimController = GetComponentInParent<PlayerAnimationController>();
    }

    public void TriggerAxeDamageGrounded()
    {
        playerAnimController?.AxeDamageGrounded();
    }

    public void TriggerAxeDamageMidAir()
    {
        playerAnimController?.AxeDamageMidAir();
    }
}