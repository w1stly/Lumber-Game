using UnityEngine;

namespace DreamSquad.Enemy
{
    public class EnemyMecanimController : MonoBehaviour
    {
        private static readonly int IdleHash = Animator.StringToHash("Idle");
        private static readonly int WalkingHash = Animator.StringToHash("Walking");
        private static readonly int ChasingHash = Animator.StringToHash("Chasing");
        private static readonly int KillingHash = Animator.StringToHash("Killing");

        [SerializeField]
        private Animator _animatorController;

        private EnemyState? _currentState;

        public void OnStateChangeEvent(EnemyState state)
        {
            if (_animatorController == null || _currentState == state)
            {
                return;
            }

            _currentState = state;

            switch (state)
            {
                case EnemyState.Idle:
                case EnemyState.LookingAround:
                    Apply(true, false, false, false);
                    break;

                case EnemyState.Patrolling:
                    Apply(false, true, false, false);
                    break;

                case EnemyState.Chasing:
                case EnemyState.Searching:
                    Apply(false, false, true, false);
                    break;

                case EnemyState.Killing:
                    Apply(false, false, false, true);
                    break;
            }
        }

        private void Apply(bool idle, bool walking, bool chasing, bool killing)
        {
            _animatorController.SetBool(IdleHash, idle);
            _animatorController.SetBool(WalkingHash, walking);
            _animatorController.SetBool(ChasingHash, chasing);
            _animatorController.SetBool(KillingHash, killing);
        }
    }
}