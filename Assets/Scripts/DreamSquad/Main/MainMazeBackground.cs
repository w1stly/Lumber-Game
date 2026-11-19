using System.Collections;
using System.Collections.Generic;
using DreamSquad.Enemy;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

namespace DreamSquad.Main
{
    public class MainMazeBackground : MonoBehaviour
    {
        [SerializeField] private string _levelSceneName = "Level";
        [SerializeField] private MazeGenerator _mazeGeneratorPrefab;

        [SerializeField] private Camera _cameraPrefab;
        [Tooltip("Камера меню, которую нужно выключить после спавна летающей камеры (необязательно)")]
        [SerializeField] private Camera _menuFallbackCamera;
        [SerializeField] private float _flyHeight = 1.7f;

        [Header("Движение и повороты")]
        [SerializeField] private float _moveSpeed = 1.6f;
        [SerializeField] private float _turnSpeed = 1.8f;
        [SerializeField] private float _cornerReachDistance = 0.8f;
        [SerializeField] private float _swayAmplitude = 0.06f;
        [SerializeField] private float _swayFrequency = 0.7f;

        private Camera _flyCamera;
        private MazeGenerator _mazeGenerator;
        private readonly List<Vector3> _waypoints = new List<Vector3>();
        private NavMeshPath _navPath;

        private Vector3[] _currentCorners;
        private int _cornerIndex;
        private bool _isFlying;
        private float _swayTimer;
        private int _lastWaypointIndex = -1;

        private void Awake()
        {
            _navPath = new NavMeshPath();
        }

        public void StartBackground()
        {
            StopAllCoroutines();
            StartCoroutine(InitRoutine());
        }

        public void StopBackground()
        {
            StopAllCoroutines();
            _isFlying = false;

            if (_flyCamera != null)
            {
                Destroy(_flyCamera.gameObject);
                _flyCamera = null;
            }

            if (_menuFallbackCamera != null)
            {
                _menuFallbackCamera.gameObject.SetActive(true);
            }

            Scene levelScene = SceneManager.GetSceneByName(_levelSceneName);
            if (levelScene.isLoaded)
            {
                SceneManager.UnloadSceneAsync(levelScene);
            }
        }

        private IEnumerator InitRoutine()
        {
            Scene levelScene = SceneManager.GetSceneByName(_levelSceneName);
            if (!levelScene.isLoaded)
            {
                AsyncOperation loadOp = SceneManager.LoadSceneAsync(_levelSceneName, LoadSceneMode.Additive);
                while (loadOp != null && !loadOp.isDone)
                {
                    yield return null;
                }
                levelScene = SceneManager.GetSceneByName(_levelSceneName);
            }

            if (levelScene.IsValid())
            {
                SceneManager.SetActiveScene(levelScene);
            }

            _mazeGenerator = FindFirstObjectByType<MazeGenerator>();
            if (_mazeGenerator == null && _mazeGeneratorPrefab != null)
            {
                _mazeGenerator = Instantiate(_mazeGeneratorPrefab);
            }

            if (_mazeGenerator == null)
            {
                Debug.LogError("[MenuMazeBackground] Не найден MazeGenerator ни в сцене, ни в префабе!", this);
                yield break;
            }

            _mazeGenerator.Generate();

            yield return null;

            CollectWaypoints();
            SpawnCamera();
            PickNextPath();

            _isFlying = true;
        }

        private void CollectWaypoints()
        {
            _waypoints.Clear();

            var patrolPoints = FindObjectsByType<EnemyPatrolPoint>(FindObjectsSortMode.None);
            foreach (var pt in patrolPoints)
            {
                _waypoints.Add(pt.Point.position);
            }

            if (_waypoints.Count == 0 && _mazeGenerator.StartPoint != null)
            {
                _waypoints.Add(_mazeGenerator.StartPoint.position);
            }
        }

        private void SpawnCamera()
        {
            Vector3 startPos = _mazeGenerator.StartPoint != null
                ? _mazeGenerator.StartPoint.position
                : (_waypoints.Count > 0 ? _waypoints[0] : Vector3.zero);

            startPos.y += _flyHeight;

            if (_cameraPrefab != null)
            {
                _flyCamera = Instantiate(_cameraPrefab, startPos, Quaternion.identity);
            }
            else
            {
                var go = new GameObject("MenuFlyCamera");
                go.transform.position = startPos;
                _flyCamera = go.AddComponent<Camera>();
            }

            if (_menuFallbackCamera != null)
            {
                _menuFallbackCamera.gameObject.SetActive(false);
            }
        }

        private void Update()
        {
            if (!_isFlying || _flyCamera == null)
            {
                return;
            }

            if (_currentCorners == null || _cornerIndex >= _currentCorners.Length)
            {
                PickNextPath();
                return;
            }

            Transform camTransform = _flyCamera.transform;
            Vector3 targetPos = _currentCorners[_cornerIndex];
            targetPos.y += _flyHeight;

            Vector3 toTarget = targetPos - camTransform.position;
            Vector3 flatDir = new Vector3(toTarget.x, 0f, toTarget.z);
            float dist = flatDir.magnitude;

            if (dist <= _cornerReachDistance)
            {
                _cornerIndex++;
                if (_cornerIndex >= _currentCorners.Length)
                {
                    PickNextPath();
                }
                return;
            }

            Vector3 lookDir = flatDir.normalized;
            if (_cornerIndex + 1 < _currentCorners.Length && dist < _cornerReachDistance * 2.5f)
            {
                Vector3 nextDir = _currentCorners[_cornerIndex + 1] - _currentCorners[_cornerIndex];
                nextDir.y = 0f;
                if (nextDir.sqrMagnitude > 0.01f)
                {
                    float blend = 1f - (dist / (_cornerReachDistance * 2.5f));
                    lookDir = Vector3.Slerp(lookDir, nextDir.normalized, blend * 0.5f);
                }
            }

            if (lookDir.sqrMagnitude > 0.001f)
            {
                Quaternion targetRot = Quaternion.LookRotation(lookDir, Vector3.up);
                camTransform.rotation = Quaternion.Slerp(camTransform.rotation, targetRot, _turnSpeed * Time.deltaTime);
            }

            float alignment = Mathf.Clamp01(Vector3.Dot(camTransform.forward, flatDir.normalized));
            float currentSpeed = _moveSpeed * Mathf.Lerp(0.2f, 1f, alignment);

            _swayTimer += Time.deltaTime * _swayFrequency;
            float swayY = Mathf.Sin(_swayTimer) * _swayAmplitude;

            Vector3 nextPos = Vector3.MoveTowards(camTransform.position, targetPos, currentSpeed * Time.deltaTime);
            nextPos.y = Mathf.Lerp(camTransform.position.y, targetPos.y + swayY, Time.deltaTime * 3f);
            camTransform.position = nextPos;
        }

        private void PickNextPath()
        {
            if (_waypoints.Count < 2 || _flyCamera == null)
            {
                return;
            }

            Vector3 camGroundPos = _flyCamera.transform.position;
            camGroundPos.y -= _flyHeight;

            for (int attempt = 0; attempt < 8; attempt++)
            {
                int nextIdx = Random.Range(0, _waypoints.Count);
                if (nextIdx == _lastWaypointIndex)
                {
                    continue;
                }

                if (NavMesh.CalculatePath(camGroundPos, _waypoints[nextIdx], NavMesh.AllAreas, _navPath)
                    && _navPath.status == NavMeshPathStatus.PathComplete
                    && _navPath.corners.Length > 1)
                {
                    _lastWaypointIndex = nextIdx;
                    _currentCorners = _navPath.corners;
                    _cornerIndex = 1;
                    return;
                }
            }
        }
    }
}