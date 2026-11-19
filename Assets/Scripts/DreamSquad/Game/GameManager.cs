using DreamSquad.Game.UI;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DreamSquad.Game
{
    public class GameManager : MonoBehaviour
    {
        [SerializeField]
        private IntroductionView _introductionView;

        [SerializeField]
        private DayTransitionView _dayTransitionView;

        [SerializeField]
        private FinalGameView _finalGameView;

        private AsyncOperation _levelLoadingAsync;

        private GameController _controller;

        private static GameManager _instance;

        private static GameDifficulty _gameDifficulty;

        public DayTransitionView DayTransition => _dayTransitionView;

        public FinalGameView FinalGameView => _finalGameView;

        public static GameManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    throw new InvalidOperationException("Are you in game?");
                }
                return _instance;
            }
        }

        private void Awake()
        {
            _instance = this;
            _introductionView.Hide();
            _dayTransitionView.Hide();
            _finalGameView.Hide();
        }

        public static void InitGame(GameDifficulty difficulty)
        {
            _gameDifficulty = difficulty;
            UnityEngine.Debug.Log("Loading scene Game ...");
            SceneManager.LoadScene("Game", LoadSceneMode.Single);
        }

        private void Start()
        {
            _introductionView.PlayEvent += OnPlayPressed;
            _introductionView.Init();
            _finalGameView.Init();
            StartCoroutine(LoadLevelAsync());
        }

        private void OnPlayPressed()
        {
            _introductionView.Hide();
            Play();
        }

        private void OnDestroy()
        {
            if (_introductionView != null)
            {
                _introductionView.PlayEvent -= OnPlayPressed;
            }

            if (_instance == this)
            {
                _instance = null;
            }
        }

        private IEnumerator LoadLevelAsync()
        {
            _introductionView.PlayButton.gameObject.SetActive(false);
            _introductionView.Show();

            _levelLoadingAsync = SceneManager.LoadSceneAsync("Level", LoadSceneMode.Additive);

            if (_levelLoadingAsync == null)
            {
                UnityEngine.Debug.LogError("Сцена 'Level' не добавлена в Build Settings!");
                yield break;
            }

            while (!_levelLoadingAsync.isDone)
            {
                yield return null;
            }

            _levelLoadingAsync = null;

            GameController controllerPrefab = GetController();
            if (controllerPrefab == null)
            {
                UnityEngine.Debug.LogError($"Префаб не найден по пути: controllers/{GetDifficultyName()}_GameController");
                yield break;
            }

            _controller = UnityEngine.Object.Instantiate(controllerPrefab);

            if (Camera.main != null)
            {
                UnityEngine.Object.Destroy(Camera.main.gameObject);
            }
            StartCoroutine(_controller.Init());
            yield return new WaitForSeconds(0.1f);
            _introductionView.PlayButton.gameObject.SetActive(true);
        }

        private void Play()
        {
            if (_controller == null)
            {
                return;
            }

            _controller.StartGame();
        }

        private GameController GetController()
        {
            return Resources.Load<GameController>($"controllers/{GetDifficultyName()}_GameController");
        }

        private string GetDifficultyName()
        {
            switch (_gameDifficulty)
            {
                case GameDifficulty.Easy:
                    return "Easy";
                case GameDifficulty.Normal:
                    return "Normal";
                case GameDifficulty.Hard:
                    return "Hard";
                default:
                    return "Normal";
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            _instance = null;
        }
    }
}