using UnityEngine;
using UnityEngine.Events;

namespace PicoSpatialXR.Interaction
{
    public class SpatialPinchInteractable : MonoBehaviour
    {
        [Header("Visual Feedback")]
        [SerializeField] private Renderer targetRenderer;
        [SerializeField] private Color idleColor = new Color(0.16f, 0.20f, 0.28f, 0.92f);
        [SerializeField] private Color hoverColor = new Color(0.24f, 0.52f, 0.96f, 0.96f);
        [SerializeField] private Color activeColor = new Color(0.18f, 0.80f, 0.56f, 1.0f);
        [SerializeField] private float hoverScaleMultiplier = 1.04f;
        [SerializeField] private float scaleLerpSpeed = 12f;

        [Header("Events")]
        public UnityEvent onHoverEntered;
        public UnityEvent onHoverExited;
        public UnityEvent onPinchActivated;

        private Vector3 _baseScale;
        private Vector3 _targetScale;
        private MaterialPropertyBlock _propertyBlock;
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        private void Awake()
        {
            _baseScale = transform.localScale;
            _targetScale = _baseScale;
            _propertyBlock = new MaterialPropertyBlock();
            if (targetRenderer == null) targetRenderer = GetComponentInChildren<Renderer>();
            ApplyColor(idleColor);
        }

        private void Update()
        {
            transform.localScale = Vector3.Lerp(transform.localScale, _targetScale, Time.deltaTime * scaleLerpSpeed);
        }

        public void HandleHoverEnter()
        {
            _targetScale = _baseScale * hoverScaleMultiplier;
            ApplyColor(hoverColor);
            onHoverEntered?.Invoke();
        }

        public void HandleHoverExit()
        {
            _targetScale = _baseScale;
            ApplyColor(idleColor);
            onHoverExited?.Invoke();
        }

        public void HandlePinchActivate()
        {
            ApplyColor(activeColor);
            onPinchActivated?.Invoke();
        }

        private void ApplyColor(Color color)
        {
            if (targetRenderer == null) return;
            targetRenderer.GetPropertyBlock(_propertyBlock);
            _propertyBlock.SetColor(BaseColorId, color);
            targetRenderer.SetPropertyBlock(_propertyBlock);
        }
    }
}
