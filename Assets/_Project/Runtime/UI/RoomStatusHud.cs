using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace VRMultiplayer
{
    public sealed class RoomStatusHud : MonoBehaviour
    {
        [SerializeField] private TMP_Text connectionStatusText;
        [SerializeField] private TMP_Text playerCountText;

        public static RoomStatusHud CreateRuntimeHud()
        {
            RoomStatusHud existingHud = FindAnyObjectByType<RoomStatusHud>();
            if (existingHud != null)
            {
                return existingHud;
            }

            GameObject canvasObject = new GameObject("Room Status HUD");
            Canvas canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            CanvasScaler canvasScaler = canvasObject.AddComponent<CanvasScaler>();
            canvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            canvasScaler.referenceResolution = new Vector2(
                MultiplayerProjectConstants.HudReferenceWidth,
                MultiplayerProjectConstants.HudReferenceHeight);

            canvasObject.AddComponent<GraphicRaycaster>();

            RoomStatusHud hud = canvasObject.AddComponent<RoomStatusHud>();

            TMP_Text statusText = CreateLabel(canvas.transform, "Connection Status", new Vector2(MultiplayerProjectConstants.HudPadding, -MultiplayerProjectConstants.HudPadding));
            TMP_Text countText = CreateLabel(canvas.transform, "Player Count", new Vector2(MultiplayerProjectConstants.HudPadding, -(MultiplayerProjectConstants.HudPadding + MultiplayerProjectConstants.HudLineHeight)));

            hud.connectionStatusText = statusText;
            hud.playerCountText = countText;
            hud.SetConnectionStatus(MultiplayerProjectConstants.DefaultConnectionStatus);
            hud.SetPlayerCount(0, MultiplayerProjectConstants.DefaultMaxPlayers);

            return hud;
        }

        public void SetConnectionStatus(string status)
        {
            if (connectionStatusText != null)
            {
                connectionStatusText.text = $"Status: {status}";
            }
        }

        public void SetPlayerCount(int currentPlayers, int maxPlayers)
        {
            if (playerCountText != null)
            {
                playerCountText.text = $"Players: {currentPlayers}/{maxPlayers}";
            }
        }

        private static TMP_Text CreateLabel(Transform parent, string objectName, Vector2 anchoredPosition)
        {
            GameObject labelObject = new GameObject(objectName);
            labelObject.transform.SetParent(parent, false);

            RectTransform rectTransform = labelObject.AddComponent<RectTransform>();
            rectTransform.anchorMin = new Vector2(0f, 1f);
            rectTransform.anchorMax = new Vector2(0f, 1f);
            rectTransform.pivot = new Vector2(0f, 1f);
            rectTransform.sizeDelta = new Vector2(MultiplayerProjectConstants.HudWidth, MultiplayerProjectConstants.HudHeight);
            rectTransform.anchoredPosition = anchoredPosition;

            TextMeshProUGUI text = labelObject.AddComponent<TextMeshProUGUI>();
            text.fontSize = MultiplayerProjectConstants.HudFontSize;
            text.alignment = TextAlignmentOptions.TopLeft;
            text.color = Color.white;

            if (TMP_Settings.defaultFontAsset != null)
            {
                text.font = TMP_Settings.defaultFontAsset;
            }

            return text;
        }
    }
}
