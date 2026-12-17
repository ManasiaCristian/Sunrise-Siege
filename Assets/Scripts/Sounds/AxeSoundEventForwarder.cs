using UnityEngine;

public class AxeSoundEventForwarder : MonoBehaviour
{
    private PlayerSound playerSound;

    void Awake()
    {
        playerSound = GetComponentInParent<PlayerSound>();

        if (playerSound == null)
        {
            Debug.LogError("AxeSoundEventForwarder: PlayerSound component not found in parent of " + gameObject.name +
                           ". Axe whoosh animation events will not work.", this);
        }
    }

    public void TriggerAxeWhooshGroundedSound()
    {
        if (playerSound != null)
        {
            playerSound.PlayAxeWhooshGroundedSound();
        }
        else
        {
            Debug.LogWarning("TriggerAxeWhooshGroundedSound called, but PlayerSound reference is null.", this);
        }
    }

    public void TriggerAxeWhooshMidAirSound()
    {
        if (playerSound != null)
        {
            playerSound.PlayAxeWhooshMidAirSound();
        }
        else
        {
            Debug.LogWarning("TriggerAxeWhooshMidAirSound called, but PlayerSound reference is null.", this);
        }
    }

}