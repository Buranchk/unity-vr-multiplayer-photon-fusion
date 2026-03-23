using UnityEngine;

namespace VRMultiplayer
{
    public readonly struct PlayerRigPose
    {
        public PlayerRigPose(
            Vector3 rootPosition,
            Quaternion rootRotation,
            Vector3 headPosition,
            Quaternion headRotation,
            Vector3 leftHandPosition,
            Quaternion leftHandRotation,
            Vector3 rightHandPosition,
            Quaternion rightHandRotation)
        {
            RootPosition = rootPosition;
            RootRotation = rootRotation;
            HeadPosition = headPosition;
            HeadRotation = headRotation;
            LeftHandPosition = leftHandPosition;
            LeftHandRotation = leftHandRotation;
            RightHandPosition = rightHandPosition;
            RightHandRotation = rightHandRotation;
        }

        public Vector3 RootPosition { get; }
        public Quaternion RootRotation { get; }
        public Vector3 HeadPosition { get; }
        public Quaternion HeadRotation { get; }
        public Vector3 LeftHandPosition { get; }
        public Quaternion LeftHandRotation { get; }
        public Vector3 RightHandPosition { get; }
        public Quaternion RightHandRotation { get; }
    }
}
