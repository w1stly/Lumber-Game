using DreamSquad.Player.Controls;
using DreamSquad.Player.Core;
using System;
using UnityEngine;

namespace DreamSquad.Player.Movement
{
    public class MovementController : Controller<MovementController>
    {
        [SerializeField]
        private MovementParameters _settings;

        [SerializeField]
        private bool _canCrouch = true;

        [SerializeField]
        private bool _crouchAtStart = false;

        [SerializeField]
        private float _leanAmount = 0.06f;

        [SerializeField]
        private float _leanReturnSpeed = 4f;

        [Header("Step Handling")]
        [SerializeField]
        private float _stepDownDistance = 0.4f;

        [SerializeField]
        private float _stairsSpeedMultiplier = 0.6f;

        [SerializeField]
        private float _stairsModifierSmoothSpeed = 10f;

        public event Action<float> OnSpeedMultiplierChanged;
        public float CurrentSpeedMultiplier = 1f;

        private CharacterController _controller;
        private Transform _myTransform;
        private PlayerInputs _input;

        private float _defaultHeight;
        private float _minCrouchHeight;
        private bool _isGrounded;
        private bool _isCrouching;
        private bool _prevCrouching;
        private bool _prevGrounded = true;
        private string _surfaceTag = "Untagged";
        private float _lastReportedMultiplier = 1f;

        private Vector3 _currentVelocityXZ;
        private Vector3 _moveDirection;
        private Vector3 _leanOffset;
        private Vector3 _leanVelocity;
        private bool _isInitialized;

        private float _currentFatigue = 0f;

        private float _lastYPosition;
        private float _currentStairsModifier = 1f;

        public override void Init(PlayerController controller)
        {
            base.Init(controller);
            if (_settings == null) throw new NullReferenceException("MovementParameters not assigned!");

            _controller = controller.CharacterController;
            _myTransform = controller.gameObject.transform;

            _defaultHeight = _controller.height;
            _minCrouchHeight = Mathf.Max(_settings.CrouchHeight, _controller.radius * 2f);

            _isCrouching = _crouchAtStart;
            _lastYPosition = _myTransform.position.y;
            _isInitialized = true;
        }

        public MovementParameters Settings => _settings;
        public Vector3 LeanOffset => _leanOffset;
        public string SurfaceTag => _surfaceTag;
        public bool IsGrounded => _isGrounded;
        public float CurrentVelocityMagnitude => _currentVelocityXZ.magnitude;
        public bool IsCrouching => _isCrouching;

        public void SetInputs(PlayerInputs input)
        {
            _input = input;
        }

        public override void Update()
        {
            if (!_isInitialized || _input == null) return;

            HandleInputAndState();
            CalculateMovement();
            UpdateSurfaceTag();
        }

        private void HandleInputAndState()
        {
            bool wantsToCrouch = _input.IsCrouching;
            _isCrouching = wantsToCrouch && _canCrouch;

            if (_isCrouching != _prevCrouching)
            {
                _prevCrouching = _isCrouching;
                _currentFatigue = Mathf.Clamp01(_currentFatigue + _settings.FatiguePerCrouch);
            }

            _currentFatigue = Mathf.MoveTowards(_currentFatigue, 0f, _settings.FatigueRecoveryRate * Time.deltaTime);

            float currentTransitionSpeed = Mathf.Lerp(
                _settings.BaseCrouchTransitionSpeed,
                _settings.TiredCrouchTransitionSpeed,
                _currentFatigue
            );

            float targetHeight = _isCrouching ? _minCrouchHeight : _defaultHeight;

            _controller.height = Mathf.Lerp(_controller.height, targetHeight, currentTransitionSpeed * Time.deltaTime);
            _controller.center = new Vector3(_controller.center.x, _controller.height / 2f, _controller.center.z);

            if (!Mathf.Approximately(CurrentSpeedMultiplier, _lastReportedMultiplier))
            {
                OnSpeedMultiplierChanged?.Invoke(CurrentSpeedMultiplier);
                _lastReportedMultiplier = CurrentSpeedMultiplier;
            }
        }

        private void CalculateMovement()
        {
            Vector2 input = new Vector2(_input.Horizontal, _input.Vertical);
            float inputModifyFactor = (input.x != 0f && input.y != 0f) ? 0.7071f : 1f;

            bool hasInput = input.sqrMagnitude > 0.01f;
            float yDelta = _myTransform.position.y - _lastYPosition;

            bool isMovingOnStairs = _isGrounded && hasInput && Mathf.Abs(yDelta) > 0.001f;
            float targetStairsModifier = isMovingOnStairs ? _stairsSpeedMultiplier : 1f;
            _currentStairsModifier = Mathf.Lerp(_currentStairsModifier, targetStairsModifier, Time.deltaTime * _stairsModifierSmoothSpeed);

            float baseSpeed = _isCrouching ? _settings.CrouchSpeed : _settings.WalkSpeed;
            float targetSpeed = baseSpeed * CurrentSpeedMultiplier * _currentStairsModifier;

            Vector3 targetVelocityXZ = _myTransform.TransformDirection(
                new Vector3(input.x * inputModifyFactor, 0f, input.y * inputModifyFactor)) * targetSpeed;

            float blendRate = hasInput ? _settings.Acceleration : _settings.Deceleration;

            _currentVelocityXZ = Vector3.MoveTowards(_currentVelocityXZ, targetVelocityXZ, blendRate * Time.deltaTime);

            Vector3 velocityDelta = _currentVelocityXZ - (_leanOffset / Mathf.Max(_leanAmount, 0.001f) * targetSpeed);
            Vector3 targetLean = -velocityDelta.normalized * _leanAmount * Mathf.Clamp01(velocityDelta.magnitude / Mathf.Max(targetSpeed, 0.01f));
            _leanOffset = Vector3.SmoothDamp(_leanOffset, targetLean, ref _leanVelocity, 1f / _leanReturnSpeed);

            _moveDirection = new Vector3(_currentVelocityXZ.x, _moveDirection.y, _currentVelocityXZ.z);

            if (_isGrounded && _moveDirection.y < 0)
                _moveDirection.y = -2f;
            else
                _moveDirection.y += _settings.Gravity * Time.deltaTime;

            bool wasGroundedBeforeMove = _isGrounded;

            _controller.Move(_moveDirection * Time.deltaTime);

            _isGrounded = (_controller.collisionFlags & CollisionFlags.Below) != 0;

            if (wasGroundedBeforeMove && !_isGrounded && _moveDirection.y <= 0f)
            {
                HandleStepDown();
            }

            _prevGrounded = _isGrounded;
            _lastYPosition = _myTransform.position.y;
        }

        private void HandleStepDown()
        {
            Vector3 rayOrigin = _myTransform.position + _controller.center;
            float rayLength = (_controller.height / 2f) + _stepDownDistance;

            if (Physics.Raycast(rayOrigin, Vector3.down, out RaycastHit hit, rayLength, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            {
                float angle = Vector3.Angle(Vector3.up, hit.normal);
                if (angle <= _controller.slopeLimit)
                {
                    _controller.Move(Vector3.down * hit.distance);
                    _isGrounded = true;
                }
            }
        }

        private void UpdateSurfaceTag()
        {
            Vector3 rayOrigin = _myTransform.position + _controller.center;
            float rayLength = (_controller.height / 2f) + 0.2f;

            if (Physics.Raycast(rayOrigin, Vector3.down, out RaycastHit hit, rayLength, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            {
                _surfaceTag = hit.collider.tag;
            }
        }

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            CharacterController controller = _controller;
            if (controller == null) return;

            Vector3 rayOrigin = transform.position + controller.center;
            float rayLength = (controller.height / 2f) + 0.2f;

            Gizmos.color = Color.magenta;
            Gizmos.DrawLine(rayOrigin, rayOrigin + Vector3.down * rayLength);
            Gizmos.DrawSphere(rayOrigin + Vector3.down * rayLength, 0.05f);
        }
#endif
    }
}