using DreamSquad.Game;
using DreamSquad.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DreamSquad.Main
{
    public class MainController : MonoBehaviour
    {
        [SerializeField] 
        private MainMazeBackground _mazeBackground;

        [SerializeField]
        private DreamSquad.UI.TabButton _playButton;

        [SerializeField]
        private DreamSquad.UI.TabButton _quitButton;

        [SerializeField]
        private TMP_Text _versionText;

        private void Awake()
        {
            _mazeBackground.StartBackground();
            _playButton.OnSelected += delegate
            {
                GameManager.InitGame(GameDifficulty.Normal);
            };
            _quitButton.OnSelected += delegate
            {
                Application.Quit();
            };
            _versionText.text = $"{Application.version}";
        }
    }
}
