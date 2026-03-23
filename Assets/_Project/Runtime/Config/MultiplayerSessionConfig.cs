using Fusion;
using UnityEngine;

namespace VRMultiplayer
{
    [CreateAssetMenu(fileName = "MultiplayerSessionConfig", menuName = "VR Multiplayer/Session Config")]
    public sealed class MultiplayerSessionConfig : ScriptableObject
    {
        [Header("Connection")]
        [SerializeField] private string sessionName = MultiplayerProjectConstants.DefaultSessionName;
        [SerializeField] private string runnerObjectName = MultiplayerProjectConstants.DefaultRunnerName;
        [SerializeField] private GameMode gameMode = GameMode.Shared;
        [SerializeField] private int maxPlayers = MultiplayerProjectConstants.DefaultMaxPlayers;
        [SerializeField] private bool autoConnectOnStart = true;

        [Header("Player")]
        [SerializeField] private NetworkObject playerAvatarPrefab;

        [Header("Movement")]
        [SerializeField] private float moveSpeed = MultiplayerProjectConstants.DefaultMoveSpeed;
        [SerializeField] private float moveAcceleration = MultiplayerProjectConstants.DefaultMoveAcceleration;
        [SerializeField] private float moveBraking = MultiplayerProjectConstants.DefaultMoveBraking;
        [SerializeField] private float rotationSharpness = MultiplayerProjectConstants.DefaultRotationSharpness;
        [SerializeField] private float lookSensitivity = MultiplayerProjectConstants.DefaultLookSensitivity;
        [SerializeField] private float cameraHeight = MultiplayerProjectConstants.DefaultCameraHeight;
        [SerializeField] private float maxLookPitch = MultiplayerProjectConstants.DefaultMaxLookPitch;

        public string SessionName => string.IsNullOrWhiteSpace(sessionName) ? MultiplayerProjectConstants.DefaultSessionName : sessionName;
        public string RunnerObjectName => string.IsNullOrWhiteSpace(runnerObjectName) ? MultiplayerProjectConstants.DefaultRunnerName : runnerObjectName;
        public GameMode GameMode => gameMode;
        public int MaxPlayers => Mathf.Clamp(maxPlayers, MultiplayerProjectConstants.MinSupportedPlayers, MultiplayerProjectConstants.MaxSupportedPlayers);
        public bool AutoConnectOnStart => autoConnectOnStart;
        public NetworkObject PlayerAvatarPrefab => playerAvatarPrefab;
        public float MoveSpeed => moveSpeed > 0f ? moveSpeed : MultiplayerProjectConstants.DefaultMoveSpeed;
        public float MoveAcceleration => moveAcceleration > 0f ? moveAcceleration : MultiplayerProjectConstants.DefaultMoveAcceleration;
        public float MoveBraking => moveBraking > 0f ? moveBraking : MultiplayerProjectConstants.DefaultMoveBraking;
        public float RotationSharpness => rotationSharpness > 0f ? rotationSharpness : MultiplayerProjectConstants.DefaultRotationSharpness;
        public float LookSensitivity => lookSensitivity > 0f ? lookSensitivity : MultiplayerProjectConstants.DefaultLookSensitivity;
        public float CameraHeight => cameraHeight > 0f ? cameraHeight : MultiplayerProjectConstants.DefaultCameraHeight;
        public float MaxLookPitch => maxLookPitch > 0f ? maxLookPitch : MultiplayerProjectConstants.DefaultMaxLookPitch;

        public void ApplyEditorDefaults(NetworkObject avatarPrefab)
        {
            if (string.IsNullOrWhiteSpace(sessionName))
            {
                sessionName = MultiplayerProjectConstants.DefaultSessionName;
            }

            if (string.IsNullOrWhiteSpace(runnerObjectName))
            {
                runnerObjectName = MultiplayerProjectConstants.DefaultRunnerName;
            }

            gameMode = GameMode.Shared;
            maxPlayers = Mathf.Clamp(maxPlayers, MultiplayerProjectConstants.MinSupportedPlayers, MultiplayerProjectConstants.MaxSupportedPlayers);
            moveSpeed = Mathf.Max(moveSpeed, MultiplayerProjectConstants.MinimumMoveValue);
            moveAcceleration = Mathf.Max(moveAcceleration, MultiplayerProjectConstants.MinimumMoveValue);
            moveBraking = Mathf.Max(moveBraking, MultiplayerProjectConstants.MinimumMoveValue);
            rotationSharpness = Mathf.Max(rotationSharpness, MultiplayerProjectConstants.MinimumMoveValue);
            lookSensitivity = Mathf.Max(lookSensitivity, MultiplayerProjectConstants.MinimumLookSensitivity);
            cameraHeight = Mathf.Max(cameraHeight, MultiplayerProjectConstants.MinimumCameraHeight);
            maxLookPitch = Mathf.Clamp(maxLookPitch, MultiplayerProjectConstants.MinimumLookPitch, MultiplayerProjectConstants.MaximumLookPitch);

            if (avatarPrefab != null)
            {
                playerAvatarPrefab = avatarPrefab;
            }
        }

        private void OnValidate()
        {
            if (string.IsNullOrWhiteSpace(sessionName))
            {
                sessionName = MultiplayerProjectConstants.DefaultSessionName;
            }

            if (string.IsNullOrWhiteSpace(runnerObjectName))
            {
                runnerObjectName = MultiplayerProjectConstants.DefaultRunnerName;
            }

            maxPlayers = Mathf.Clamp(maxPlayers, MultiplayerProjectConstants.MinSupportedPlayers, MultiplayerProjectConstants.MaxSupportedPlayers);
            moveSpeed = Mathf.Max(moveSpeed, MultiplayerProjectConstants.MinimumMoveValue);
            moveAcceleration = Mathf.Max(moveAcceleration, MultiplayerProjectConstants.MinimumMoveValue);
            moveBraking = Mathf.Max(moveBraking, MultiplayerProjectConstants.MinimumMoveValue);
            rotationSharpness = Mathf.Max(rotationSharpness, MultiplayerProjectConstants.MinimumMoveValue);
            lookSensitivity = Mathf.Max(lookSensitivity, MultiplayerProjectConstants.MinimumLookSensitivity);
            cameraHeight = Mathf.Max(cameraHeight, MultiplayerProjectConstants.MinimumCameraHeight);
            maxLookPitch = Mathf.Clamp(maxLookPitch, MultiplayerProjectConstants.MinimumLookPitch, MultiplayerProjectConstants.MaximumLookPitch);
        }
    }
}
