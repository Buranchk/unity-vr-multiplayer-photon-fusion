namespace VRMultiplayer
{
    public static class MultiplayerProjectConstants
    {
        public const bool EnableRunInBackground = true;

        public const int MinSupportedPlayers = 2;
        public const int MaxSupportedPlayers = 4;
        public const int DefaultMaxPlayers = 4;

        public const float MinimumMoveValue = 0.01f;
        public const float MinimumLookSensitivity = 0.001f;
        public const float MinimumCameraHeight = 0.1f;
        public const float MinimumLookPitch = 1f;
        public const float MaximumLookPitch = 89f;

        public const float DefaultMoveSpeed = 4.5f;
        public const float DefaultMoveAcceleration = 24f;
        public const float DefaultMoveBraking = 28f;
        public const float DefaultRotationSharpness = 20f;
        public const float DefaultLookSensitivity = 0.12f;
        public const float DefaultCameraHeight = 1.6f;
        public const float DefaultMaxLookPitch = 80f;
        public const bool DefaultHideLocalAvatar = true;
        public const float DefaultAvatarPositionSmoothing = 18f;
        public const float DefaultAvatarRotationSmoothing = 18f;

        public const float DefaultCharacterHeight = 1.8f;
        public const float DefaultCharacterRadius = 0.35f;

        public const string DefaultSessionName = "vr-shared-room";
        public const string DefaultRunnerName = "Fusion Runner";
        public const string DefaultConnectionStatus = "Disconnected";

        public const float HudReferenceWidth = 1920f;
        public const float HudReferenceHeight = 1080f;
        public const float HudPadding = 20f;
        public const float HudLineHeight = 30f;
        public const float HudWidth = 460f;
        public const float HudHeight = 90f;
        public const float HudFontSize = 24f;
    }
}
