using DreamSquad.Audio.Footsteps;
using DreamSquad.Common;
using DreamSquad.Enemy.Audio;
using DreamSquad.Game;
using System;
using UnityEngine;
using UnityEngine.AI;

namespace DreamSquad.Enemy
{
    public class EnemyController : MonoBehaviour
    {
        private const float RepathInterval = 0.1f;
        private const float ArrivalThreshold = 0.3f;

        [SerializeField]
        private EnemyAI _ai;

        [SerializeField]
        private FootstepsController _footstepsController;

        [SerializeField]
        private EnemyAudioController _audioController;

        [SerializeField]
        private EnemyMecanimController _animatorController;

        [SerializeField]
        private NavMeshAgent _agent;

        [SerializeField, Min(0f)]
        private float _patrolSpeed = 2f;

        [SerializeField, Min(0f)]
        private float _chaseSpeed = 5f;

        [SerializeField, Min(0f)]
        private float _killDistance = 1.5f;

        [SerializeField]
        private Transform _face;

        [SerializeField]
        private SurfaceSensor _surfaceSensor;

        private EnemyState _currentExecutionState = EnemyState.Idle;
        private EnemyPatrolPoint[] _patrolWaypoints;
        private int _currentWaypointIndex;
        private float _nextRepathTime;
        private bool _isPlaying;
        private bool _initialized;
        private string _surface;

        public string Surface => _surface;

        public event Action<Transform> KillPlayerEvent;

        private void Awake()
        {
            if (_agent == null)
            {
                _agent = GetComponent<NavMeshAgent>();
            }
        }

        public void Init()
        {
            if (_initialized)
            {
                return;
            }

            _initialized = true;
            InitControllers();
            _ai.OnStateChanged += HandleStateChanged;

            GameController gameController = GameController.Instance;
            _patrolWaypoints = gameController != null ? gameController.GetWayPoints() : null;

            _ai.Initialize();
        }

        private void InitControllers()
        {
            _footstepsController.Init();
            _audioController.Init();
        }

        public void Teleport(Vector3 position, Quaternion rotation)
        {
            if (IsAgentReady())
            {
                _agent.Warp(position);
            }
            else if (_agent != null)
            {
                _agent.enabled = false;
                transform.position = position;
                _agent.enabled = true;
            }
            else
            {
                transform.position = position;
            }

            transform.rotation = rotation;
        }

        public void Setup()
        {
            if (!_initialized)
            {
                return;
            }

            _isPlaying = true;
            _ai.ResetState();
            _ai.ChangeState(EnemyState.Patrolling);
        }

        public void OnFootstepEvent()
        {
            if (_surfaceSensor == null || _footstepsController == null)
            {
                return;
            }

            _surface = _surfaceSensor.DetectByTag();
            _footstepsController.Play(_surface);
        }

        private void HandleStateChanged(EnemyState newState)
        {
            _currentExecutionState = newState;

            if (_animatorController != null)
            {
                _animatorController.OnStateChangeEvent(newState);
            }

            switch (newState)
            {
                case EnemyState.Idle:
                case EnemyState.LookingAround:
                    SetAgentStopped(true);
                    break;

                case EnemyState.Patrolling:
                    SetAgentStopped(false);
                    SetAgentSpeed(_patrolSpeed);
                    GoToNextPatrolPoint();
                    break;

                case EnemyState.Chasing:
                    SetAgentStopped(false);
                    SetAgentSpeed(_chaseSpeed);
                    _nextRepathTime = 0f;
                    break;

                case EnemyState.Searching:
                    SetAgentStopped(false);
                    SetAgentSpeed(_chaseSpeed);
                    SetDestination(_ai.LastKnownPosition);
                    break;

                case EnemyState.Killing:
                    StopAgentCompletely();
                    ExecuteKillSequence();
                    break;
            }
        }

        private void Update()
        {
            if (!_isPlaying)
            {
                return;
            }

            switch (_currentExecutionState)
            {
                case EnemyState.Chasing:
                    UpdateChasing();
                    break;

                case EnemyState.Searching:
                    if (HasReachedDestination())
                    {
                        _ai.ReachedSearchDestination();
                    }
                    break;

                case EnemyState.Patrolling:
                    if (HasReachedDestination())
                    {
                        GoToNextPatrolPoint();
                    }
                    break;
            }
        }

        private void UpdateChasing()
        {
            Transform target = _ai.Target;

            if (target == null)
            {
                return;
            }

            Vector3 targetPosition = target.position;

            if (Time.time >= _nextRepathTime)
            {
                _nextRepathTime = Time.time + RepathInterval;
                SetDestination(targetPosition);
            }

            if ((targetPosition - transform.position).sqrMagnitude <= _killDistance * _killDistance)
            {
                _ai.StartKillSequence();
            }
        }

        private void ExecuteKillSequence()
        {
            Transform target = _ai.Target;

            if (target != null)
            {
                Vector3 direction = target.position - transform.position;
                direction.y = 0f;

                if (direction.sqrMagnitude > 0.0001f)
                {
                    transform.rotation = Quaternion.LookRotation(direction.normalized);
                }
            }

            KillPlayerEvent?.Invoke(_face);
        }

        private void GoToNextPatrolPoint()
        {
            int count = _patrolWaypoints != null ? _patrolWaypoints.Length : 0;

            for (int i = 0; i < count; i++)
            {
                EnemyPatrolPoint waypoint = _patrolWaypoints[_currentWaypointIndex];
                _currentWaypointIndex = (_currentWaypointIndex + 1) % count;

                if (waypoint != null)
                {
                    SetDestination(waypoint.Point.position);
                    return;
                }
            }
        }

        private bool IsAgentReady()
        {
            return _agent != null && _agent.isActiveAndEnabled && _agent.isOnNavMesh;
        }

        private bool HasReachedDestination()
        {
            if (!IsAgentReady() || _agent.pathPending)
            {
                return false;
            }

            if (!_agent.hasPath)
            {
                return true;
            }

            return _agent.remainingDistance <= Mathf.Max(_agent.stoppingDistance, ArrivalThreshold);
        }

        private void SetDestination(Vector3 position)
        {
            if (IsAgentReady())
            {
                _agent.SetDestination(position);
            }
        }

        private void SetAgentStopped(bool stopped)
        {
            if (IsAgentReady())
            {
                _agent.isStopped = stopped;
            }
        }

        private void SetAgentSpeed(float speed)
        {
            if (_agent != null)
            {
                _agent.speed = speed;
            }
        }

        private void StopAgentCompletely()
        {
            if (!IsAgentReady())
            {
                return;
            }

            _agent.isStopped = true;
            _agent.ResetPath();
            _agent.velocity = Vector3.zero;
        }

        private void OnDestroy()
        {
            if (_ai == null)
            {
                return;
            }

            _ai.OnStateChanged -= HandleStateChanged;
        }
    }
}