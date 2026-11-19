using System.Collections;
using DreamSquad.Game.Effects; 
using UnityEngine;

namespace DreamSquad.Player.Head
{
    public class KillCamera : PlayerCamera<KillCamera>
    {
        [Header("Camera Movement")]
        [SerializeField] private float _focusSpeed = 8f;
        [SerializeField] private float _fallDelay = 0.7f;
        [SerializeField] private float _fallHeight = 1.3f;
        [SerializeField] private float _fallDuration = 0.4f;
        [SerializeField] private float _fallTiltAngle = 75f;

        private Transform _enemyFocusPoint;
        private bool _isFalling;

        private bool _poseCaptured;
        private Vector3 _initialLocalPosition;
        private Quaternion _initialLocalRotation;

        public override void Init(PlayerController controller)
        {
            base.Init(controller);
            CaptureInitialPose();
        }

        public override void SetActive(bool active)
        {
            if (!active)
            {
                StopAllCoroutines();
                _isFalling = false;

                if (GameEffectsManager.Instance != null)
                {
                    GameEffectsManager.Instance.ResetEffects();
                }
            }

            CaptureInitialPose();
            base.SetActive(active);
            ResetPose();
        }

        public void ActivateKillSequence(Transform enemyFace)
        {
            StopAllCoroutines();

            _enemyFocusPoint = enemyFace;
            _isFalling = false;

            SetActive(true);

            StartCoroutine(FocusOnEnemyRoutine());
            StartCoroutine(FallAfterDelayRoutine());

            if (GameEffectsManager.Instance != null)
            {
                GameEffectsManager.Instance.PlayKillEffects(_fallDelay, OnDeathFadeComplete);
            }
        }

        private void OnDeathFadeComplete()
        {
            
        }

        private void CaptureInitialPose()
        {
            if (_poseCaptured) return;

            _poseCaptured = true;
            _initialLocalPosition = transform.localPosition;
            _initialLocalRotation = transform.localRotation;
        }

        private void ResetPose()
        {
            transform.localPosition = _initialLocalPosition;
            transform.localRotation = _initialLocalRotation;
        }

        private IEnumerator FallAfterDelayRoutine()
        {
            yield return new WaitForSeconds(_fallDelay);

            if (IsActive && !_isFalling)
            {
                _isFalling = true;
                yield return FallRoutine();
            }
        }

        private IEnumerator FocusOnEnemyRoutine()
        {
            while (IsActive && _enemyFocusPoint != null)
            {
                Vector3 directionToEnemy = _enemyFocusPoint.position - transform.position;

                if (directionToEnemy.sqrMagnitude > 0.0001f)
                {
                    Quaternion targetRotation = Quaternion.LookRotation(directionToEnemy.normalized);

                    if (_isFalling)
                    {
                        targetRotation *= Quaternion.Euler(0f, 0f, _fallTiltAngle);
                    }

                    transform.rotation = Quaternion.Slerp(
                        transform.rotation,
                        targetRotation,
                        Time.deltaTime * _focusSpeed);
                }

                yield return null;
            }
        }

        private IEnumerator FallRoutine()
        {
            Vector3 startPos = _initialLocalPosition;
            Vector3 endPos = startPos - new Vector3(0f, _fallHeight, 0f);

            float elapsed = 0f;

            while (elapsed < _fallDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / _fallDuration);
                t *= t;
                transform.localPosition = Vector3.Lerp(startPos, endPos, t);
                yield return null;
            }

            transform.localPosition = endPos;
        }
    }
}