using DreamSquad.Player.Core;
using UnityEngine;

namespace DreamSquad.Player.Head
{
    public class PlayerHeadController : Controller<PlayerHeadController>
    {
        [SerializeField] private PlayerMainCamera _mainCamera;
        [SerializeField] private PlayerHandsCamera _handsCamera;
        [SerializeField] private KillCamera _killCamera;
        [SerializeField] private CinematicCamera _cinematicCamera;

        public override void Init(PlayerController controller)
        {
            base.Init(controller);


            if (_mainCamera != null)
            {
                _mainCamera.Init(controller);
            }
            if (_handsCamera != null)
            {
                _handsCamera.Init(controller);
            }
            if (_killCamera != null)
            {
                _killCamera.Init(controller);
            }
            if (_cinematicCamera != null)
            {
                _cinematicCamera.Init(controller);
                _cinematicCamera.OnCinematicFinished += SetNormalMode;
            }
            SetNormalMode();
        }

        private void OnDestroy()
        {
            if (_cinematicCamera != null)
            {
                _cinematicCamera.OnCinematicFinished -= SetNormalMode;
            }
        }

        public void SetNormalMode()
        {
            if (_mainCamera != null) _mainCamera.SetActive(true);
            if (_handsCamera != null) _handsCamera.SetActive(true);
            if (_cinematicCamera != null) _cinematicCamera.SetActive(false);
            if (_killCamera != null) _killCamera.SetActive(false);
        }

        public void WakeUpPlayer()
        {
            SetNormalMode();
            if (_mainCamera != null)
            {
                _mainCamera.PlayWakeUpSequence();
            }
        }

        public void SetCinematicMode(string trigger)
        {
            if (_mainCamera != null) _mainCamera.SetActive(false);
            if (_handsCamera != null) _handsCamera.SetActive(false);
            if (_killCamera != null) _killCamera.SetActive(false);

            if (_cinematicCamera != null) _cinematicCamera.PlayCinematic(trigger);
        }

        public void SetKillMode(Transform enemyFace)
        {
            if (_mainCamera != null) _mainCamera.SetActive(false);
            if (_handsCamera != null) _handsCamera.SetActive(false);
            if (_cinematicCamera != null) _cinematicCamera.SetActive(false);

            if (_killCamera != null)
            {
                _killCamera.ActivateKillSequence(enemyFace);
            }
        }
    }
}