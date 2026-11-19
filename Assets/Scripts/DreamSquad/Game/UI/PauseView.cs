using DreamSquad.UI;
using System;
using UnityEngine;

namespace DreamSquad.Game.UI
{
    public class PauseView : View
    {
        [SerializeField]
        private DreamSquad.UI.TabButton _resumeButton;

        [SerializeField]
        private DreamSquad.UI.TabButton _settingsButton;

        [SerializeField]
        private DreamSquad.UI.TabButton _exitButton;

        public Action OnResumeEvent;

        public Action OnSettingEvent;

        public Action OnExitEvent;

        public void Init()
        {
            _resumeButton.OnSelected += delegate
            {
                OnResumeEvent?.Invoke();
            };

            _settingsButton.OnSelected += delegate
            {
                OnSettingEvent?.Invoke();
            };

            _exitButton.OnSelected += delegate
            {
                OnExitEvent?.Invoke();
            };

        }
    }
}
