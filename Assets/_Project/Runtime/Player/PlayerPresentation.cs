using UnityEngine;

namespace VRMultiplayer
{
    public sealed class PlayerPresentation : MonoBehaviour
    {
        [SerializeField] private Transform cameraPivot;
        [SerializeField] private Camera localCamera;
        [SerializeField] private AudioListener localAudioListener;
        [SerializeField] private GameObject visualsRoot;

        public void SetCameraHeight(float cameraHeight)
        {
            if (cameraPivot != null)
            {
                cameraPivot.localPosition = new Vector3(0f, cameraHeight, 0f);
            }
        }

        public void ApplyLookPitch(float pitch)
        {
            if (cameraPivot != null)
            {
                cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
            }
        }

        public void SetLocalPlayerPresentation(bool isLocalPlayer)
        {
            if (localCamera != null)
            {
                localCamera.enabled = isLocalPlayer;
            }

            if (localAudioListener != null)
            {
                localAudioListener.enabled = isLocalPlayer;
            }

            if (visualsRoot != null)
            {
                visualsRoot.SetActive(!isLocalPlayer);
            }
        }
    }
}
