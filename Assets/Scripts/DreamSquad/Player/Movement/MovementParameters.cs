using UnityEngine;

namespace DreamSquad.Player.Movement
{
    [CreateAssetMenu(fileName = "MovementSettings", menuName = "DreamSquad/Player/Movement/Settings")]
    public class MovementParameters : ScriptableObject
    {
        [SerializeField] 
        private float _walkSpeed = 5f;

        [SerializeField] 
        private float _crouchSpeed = 2f;


        [SerializeField] 
        private float _acceleration = 10f;

        [SerializeField] 
        private float _deceleration = 14f;

        [SerializeField] 
        private float _crouchHeight = 1f;

        [SerializeField] 
        private float _jumpHeight = 2f;

        [SerializeField] 
        private float _gravity = -9.81f;


        [SerializeField] 
        private float _baseCrouchTransitionSpeed = 15f;

        [SerializeField] 
        private float _tiredCrouchTransitionSpeed = 4f;

        [SerializeField][Range(0f, 1f)] 
        private float _fatiguePerCrouch = 0.35f;

        [SerializeField] 
        private float _fatigueRecoveryRate = 0.4f;

        [SerializeField] private float _stepInterval = 0.5f;

        public float WalkSpeed => _walkSpeed;
        public float CrouchSpeed => _crouchSpeed;
        public float Acceleration => _acceleration;
        public float Deceleration => _deceleration;
        public float CrouchHeight => _crouchHeight;
        public float JumpHeight => _jumpHeight;
        public float Gravity => _gravity;
        public float BaseCrouchTransitionSpeed => _baseCrouchTransitionSpeed;
        public float TiredCrouchTransitionSpeed => _tiredCrouchTransitionSpeed;
        public float FatiguePerCrouch => _fatiguePerCrouch;
        public float FatigueRecoveryRate => _fatigueRecoveryRate;
        public float StepInterval => _stepInterval;
    }
}