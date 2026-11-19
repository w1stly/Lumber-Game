using DreamSquad.UI;
using System;
using UnityEngine;
using UnityEngine.UI;

namespace DreamSquad.Game.UI
{
    public class IntroductionView : View
    {
        [SerializeField]
        private Text _prehistoryText;

        [SerializeField]
        private Button _playButton;

        public Action PlayEvent;

        public Button PlayButton => _playButton;

        public void Init()
        {
            _playButton.onClick.AddListener(delegate
            {
                PlayEvent?.Invoke();
            });
        }
    }
}
