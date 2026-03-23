using Fusion;
using UnityEngine;

namespace VRMultiplayer
{
    [RequireComponent(typeof(NetworkObject))]
    public sealed class NetworkRigAvatar : NetworkBehaviour
    {
        private const string HeadAnchorName = "Head Anchor";
        private const string LeftHandAnchorName = "Left Hand Anchor";
        private const string RightHandAnchorName = "Right Hand Anchor";
        private const string VisualsRootName = "Visuals";

        [Header("Rig")]
        [SerializeField] private Transform avatarRoot;
        [SerializeField] private Transform headAnchor;
        [SerializeField] private Transform leftHandAnchor;
        [SerializeField] private Transform rightHandAnchor;
        [SerializeField] private GameObject visualsRoot;

        [Header("Presentation")]
        [SerializeField] private bool hideLocalAvatar = MultiplayerProjectConstants.DefaultHideLocalAvatar;
        [SerializeField] private float positionSmoothing = MultiplayerProjectConstants.DefaultAvatarPositionSmoothing;
        [SerializeField] private float rotationSmoothing = MultiplayerProjectConstants.DefaultAvatarRotationSmoothing;

        [Networked] private Vector3 RootPosition { get; set; }
        [Networked] private Quaternion RootRotation { get; set; }
        [Networked] private Vector3 HeadPosition { get; set; }
        [Networked] private Quaternion HeadRotation { get; set; }
        [Networked] private Vector3 LeftHandPosition { get; set; }
        [Networked] private Quaternion LeftHandRotation { get; set; }
        [Networked] private Vector3 RightHandPosition { get; set; }
        [Networked] private Quaternion RightHandRotation { get; set; }

        private bool hasReceivedInitialPose;

        public override void Spawned()
        {
            AutoAssignMissingReferences();

            if (visualsRoot != null)
            {
                visualsRoot.SetActive(!(hideLocalAvatar && HasStateAuthority));
            }

            hasReceivedInitialPose = false;

            if (HasStateAuthority && TryGetLocalRigPose(out PlayerRigPose pose))
            {
                WritePose(pose);
                ApplyPoseImmediately(pose);
            }
        }

        public override void FixedUpdateNetwork()
        {
            if (!HasStateAuthority || !TryGetLocalRigPose(out PlayerRigPose currentPose))
            {
                return;
            }

            WritePose(currentPose);
            ApplyPoseImmediately(currentPose);
        }

        public override void Render()
        {
            if (HasStateAuthority)
            {
                return;
            }

            if (!HasValidNetworkPose())
            {
                return;
            }

            PlayerRigPose targetPose = ReadPose();

            if (!hasReceivedInitialPose)
            {
                ApplyPoseImmediately(targetPose);
                hasReceivedInitialPose = true;
                return;
            }

            float positionBlend = Mathf.Clamp01(Time.deltaTime * positionSmoothing);
            float rotationBlend = Mathf.Clamp01(Time.deltaTime * rotationSmoothing);
            SmoothTowardsPose(targetPose, positionBlend, rotationBlend);
        }

        private bool TryGetLocalRigPose(out PlayerRigPose pose)
        {
            LocalRigPoseSource localRigPoseSource = LocalRigPoseSource.Active;

            if (localRigPoseSource == null)
            {
                pose = default;
                return false;
            }

            return localRigPoseSource.TryCapturePose(out pose);
        }

        private void WritePose(PlayerRigPose pose)
        {
            RootPosition = pose.RootPosition;
            RootRotation = pose.RootRotation;
            HeadPosition = pose.HeadPosition;
            HeadRotation = pose.HeadRotation;
            LeftHandPosition = pose.LeftHandPosition;
            LeftHandRotation = pose.LeftHandRotation;
            RightHandPosition = pose.RightHandPosition;
            RightHandRotation = pose.RightHandRotation;
        }

        private PlayerRigPose ReadPose()
        {
            return new PlayerRigPose(
                RootPosition,
                RootRotation,
                HeadPosition,
                HeadRotation,
                LeftHandPosition,
                LeftHandRotation,
                RightHandPosition,
                RightHandRotation);
        }

        private void ApplyPoseImmediately(PlayerRigPose pose)
        {
            if (avatarRoot != null)
            {
                avatarRoot.SetPositionAndRotation(pose.RootPosition, pose.RootRotation);
            }

            if (headAnchor != null)
            {
                headAnchor.SetPositionAndRotation(pose.HeadPosition, pose.HeadRotation);
            }

            if (leftHandAnchor != null)
            {
                leftHandAnchor.SetPositionAndRotation(pose.LeftHandPosition, pose.LeftHandRotation);
            }

            if (rightHandAnchor != null)
            {
                rightHandAnchor.SetPositionAndRotation(pose.RightHandPosition, pose.RightHandRotation);
            }
        }

        private void SmoothTowardsPose(PlayerRigPose pose, float positionBlend, float rotationBlend)
        {
            if (avatarRoot != null)
            {
                avatarRoot.position = Vector3.Lerp(avatarRoot.position, pose.RootPosition, positionBlend);
                avatarRoot.rotation = Quaternion.Slerp(avatarRoot.rotation, pose.RootRotation, rotationBlend);
            }

            if (headAnchor != null)
            {
                headAnchor.position = Vector3.Lerp(headAnchor.position, pose.HeadPosition, positionBlend);
                headAnchor.rotation = Quaternion.Slerp(headAnchor.rotation, pose.HeadRotation, rotationBlend);
            }

            if (leftHandAnchor != null)
            {
                leftHandAnchor.position = Vector3.Lerp(leftHandAnchor.position, pose.LeftHandPosition, positionBlend);
                leftHandAnchor.rotation = Quaternion.Slerp(leftHandAnchor.rotation, pose.LeftHandRotation, rotationBlend);
            }

            if (rightHandAnchor != null)
            {
                rightHandAnchor.position = Vector3.Lerp(rightHandAnchor.position, pose.RightHandPosition, positionBlend);
                rightHandAnchor.rotation = Quaternion.Slerp(rightHandAnchor.rotation, pose.RightHandRotation, rotationBlend);
            }
        }

        private bool HasValidNetworkPose()
        {
            return RootRotation != default &&
                   HeadRotation != default &&
                   LeftHandRotation != default &&
                   RightHandRotation != default;
        }

        private void AutoAssignMissingReferences()
        {
            avatarRoot ??= transform;
            headAnchor ??= transform.Find(HeadAnchorName);
            leftHandAnchor ??= transform.Find(LeftHandAnchorName);
            rightHandAnchor ??= transform.Find(RightHandAnchorName);

            if (visualsRoot == null)
            {
                Transform visualsTransform = transform.Find(VisualsRootName);
                visualsRoot = visualsTransform != null ? visualsTransform.gameObject : null;
            }
        }
    }
}
