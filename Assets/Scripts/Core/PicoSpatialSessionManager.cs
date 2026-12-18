using System;
using UnityEngine;
using UnityEngine.XR;
#if PICO_XR_SDK
using Unity.XR.PXR;
#endif

namespace PicoSpatialXR.Core
{
    public class PicoSpatialSessionManager : MonoBehaviour
    {
        [Header("Passthrough & Display")]
        [SerializeField] private bool enablePassthroughOnStart = true;
        [SerializeField] private float targetRefreshRateHz = 90f;
        [SerializeField] private Color passthroughClearColor = new Color(0f, 0f, 0f, 0f);

        [Header("References")]
        [SerializeField] private Camera xrMainCamera;

        public bool IsPassthroughEnabled { get; private set; }
        public event Action<bool> OnPassthroughStateChanged;

        private void Awake()
        {
            if (xrMainCamera == null) xrMainCamera = Camera.main;
        }

        private void Start()
        {
            ConfigureDisplayRefreshRate();
            SetPassthrough(enablePassthroughOnStart);
        }

        private void OnApplicationPause(bool pauseStatus)
        {
            if (!pauseStatus && IsPassthroughEnabled) ApplyPicoPassthrough(true);
        }

        public void TogglePassthrough() => SetPassthrough(!IsPassthroughEnabled);

        public void SetPassthrough(bool enabled)
        {
            IsPassthroughEnabled = enabled;
            if (xrMainCamera != null)
            {
                xrMainCamera.clearFlags = enabled ? CameraClearFlags.SolidColor : CameraClearFlags.Skybox;
                if (enabled) xrMainCamera.backgroundColor = passthroughClearColor;
            }
            ApplyPicoPassthrough(enabled);
            OnPassthroughStateChanged?.Invoke(enabled);
        }

        private void ApplyPicoPassthrough(bool enabled)
        {
#if PICO_XR_SDK
            PXR_Boundary.EnableSeeThroughManual(enabled);
            PXR_Manager.EnableVideoSeeThrough = enabled;
#else
            Debug.Log($"[PicoSpatialSessionManager] Passthrough {(enabled ? "enabled" : "disabled")} (Editor/OpenXR fallback).");
#endif
        }

        private void ConfigureDisplayRefreshRate()
        {
#if PICO_XR_SDK
            PXR_System.SetDisplayRefreshRatesAvailable(targetRefreshRateHz);
#else
            Application.targetFrameRate = Mathf.RoundToInt(targetRefreshRateHz);
#endif
        }
    }
}
