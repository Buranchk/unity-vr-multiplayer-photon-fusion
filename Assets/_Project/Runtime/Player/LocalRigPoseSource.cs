using UnityEngine;

namespace VRMultiplayer
{
    public sealed class LocalRigPoseSource : MonoBehaviour
    {
        private const string HeadTransformPath = "Camera Offset/Main Camera";
        private const string LeftHandTransformPath = "Left Controller";
        private const string RightHandTransformPath = "Right Controller";

        [SerializeField] private Transform rigRoot;
        [SerializeField] private Transform headTransform;
        [SerializeField] private Transform leftHandTransform;
        [SerializeField] private Transform rightHandTransform;

        public static LocalRigPoseSource Active { get; private set; }

        public Transform RigRoot => rigRoot;
        public Transform HeadTransform => headTransform;
        public Transform LeftHandTransform => leftHandTransform;
        public Transform RightHandTransform => rightHandTransform;

        public bool IsConfigured =>
            rigRoot != null &&
            headTransform != null &&
            leftHandTransform != null &&
            rightHandTransform != null;

        public bool TryCapturePose(out PlayerRigPose pose)
        {
            if (!IsConfigured)
            {
                pose = default;
                return false;
            }

            pose = new PlayerRigPose(
                rigRoot.position,
                rigRoot.rotation,
                headTransform.position,
                headTransform.rotation,
                leftHandTransform.position,
                leftHandTransform.rotation,
                rightHandTransform.position,
                rightHandTransform.rotation);

            return true;
        }

        public void MoveRigToSpawnPose(Vector3 position, Quaternion rotation)
        {
            if (rigRoot == null)
            {
                return;
            }

            rigRoot.SetPositionAndRotation(position, rotation);
        }

        private void OnEnable()
        {
            Active = this;
        }

        private void OnDisable()
        {
            if (Active == this)
            {
                Active = null;
            }
        }

        private void Reset()
        {
            TryResolveFromDefaultXrRigHierarchy();
        }

        private void OnValidate()
        {
            if (!Application.isPlaying)
            {
                TryResolveFromDefaultXrRigHierarchy();
            }
        }

        private void TryResolveFromDefaultXrRigHierarchy()
        {
            rigRoot ??= transform;
            headTransform ??= transform.Find(HeadTransformPath);
            leftHandTransform ??= transform.Find(LeftHandTransformPath);
            rightHandTransform ??= transform.Find(RightHandTransformPath);
        }
    }
}
