using DreamSquad.Player;
using UnityEngine;

namespace DreamSquad.Game.Interactions.Keys
{
    public class KeyProximityGlow : MonoBehaviour
    {
        [Header("Дистанция")]
        [SerializeField] private float _glowDistance = 5f;
        [SerializeField] private float _fadeSpeed = 5f;

        [Header("Свет (Point Light на ключе, необязательно)")]
        [SerializeField] private Light _pointLight;
        [SerializeField] private float _maxLightIntensity = 2f;

        [Header("Свечение материала (Emission, необязательно)")]
        [SerializeField] private Renderer _keyRenderer;
        [SerializeField, ColorUsage(true, true)] private Color _emissionColor = Color.yellow * 2f;

        private Transform _player;
        private Material _materialInstance;
        private int _handsLayer;
        private float _currentFactor;

        private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");
        private static readonly int EmissiveColorHdrpId = Shader.PropertyToID("_EmissiveColor");

        private void Awake()
        {
            _handsLayer = LayerMask.NameToLayer("Hands");

            if (_pointLight != null)
                _pointLight.intensity = 0f;

            if (_keyRenderer == null)
                _keyRenderer = GetComponentInChildren<Renderer>();

            if (_keyRenderer != null)
            {
                _materialInstance = _keyRenderer.material;
                _materialInstance.EnableKeyword("_EMISSION");
                ApplyEmission(0f);
            }
        }

        private void Start()
        {
            var playerController = FindFirstObjectByType<PlayerController>();
            if (playerController != null)
                _player = playerController.transform;
        }

        private void Update()
        {
            if (_player == null) return;

            bool isInHands = gameObject.layer == _handsLayer;

            float targetFactor = 0f;
            if (!isInHands)
            {
                float dist = Vector3.Distance(transform.position, _player.position);
                if (dist < _glowDistance)
                {
                    targetFactor = 1f - (dist / _glowDistance);
                }
            }

            _currentFactor = Mathf.MoveTowards(_currentFactor, targetFactor, _fadeSpeed * Time.deltaTime);

            if (_pointLight != null)
                _pointLight.intensity = _maxLightIntensity * _currentFactor;

            if (_materialInstance != null)
                ApplyEmission(_currentFactor);
        }

        private void ApplyEmission(float factor)
        {
            Color c = _emissionColor * factor;
            if (_materialInstance.HasProperty(EmissiveColorHdrpId))
                _materialInstance.SetColor(EmissiveColorHdrpId, c);
            if (_materialInstance.HasProperty(EmissionColorId))
                _materialInstance.SetColor(EmissionColorId, c);
        }
    }
}