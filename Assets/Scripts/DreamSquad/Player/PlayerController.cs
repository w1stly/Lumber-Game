using DreamSquad.Common;
using DreamSquad.Player.Controls;
using DreamSquad.Player.Aim;
using DreamSquad.Player.Head;
using DreamSquad.Player.Movement;
using DreamSquad.Player.Interaction;
using DreamSquad.Player.Hands;
using DreamSquad.Audio.Footsteps;
using UnityEngine;

namespace DreamSquad.Player
{
    public class PlayerController : MonoBehaviour
    {
        [SerializeField]
        private CharacterController _characterController;

        [SerializeField]
        private PlayerHeadController _headController;

        [SerializeField]
        private HandsController _handsController;

        [SerializeField]
        private InteractorController _interactorController;

        [SerializeField]
        private ControlsController _controlsController;

        [SerializeField]
        private AimController _aimController;

        [SerializeField]
        private MovementController _movementController;

        [SerializeField]
        private FootstepsController _footstepsController;

        [SerializeField]
        private SurfaceSensor _surfaceSensor;

        private string _surface;

        private PlayerInputs _inputs;

        public PlayerInputs Inputs => _inputs;

        public ControlsController ControlsController => _controlsController;

        public PlayerHeadController HeadController => _headController;

        public HandsController HandsController => _handsController;

        public InteractorController InteractorController => _interactorController;

        public AimController AimController => _aimController;

        public MovementController MovementController => _movementController;

        public FootstepsController FootstepsController => _footstepsController;

        public CharacterController CharacterController { get { return _characterController; } }

        public string Surface => _surface;

        public void Init()
        {
            InitControllers();
        }

        private void InitControllers()
        {
            ControlsController.Init(this);
            HeadController.Init(this);
            HandsController.Init(this);
            InteractorController.Init(this);
            AimController.Init(this);
            MovementController.Init(this);
            FootstepsController.Init();

            PlayerCamera<PlayerMainCamera>.Instance.OnFootstep += HandleFootstep;
            PlayerCamera<PlayerMainCamera>.Instance.OnHeadMovementUpdated += HandsController.SyncWithHead;
        }

        private void HandleFootstep()
        {
            if (_surfaceSensor != null)
            {
                _surface = _surfaceSensor.DetectByTag();
            }

            FootstepsController.Play(_surface, MovementController.IsCrouching);
        }

        public void SetInputs(PlayerInputs inputs)
        {
            InteractorController.SetInputs(inputs);
            HandsController.SetInputs(inputs);
            AimController.SetInputs(inputs);
            MovementController.SetInputs(inputs);
        }

        public void Dead()
        {
            ControlsController.CanControl = false;
            HandsController.DropAll();
        }

        private void OnDestroy()
        {
            if (PlayerCamera<PlayerMainCamera>.Instance != null)
            {
                PlayerCamera<PlayerMainCamera>.Instance.OnFootstep -= HandleFootstep;
                PlayerCamera<PlayerMainCamera>.Instance.OnHeadMovementUpdated -= HandsController.SyncWithHead;
            }
        }
    }
}