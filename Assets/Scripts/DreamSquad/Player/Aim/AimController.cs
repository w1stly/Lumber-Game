using DreamSquad.Player.Controls;
using DreamSquad.Player.Core;
using UnityEngine;

namespace DreamSquad.Player.Aim
{
    public class AimController : Controller<AimController>
    {
        [SerializeField] 
        private Transform _playerHead;

        private CharacterController _character;

        [SerializeField] 
        private Vector2 _lookLimitY = new Vector2(-60f, 60f);

        [SerializeField] 
        private float _lookSmoothTime = 0.05f;

        [SerializeField] 
        private float _headFollowSpeed = 22.5f;

        [SerializeField] 
        private float _headHeightOffset = 0.25f;

        [HideInInspector] 
        public float RotationY;

        [HideInInspector] 
        public float RotationX;

        private Vector2 _currentLook;
        private Vector2 _smoothLookVelocity;
        private bool _isInitialized;
        private PlayerInputs _input;

        public override void Init(PlayerController playerController)
        {
            base.Init(playerController);
            _character = playerController.CharacterController;

            if (_character != null)
                RotationX = _character.transform.eulerAngles.y;
            else
                RotationX = transform.eulerAngles.y;
            _isInitialized = true;
        }

        public void SetInputs(PlayerInputs input)
        {
            _input = input;
        }

        public override void Update()
        {
            if (!_isInitialized || _input == null || Time.deltaTime <= 0f || _character == null) return;
            HandleLookInput();
        }

        private void HandleLookInput()
        {
            Vector2 targetLook = new Vector2(_input.DeltaAimAngles.x, _input.DeltaAimAngles.y) * 0.1f; 

            _currentLook.x = Mathf.SmoothDamp(_currentLook.x, targetLook.x, ref _smoothLookVelocity.x, _lookSmoothTime);
            _currentLook.y = Mathf.SmoothDamp(_currentLook.y, targetLook.y, ref _smoothLookVelocity.y, _lookSmoothTime);

            RotationX += _currentLook.x;
            RotationY = Mathf.Clamp(RotationY + _currentLook.y, _lookLimitY.x, _lookLimitY.y);

            if (_character != null)
                _character.transform.rotation = Quaternion.Euler(0f, RotationX, 0f);
            else
                transform.rotation = Quaternion.Euler(0f, RotationX, 0f);

            if (_playerHead != null && _character != null)
            {
                float targetHeadY = _character.center.y + (_character.height * 0.5f) - _headHeightOffset;
                Vector3 targetHeadPos = new Vector3(_playerHead.localPosition.x, targetHeadY, _playerHead.localPosition.z);
                _playerHead.localPosition = Vector3.Lerp(_playerHead.localPosition, targetHeadPos, Time.deltaTime * _headFollowSpeed);
                _playerHead.localRotation = Quaternion.Euler(-RotationY, 0f, 0f);
            }
        }
    }
}