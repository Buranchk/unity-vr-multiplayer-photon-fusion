using Fusion;
using Photon.Voice.Fusion;
using UnityEngine;

namespace VRMultiplayer
{
    [RequireComponent(typeof(CharacterController))]
    [RequireComponent(typeof(NetworkCharacterController))]
    [RequireComponent(typeof(VoiceNetworkObject))]
    [RequireComponent(typeof(DesktopPlayerInput))]
    [RequireComponent(typeof(PlayerPresentation))]
    public sealed class SimpleNetworkPlayer : NetworkBehaviour
    {
        [SerializeField] private MultiplayerSessionConfig sessionConfig;
        [SerializeField] private DesktopPlayerInput inputSource;
        [SerializeField] private PlayerPresentation presentation;

        private CharacterController characterController;
        private NetworkCharacterController networkCharacterController;

        public override void Spawned()
        {
            CacheComponentReferences();
            ResolveSessionConfig();
            ApplyMovementSettings();

            if (inputSource != null)
            {
                inputSource.SetLookState(transform.eulerAngles.y, 0f);

                if (HasStateAuthority)
                {
                    inputSource.SetCursorLocked(true);
                }
            }

            if (presentation != null)
            {
                presentation.SetLocalPlayerPresentation(HasStateAuthority);
                presentation.ApplyLookPitch(0f);
            }
        }

        private void Update()
        {
            if (!HasStateAuthority || inputSource == null)
            {
                return;
            }

            inputSource.CaptureInput(GetLookSensitivity(), GetMaxLookPitch());
        }

        private void LateUpdate()
        {
            if (!HasStateAuthority || presentation == null || inputSource == null)
            {
                return;
            }

            presentation.ApplyLookPitch(inputSource.Pitch);
        }

        public override void FixedUpdateNetwork()
        {
            if (!HasStateAuthority || inputSource == null || networkCharacterController == null)
            {
                return;
            }

            Quaternion targetRotation = Quaternion.Euler(0f, inputSource.Yaw, 0f);
            float rotationSharpness = sessionConfig != null
                ? sessionConfig.RotationSharpness
                : MultiplayerProjectConstants.DefaultRotationSharpness;

            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSharpness * Runner.DeltaTime);

            Vector2 moveInput = inputSource.MoveInput;
            Vector3 moveDirection = Quaternion.Euler(0f, inputSource.Yaw, 0f) * new Vector3(moveInput.x, 0f, moveInput.y);
            networkCharacterController.Move(moveDirection);
        }

        private void CacheComponentReferences()
        {
            characterController = GetComponent<CharacterController>();
            networkCharacterController = GetComponent<NetworkCharacterController>();

            if (inputSource == null)
            {
                inputSource = GetComponent<DesktopPlayerInput>();
            }

            if (presentation == null)
            {
                presentation = GetComponent<PlayerPresentation>();
            }
        }

        private void ResolveSessionConfig()
        {
            if (sessionConfig != null)
            {
                return;
            }

            NetworkConnectionManager connectionManager = FindAnyObjectByType<NetworkConnectionManager>();
            sessionConfig = connectionManager != null ? connectionManager.SessionConfig : null;
        }

        private void ApplyMovementSettings()
        {
            if (networkCharacterController != null)
            {
                networkCharacterController.maxSpeed = sessionConfig != null ? sessionConfig.MoveSpeed : MultiplayerProjectConstants.DefaultMoveSpeed;
                networkCharacterController.acceleration = sessionConfig != null ? sessionConfig.MoveAcceleration : MultiplayerProjectConstants.DefaultMoveAcceleration;
                networkCharacterController.braking = sessionConfig != null ? sessionConfig.MoveBraking : MultiplayerProjectConstants.DefaultMoveBraking;
                networkCharacterController.rotationSpeed = 0f;
            }

            if (characterController != null)
            {
                characterController.height = MultiplayerProjectConstants.DefaultCharacterHeight;
                characterController.radius = MultiplayerProjectConstants.DefaultCharacterRadius;
                characterController.center = new Vector3(0f, MultiplayerProjectConstants.DefaultCharacterHeight * 0.5f, 0f);
            }

            if (presentation != null)
            {
                float cameraHeight = sessionConfig != null ? sessionConfig.CameraHeight : MultiplayerProjectConstants.DefaultCameraHeight;
                presentation.SetCameraHeight(cameraHeight);
            }
        }

        private float GetLookSensitivity()
        {
            return sessionConfig != null ? sessionConfig.LookSensitivity : MultiplayerProjectConstants.DefaultLookSensitivity;
        }

        private float GetMaxLookPitch()
        {
            return sessionConfig != null ? sessionConfig.MaxLookPitch : MultiplayerProjectConstants.DefaultMaxLookPitch;
        }
    }
}
