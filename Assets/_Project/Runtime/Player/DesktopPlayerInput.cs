using UnityEngine;
using UnityEngine.InputSystem;

namespace VRMultiplayer
{
    public sealed class DesktopPlayerInput : MonoBehaviour
    {
        public Vector2 MoveInput { get; private set; }
        public float Yaw { get; private set; }
        public float Pitch { get; private set; }

        public void SetLookState(float yaw, float pitch)
        {
            Yaw = yaw;
            Pitch = pitch;
        }

        public void CaptureInput(float lookSensitivity, float maxLookPitch)
        {
            ReadMovementInput();
            ReadLookInput(lookSensitivity, maxLookPitch);
        }

        public void SetCursorLocked(bool isLocked)
        {
            Cursor.lockState = isLocked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !isLocked;
        }

        private void OnDisable()
        {
            MoveInput = Vector2.zero;
            SetCursorLocked(false);
        }

        private void ReadMovementInput()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
            {
                MoveInput = Vector2.zero;
                return;
            }

            float horizontal = 0f;
            float vertical = 0f;

            if (keyboard.aKey.isPressed)
            {
                horizontal -= 1f;
            }

            if (keyboard.dKey.isPressed)
            {
                horizontal += 1f;
            }

            if (keyboard.sKey.isPressed)
            {
                vertical -= 1f;
            }

            if (keyboard.wKey.isPressed)
            {
                vertical += 1f;
            }

            MoveInput = Vector2.ClampMagnitude(new Vector2(horizontal, vertical), 1f);
        }

        private void ReadLookInput(float lookSensitivity, float maxLookPitch)
        {
            Keyboard keyboard = Keyboard.current;
            Mouse mouse = Mouse.current;

            if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
            {
                SetCursorLocked(false);
            }

            if (mouse != null && mouse.leftButton.wasPressedThisFrame)
            {
                SetCursorLocked(true);
            }

            if (mouse == null || Cursor.lockState != CursorLockMode.Locked)
            {
                return;
            }

            Vector2 lookDelta = mouse.delta.ReadValue();
            Yaw += lookDelta.x * lookSensitivity;
            Pitch = Mathf.Clamp(Pitch - lookDelta.y * lookSensitivity, -maxLookPitch, maxLookPitch);
        }
    }
}
