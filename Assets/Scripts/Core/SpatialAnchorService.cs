using System;
using System.Collections.Generic;
using UnityEngine;
#if PICO_XR_SDK
using Unity.XR.PXR;
#endif

namespace PicoSpatialXR.Core
{
    public class SpatialAnchorService : MonoBehaviour
    {
        private readonly Dictionary<ulong, Transform> _trackedAnchors = new Dictionary<ulong, Transform>();
        private ulong _fallbackHandleCounter = 1;

        public event Action<ulong, Pose> OnAnchorCreated;
        public event Action<ulong> OnAnchorRemoved;

        public void CreateAnchorFor(Transform target)
        {
            if (target == null) return;
            Pose pose = new Pose(target.position, target.rotation);
#if PICO_XR_SDK
            PXR_MixedReality.CreateSpatialAnchor(pose.position, pose.rotation, out ulong taskId);
            _trackedAnchors[taskId] = target;
            OnAnchorCreated?.Invoke(taskId, pose);
#else
            ulong handle = _fallbackHandleCounter++;
            _trackedAnchors[handle] = target;
            OnAnchorCreated?.Invoke(handle, pose);
#endif
        }

        public bool RemoveAnchor(ulong anchorHandle)
        {
            if (!_trackedAnchors.Remove(anchorHandle)) return false;
#if PICO_XR_SDK
            PXR_MixedReality.DestroyAnchor(anchorHandle);
#endif
            OnAnchorRemoved?.Invoke(anchorHandle);
            return true;
        }

        public int ActiveAnchorCount => _trackedAnchors.Count;
    }
}
