using DreamSquad.Player.Controls;
using UnityEngine;

namespace DreamSquad.Player.Hands
{
    public class HandsMovement : MonoBehaviour
    {
        [SerializeField] private float _positionMultiplier = 1.2f;
        [SerializeField] private float _rotationMultiplier = 1.5f;
        [SerializeField] private float _swayAmount = 0.02f;
        [SerializeField] private float _maxSwayAmount = 0.06f;
        [SerializeField] private float _swaySmoothAmount = 6f;

        [SerializeField] private Transform _sensorOrigin;
        [SerializeField] private float _sensorDistance = 0.6f;
        [SerializeField] private LayerMask _obstacleLayer;
        [SerializeField] private Vector3 _loweredPositionOffset = new Vector3(0, -0.4f, -0.2f);
        [SerializeField] private Vector3 _loweredRotationOffset = new Vector3(50f, 0, 0);

        private Vector3 _initialPosition;
        private Quaternion _initialRotation;

        private Vector3 _targetHeadPosOffset;
        private Vector3 _targetHeadRotOffset;

        private PlayerInputs _inputs;

        private void Start()
        {
            _initialPosition = transform.localPosition;
            _initialRotation = transform.localRotation;
        }

        public void SetInputs(PlayerInputs inputs)
        {
            _inputs = inputs;
        }

        public void SyncWithHead(Vector3 headPosOffset, Vector3 headRotOffset)
        {
            _targetHeadPosOffset = headPosOffset * _positionMultiplier;
            _targetHeadRotOffset = headRotOffset * _rotationMultiplier;
        }

        private void Update()
        {
            if (_inputs == null) return;

            float mouseX = Mathf.Clamp(-_inputs.AimEulerAngles.x * _swayAmount, -_maxSwayAmount, _maxSwayAmount);
            float mouseY = Mathf.Clamp(-_inputs.AimEulerAngles.y * _swayAmount, -_maxSwayAmount, _maxSwayAmount);
            Vector3 swayPosition = new Vector3(mouseX, mouseY, 0);

            Vector3 targetPosition = _initialPosition + _targetHeadPosOffset + swayPosition;
            Quaternion targetRotation = _initialRotation * Quaternion.Euler(_targetHeadRotOffset);

            if (_sensorOrigin != null)
            {
                if (Physics.SphereCast(_sensorOrigin.position, 0.15f, _sensorOrigin.forward, out RaycastHit hit, _sensorDistance, _obstacleLayer))
                {
                    float obstacleProximity = 1f - (hit.distance / _sensorDistance);

                    targetPosition = Vector3.Lerp(targetPosition, _initialPosition + _loweredPositionOffset, obstacleProximity);
                    targetRotation = Quaternion.Slerp(targetRotation, _initialRotation * Quaternion.Euler(_loweredRotationOffset), obstacleProximity);
                }
            }

            transform.localPosition = Vector3.Lerp(transform.localPosition, targetPosition, Time.deltaTime * _swaySmoothAmount);
            transform.localRotation = Quaternion.Slerp(transform.localRotation, targetRotation, Time.deltaTime * _swaySmoothAmount);
        }
    }
}