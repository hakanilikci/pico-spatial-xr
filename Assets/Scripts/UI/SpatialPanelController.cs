using UnityEngine;

namespace PicoSpatialXR.UI
{
    public class SpatialPanelController : MonoBehaviour
    {
        public enum AnchorMode { HeadFollow, WorldAnchored }

        [Header("Spatial Placement")]
        [SerializeField] private Transform userHead;
        [SerializeField] private AnchorMode anchorMode = AnchorMode.HeadFollow;
        [SerializeField] private float followDistanceMeters = 1.35f;
        [SerializeField] private float verticalOffsetMeters = -0.05f;
        [SerializeField] private float positionSmoothTime = 0.22f;
        [SerializeField] private float rotationLerpSpeed = 6f;
        [SerializeField] private bool lockPitch = true;

        private Vector3 _positionVelocity;

        private void Start()
        {
            if (userHead == null && Camera.main != null) userHead = Camera.main.transform;
            SnapInFrontOfUser();
        }

        private void LateUpdate()
        {
            if (userHead == null || anchorMode != AnchorMode.HeadFollow) return;
            transform.position = Vector3.SmoothDamp(transform.position, ComputeTargetPosition(), ref _positionVelocity, positionSmoothTime);
            transform.rotation = Quaternion.Slerp(transform.rotation, ComputeFacingRotation(transform.position), Time.deltaTime * rotationLerpSpeed);
        }

        public void ToggleAnchorMode()
        {
            anchorMode = anchorMode == AnchorMode.HeadFollow ? AnchorMode.WorldAnchored : AnchorMode.HeadFollow;
            _positionVelocity = Vector3.zero;
        }

        public void SnapInFrontOfUser()
        {
            if (userHead == null) return;
            transform.position = ComputeTargetPosition();
            transform.rotation = ComputeFacingRotation(transform.position);
            _positionVelocity = Vector3.zero;
        }

        private Vector3 ComputeTargetPosition()
        {
            Vector3 forward = userHead.forward;
            if (lockPitch)
            {
                forward.y = 0f;
                forward = forward.sqrMagnitude > 0.001f ? forward.normalized : Vector3.forward;
            }
            return userHead.position + forward * followDistanceMeters + Vector3.up * verticalOffsetMeters;
        }

        private Quaternion ComputeFacingRotation(Vector3 panelPosition)
        {
            Vector3 lookDirection = panelPosition - userHead.position;
            if (lockPitch) lookDirection.y = 0f;
            return lookDirection.sqrMagnitude < 0.0001f ? transform.rotation : Quaternion.LookRotation(lookDirection.normalized, Vector3.up);
        }
    }
}
