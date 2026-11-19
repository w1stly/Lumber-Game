using DreamSquad.Core;
using DreamSquad.Enemy;
using DreamSquad.Game.Effects;
using DreamSquad.Game.Spawn;
using DreamSquad.Game.UI;
using DreamSquad.Player;
using DreamSquad.UI;
using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DreamSquad.Game
{
    public class GameController : MonoBehaviour
    {
        [SerializeField]
        private MazeGenerator _mazeGenerator;

        [SerializeField]
        private EnemyController _enemyController;

        [SerializeField]
        private PlayerController _playerController;

        [SerializeField]
        private int _nightCount = 5;

        [SerializeField, Min(0f)]
        private float _killViewDuration = 2f;

        private int _currentNight;

        private SpawnPoint _playerSpawnPoint;
        private SpawnPoint _enemySpawnPoint;
        private MazeExit _mazeExit;
        private EnemyPatrolPoint[] _patrolWaypoints;
        private Canvas _canvas;

        private bool _isGameFinished;

        public PlayerController PlayerController { get; private set; }

        public EnemyController EnemyController { get; private set; }

        public static GameController Instance { get; private set; }

        public GameView GameView { get; private set; }

        public PauseView PauseView { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            Instance = null;
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        public IEnumerator Init()
        {
            if (_enemyController == null || _playerController == null)
                throw new NullReferenceException("Enemy or Player prefab is null");

            MazeGenerator gen = Instantiate(_mazeGenerator);
            gen.Generate();

            var spawns = FindObjectsByType<SpawnPoint>(FindObjectsSortMode.None).ToList();
            _patrolWaypoints = FindObjectsByType<EnemyPatrolPoint>(FindObjectsSortMode.None);
            _mazeExit = FindFirstObjectByType<MazeExit>();

            if (_mazeExit == null)
                throw new NullReferenceException("Exit not found");

            _mazeExit.onReached += OnMazeExitReached;

            _playerSpawnPoint = spawns.Find(s => s.EntityType == SpawnEntityType.Player);
            _enemySpawnPoint = spawns.Find(s => s.EntityType == SpawnEntityType.Enemy);

            if (_playerSpawnPoint == null || _enemySpawnPoint == null)
                throw new NullReferenceException("Enemy spawn or Player spawn is missing in the scene");

            InitManagers();
            InitPlayer();
            InitEnemy();
            yield return CreateUi();
            InitUi();
        }

        private void Update()
        {
            if (_isGameFinished || PauseView == null) return;

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (PauseView.IsVisible)
                {
                    Resume();
                }
                else
                {
                    Pause();
                }
            }
        }

        private IEnumerator CreateUi()
        {
            _canvas = GameObject.Find("Canvas").GetComponent<Canvas>();
            yield return GameView.CreateInstance(_canvas.transform);
            GameView = GameView.Instance;
            GameView.transform.SetAsFirstSibling();
            yield return GameView.Init();
        }

        private void InitUi()
        {
            PauseView = GameView.GetView<PauseView>();
            InitPause();
        }

        private void InitPause()
        {
            Time.timeScale = 1f;
            PauseView.OnResumeEvent += Resume;
            PauseView.OnExitEvent += delegate
            {
                SceneManager.LoadScene("Main");
            };
            PauseView.Init();
            PauseView.Hide();
        }

        private void Pause()
        {
            LazySingleton<CursorManager>.Instance.RequireCursor(this);
            PauseView.Show();
            Time.timeScale = 0f;
        }

        private void Resume()
        {
            LazySingleton<CursorManager>.Instance.ReleaseCursor(this);
            PauseView.Hide();
            Time.timeScale = 1f;
        }

        private void InitManagers()
        {
            Singleton<GameEffectsManager>.Init();
        }

        private void PlayAmbient()
        {
            LazySingleton<AudioManager>.Instance.PlayAmbient();
        }

        public EnemyPatrolPoint[] GetWayPoints()
        {
            return _patrolWaypoints;
        }

        private void InitPlayer()
        {
            PlayerController = Instantiate(_playerController);
            PlayerController.Init();
            PlayerController.ControlsController.CanControl = false;
        }

        private void InitEnemy()
        {
            EnemyController = Instantiate(_enemyController);
            EnemyController.Init();
            EnemyController.KillPlayerEvent += KillPlayer;
        }

        public void StartGame()
        {
            _currentNight = 0;
            BeginNight();
            PlayAmbient();
            LazySingleton<CursorManager>.Instance.ReleaseCursor(this);
        }

        private void BeginNight()
        {
            if (_currentNight >= _nightCount)
            {
                _isGameFinished = true;
                GameManager.Instance.FinalGameView.Show(false);
                LazySingleton<CursorManager>.Instance.RequireCursor(this);
                return;
            }

            _currentNight++;

            PlayerController.ControlsController.CanControl = false;
            SpawnEnemy();

            GameManager.Instance.DayTransition.StartDayTransition(
                _currentNight,
                onScreenCovered: SpawnPlayer,
                onComplete: OnNightStarted);
        }

        private void OnNightStarted()
        {
            PlayerController.ControlsController.CanControl = true;
            EnemyController.Setup();
        }

        private void SpawnPlayer()
        {
            Transform point = _playerSpawnPoint.Point;

            CharacterController cc = PlayerController.CharacterController;
            bool wasEnabled = cc != null && cc.enabled;

            if (cc != null)
            {
                cc.enabled = false;
            }

            PlayerController.transform.SetPositionAndRotation(point.position, point.rotation);

            if (cc != null)
            {
                cc.enabled = wasEnabled;
            }

            Physics.SyncTransforms();

            PlayerController.HeadController.WakeUpPlayer();
        }

        private void SpawnEnemy()
        {
            Transform point = _enemySpawnPoint.Point;
            EnemyController.Teleport(point.position, point.rotation);
        }

        private void KillPlayer(Transform face)
        {
            PlayerController.Dead();
            PlayerController.HeadController.SetKillMode(face);
            StartCoroutine(NextNightRoutine());
        }

        private IEnumerator NextNightRoutine()
        {
            yield return new WaitForSeconds(_killViewDuration);
            BeginNight();
        }

        private void OnMazeExitReached()
        {
            if (_isGameFinished) return;
            _isGameFinished = true;

            if (PauseView != null && PauseView.IsVisible)
            {
                PauseView.Hide();
            }

            PlayerController.ControlsController.CanControl = false;
            LazySingleton<CursorManager>.Instance.RequireCursor(this);
            Time.timeScale = 0f;

            GameManager.Instance.FinalGameView.Show(true);
        }

        private void OnDestroy()
        {
            if (EnemyController != null)
            {
                EnemyController.KillPlayerEvent -= KillPlayer;
            }

            if (_mazeExit != null)
            {
                _mazeExit.onReached -= OnMazeExitReached;
            }

            if (Instance == this)
            {
                Instance = null;
            }
        }
    }
}