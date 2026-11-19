using System;
using UnityEngine;

namespace DreamSquad.Enemy
{
    public class EnemyAI : MonoBehaviour
    {
        public event Action<EnemyState> OnStateChanged;

        [SerializeField]
        private string _targetTag = "Player";

        [SerializeField, Min(0f)]
        private float _detectionRadius = 10f;

        [SerializeField, Min(0f)]
        private float _loseRadius = 14f;

        [SerializeField, Min(0f)]
        private float _lookAroundTime = 3f;

        [Header("Debug")]
        [SerializeField]
        private bool _showGizmos = true;

        private EnemyState _currentState = EnemyState.Idle;
        private float _lookAroundTimer;
        private bool _initialized;
        private bool _isActive;

        public static EnemyAI Instance { get; private set; }

        public EnemyState CurrentState => _currentState;
        public Transform Target { get; private set; }
        public Vector3 LastKnownPosition { get; private set; }

        public void Initialize()
        {
            if (_initialized)
            {
                return;
            }

            _initialized = true;
            Instance = this;
            ResolveTarget();
        }

        public void ResetState()
        {
            _isActive = true;
            _lookAroundTimer = 0f;
            _currentState = EnemyState.Idle;
        }

        private void Update()
        {
            if (!_isActive || _currentState == EnemyState.Killing)
            {
                return;
            }

            UpdateLookAround();
            UpdateDetection();
        }

        private void UpdateLookAround()
        {
            if (_currentState != EnemyState.LookingAround)
            {
                return;
            }

            _lookAroundTimer -= Time.deltaTime;

            if (_lookAroundTimer <= 0f)
            {
                ChangeState(EnemyState.Patrolling);
            }
        }

        private void UpdateDetection()
        {
            if (!ResolveTarget())
            {
                return;
            }

            Vector3 offset = Target.position - transform.position;
            offset.y = 0f;
            float sqrDistance = offset.sqrMagnitude;

            if (_currentState == EnemyState.Chasing)
            {
                LastKnownPosition = Target.position;

                float loseRadius = Mathf.Max(_loseRadius, _detectionRadius);
                if (sqrDistance > loseRadius * loseRadius)
                {
                    ChangeState(EnemyState.Searching);
                }
            }
            else if (sqrDistance <= _detectionRadius * _detectionRadius)
            {
                LastKnownPosition = Target.position;
                ChangeState(EnemyState.Chasing);
            }
        }

        private bool ResolveTarget()
        {
            if (Target != null)
            {
                return true;
            }

            GameObject player = GameObject.FindGameObjectWithTag(_targetTag);
            Target = player != null ? player.transform : null;
            return Target != null;
        }

        public void ReachedSearchDestination()
        {
            if (_currentState != EnemyState.Searching)
            {
                return;
            }

            _lookAroundTimer = _lookAroundTime;
            ChangeState(EnemyState.LookingAround);
        }

        public void StartKillSequence()
        {
            ChangeState(EnemyState.Killing);
        }

        public void ChangeState(EnemyState newState)
        {
            if (_currentState == newState || _currentState == EnemyState.Killing)
            {
                return;
            }

            _currentState = newState;
            OnStateChanged?.Invoke(newState);
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        private void OnDrawGizmos()
        {
            if (!_showGizmos)
            {
                return;
            }

            Vector3 pos = transform.position;

            Gizmos.color = new Color(1f, 0.2f, 0.2f, 0.9f);
            DrawCircle(pos, _detectionRadius);

            float effectiveLoseRadius = Mathf.Max(_loseRadius, _detectionRadius);
            Gizmos.color = new Color(1f, 0.85f, 0.1f, 0.7f);
            DrawCircle(pos, effectiveLoseRadius);

            if (!Application.isPlaying)
            {
                return;
            }

            if (Target != null)
            {
                Gizmos.color = _currentState == EnemyState.Chasing ? Color.red : Color.gray;
                Gizmos.DrawLine(pos + Vector3.up * 0.5f, Target.position + Vector3.up * 0.5f);
            }

            if (_currentState == EnemyState.Searching || _currentState == EnemyState.LookingAround)
            {
                Gizmos.color = Color.cyan;
                Gizmos.DrawWireSphere(LastKnownPosition + Vector3.up * 0.3f, 0.35f);
                Gizmos.DrawLine(pos + Vector3.up * 0.5f, LastKnownPosition + Vector3.up * 0.3f);
            }
        }

        private static void DrawCircle(Vector3 center, float radius, int segments = 48)
        {
            if (radius <= 0f)
            {
                return;
            }

            float step = Mathf.PI * 2f / segments;
            Vector3 prev = center + new Vector3(radius, 0.05f, 0f);

            for (int i = 1; i <= segments; i++)
            {
                float angle = i * step;
                Vector3 next = center + new Vector3(Mathf.Cos(angle) * radius, 0.05f, Mathf.Sin(angle) * radius);
                Gizmos.DrawLine(prev, next);
                prev = next;
            }
        }
    }
}