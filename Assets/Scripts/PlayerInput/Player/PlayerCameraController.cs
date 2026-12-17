using UnityEngine;

[RequireComponent(typeof(PlayerInputHandler), typeof(PlayerMovementController))]
public class PlayerCameraController : MonoBehaviour
{
    [SerializeField] private Transform mainCameraTransform;
    [SerializeField] private float mouseSensitivity = 0.2f;
    [SerializeField] private float minPitch = -75f;
    [SerializeField] private float maxPitch = 75f;
    [SerializeField] private float normalFOV = 60f;
    [SerializeField] private float fovSprintMultiplier = 1.33f;
    [SerializeField] private float fovTransitionTime = 0.1f;

    private PlayerInputHandler inputHandler;
    private Camera mainCam;
    private float pitch = 0f;
    private float fovVelocity = 0.0f;

    private void Awake()
    {
        inputHandler = GetComponent<PlayerInputHandler>();
        if (mainCameraTransform != null)
        {
            mainCam = mainCameraTransform.GetComponent<Camera>();
        }
    }

    private void Update()
    {
        if (PauseMenu.IsGamePaused)
        {
            return;
        }

        float yaw = inputHandler.RotationInput.x * mouseSensitivity;
        transform.Rotate(0f, yaw, 0f, Space.Self);

        pitch -= inputHandler.RotationInput.y * mouseSensitivity;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
        if (mainCameraTransform != null)
        {
            mainCameraTransform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }

        if (mainCam != null)
        {
            float targetFOV = normalFOV;
            if (inputHandler.SprintActive)
            {
                targetFOV = normalFOV * fovSprintMultiplier;
            }
            mainCam.fieldOfView = Mathf.SmoothDamp(mainCam.fieldOfView, targetFOV, ref fovVelocity, fovTransitionTime);
        }
    }
}