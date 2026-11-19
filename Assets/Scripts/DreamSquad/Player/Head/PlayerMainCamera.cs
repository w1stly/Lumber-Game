using System;
using System.Collections;
using UnityEngine;

namespace DreamSquad.Player.Head
{
    public class PlayerMainCamera : PlayerCamera<PlayerMainCamera>
    {
        [SerializeField] private float _bobFrequency = 1.5f;
        [SerializeField] private float _bobHeight = 0.05f;
        [SerializeField] private float _bobSideMovement = 0.02f;
        [SerializeField] private float _bobSwayAngle = 0.5f;
        [SerializeField] private float _strideSpeedLengthen = 0.2f;
        [SerializeField] private float _heightSpeedMultiplier = 0.1f;

        [SerializeField] private float _breathingFrequency = 0.5f;
        [SerializeField] private float _breathingAmplitude = 0.02f;
        [SerializeField] private float _headBobFadeSpeed = 5f;

        [Header("Wake Up Animation")]
        [SerializeField] private float _wakeUpDuration = 2.5f;
        [SerializeField] private float _bedHeightOffset = 1.2f;
        [SerializeField] private float _bedTiltAngle = 75f;
        [SerializeField] private float _minWakeUpHeightAboveFloor = 0.3f;

        public event Action<Vector3, Vector3> OnHeadMovementUpdated;
        public event Action OnFootstep;
        public event Action OnWakeUpComplete;

        private const float EPSILON = 0.0001f;
        private Transform _playerTransform;

        private Vector3 _originalLocalPos;
        private Vector3 _prevPosition;
        private Vector3 _currentVelocity;

        private float _headBobCycle;
        private float _headBobFade;
        private float _breathingTime;

        private bool _isAnimating = false;

        public override void Init(PlayerController playerController)
        {
            base.Init(playerController);
            _playerTransform = playerController.transform;
            _originalLocalPos = transform.localPosition;

            if (_playerTransform != null)
                _prevPosition = _playerTransform.position;
        }

        private void OnDisable()
        {
            _isAnimating = false;
        }

        private void LateUpdate()
        {
            if (!IsActive || Time.deltaTime <= 0f || _playerTransform == null) return;

            UpdateVelocity();

            if (!_isAnimating)
            {
                ApplyHeadBobAndPosition();
            }

            _prevPosition = _playerTransform.position;
        }

        private void UpdateVelocity()
        {
            float dt = Mathf.Max(Time.deltaTime, EPSILON);
            Vector3 rawVelocity = (_playerTransform.position - _prevPosition) / dt;

            if (!IsValidVector(rawVelocity)) rawVelocity = Vector3.zero;

            _currentVelocity = rawVelocity;
        }

        private void ApplyHeadBobAndPosition()
        {
            float flatVelocity = new Vector3(_currentVelocity.x, 0f, _currentVelocity.z).magnitude;

            float bobFrequency = Mathf.Max(_bobFrequency, EPSILON);
            float strideLengthen = Mathf.Max(1f + flatVelocity * _strideSpeedLengthen, EPSILON);
            float previousCycle = _headBobCycle;

            _headBobCycle += (flatVelocity / strideLengthen) * (Time.deltaTime / bobFrequency);

            float sineCycle = Mathf.Sin(_headBobCycle * Mathf.PI * 2f);
            float bobFactor = -(sineCycle * sineCycle);
            float bobSwayFactor = Mathf.Sin(_headBobCycle * Mathf.PI * 2f + Mathf.PI * 0.5f);

            _headBobFade = Mathf.Lerp(_headBobFade, flatVelocity > 0.1f ? 1f : 0f, Time.deltaTime * _headBobFadeSpeed);
            float speedHeightFactor = 1f + Mathf.Clamp(flatVelocity * _heightSpeedMultiplier, 0f, 0.5f);

            _breathingTime += Time.deltaTime * _breathingFrequency * Mathf.PI * 2f;
            float breathY = Mathf.Sin(_breathingTime) * _breathingAmplitude;
            float breathX = Mathf.Sin(_breathingTime * 0.5f) * _breathingAmplitude * 0.4f;

            Vector3 positionOffset = new Vector3(
                (-_bobSideMovement * bobSwayFactor) + breathX,
                (bobFactor * _bobHeight * _headBobFade * speedHeightFactor) + breathY,
                0f);

            Vector3 rotationOffset = new Vector3(0f, 0f, bobSwayFactor * _bobSwayAngle * _headBobFade);

            Vector3 finalPos = _originalLocalPos + positionOffset;

            if (IsValidVector(finalPos)) transform.localPosition = finalPos;
            else transform.localPosition = _originalLocalPos;

            if (IsValidVector(rotationOffset)) transform.localRotation = Quaternion.Euler(rotationOffset);

            OnHeadMovementUpdated?.Invoke(positionOffset, rotationOffset);
            TriggerFootstepEvent(previousCycle, flatVelocity);
        }

        private void TriggerFootstepEvent(float previousCycle, float currentVelocity)
        {
            int previousStep = Mathf.FloorToInt((previousCycle * 2f) + 0.5f);
            int currentStep = Mathf.FloorToInt((_headBobCycle * 2f) + 0.5f);

            if (currentStep > previousStep && currentVelocity > 0.1f)
            {
                OnFootstep?.Invoke();
            }
        }

        private bool IsValidVector(Vector3 vector)
        {
            return !float.IsNaN(vector.x) && !float.IsNaN(vector.y) && !float.IsNaN(vector.z) &&
                   !float.IsInfinity(vector.x) && !float.IsInfinity(vector.y) && !float.IsInfinity(vector.z);
        }

        public void PlayWakeUpSequence()
        {
            if (IsActive && !_isAnimating)
            {
                ResetMotionState();
                StartCoroutine(WakeUpRoutine());
            }
        }

        private void ResetMotionState()
        {
            if (_playerTransform != null)
            {
                _prevPosition = _playerTransform.position;
            }

            _currentVelocity = Vector3.zero;
            _headBobFade = 0f;
        }

        private Vector3 ClampAboveFloor(Vector3 localPosition)
        {
            CharacterController cc = PlayerController != null ? PlayerController.CharacterController : null;

            if (cc == null)
            {
                return localPosition;
            }

            Transform parent = transform.parent;
            Vector3 world = parent != null ? parent.TransformPoint(localPosition) : localPosition;

            float scaleY = Mathf.Abs(cc.transform.lossyScale.y);
            float floorY = cc.transform.TransformPoint(cc.center).y - cc.height * 0.5f * scaleY;
            float minY = floorY + _minWakeUpHeightAboveFloor;

            if (world.y >= minY)
            {
                return localPosition;
            }

            world.y = minY;
            return parent != null ? parent.InverseTransformPoint(world) : world;
        }

        private IEnumerator WakeUpRoutine()
        {
            _isAnimating = true;

            Vector3 startPos = ClampAboveFloor(_originalLocalPos - new Vector3(0, _bedHeightOffset, 0));
            Quaternion startRot = Quaternion.Euler(0, 0, _bedTiltAngle);

            Vector3 endPos = _originalLocalPos;
            Quaternion endRot = Quaternion.identity;

            float elapsed = 0f;

            while (elapsed < _wakeUpDuration)
            {
                elapsed += Time.deltaTime;

                float t = Mathf.SmoothStep(0, 1, elapsed / _wakeUpDuration);

                transform.localPosition = Vector3.Lerp(startPos, endPos, t);
                transform.localRotation = Quaternion.Slerp(startRot, endRot, t);

                yield return null;
            }

            transform.localPosition = endPos;
            transform.localRotation = endRot;

            _isAnimating = false;
            OnWakeUpComplete?.Invoke();
        }
    }
}