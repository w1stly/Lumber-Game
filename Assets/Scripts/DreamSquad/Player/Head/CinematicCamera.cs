using System;
using UnityEngine;

namespace DreamSquad.Player.Head
{
    public class CinematicCamera : PlayerCamera<CinematicCamera>
    {
        [SerializeField]
        private Animator _animator;

        public event Action OnCinematicFinished;

        public void PlayCinematic(string trigger)
        {
            SetActive(true);
            _animator.SetTrigger(trigger);
        }

        public void EndCinematic()
        {
            OnCinematicFinished?.Invoke();
            SetActive(false);
        }
    }
}
