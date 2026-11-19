using DreamSquad.Player.Core;
using UnityEngine;

namespace DreamSquad.Player.Controls
{
    [RequireComponent(typeof(KeyboardControl))]
    public class ControlsController : Controller<ControlsController>
    {
        private KeyboardControl _keyboard;

        private bool _canControl = true;

        public bool CanControl
        {
            get
            {
                return _canControl;
            }
            set
            {
                _canControl = value;
            }
        }

        public override void Init(PlayerController controller)
        {
            base.Init(controller);
            _keyboard = GetComponent<KeyboardControl>();
        }

        public override void Update()
        {
            if (PlayerController == null)
            {
                return;
            }
            PlayerInputs inputs = GetKeyboardInputs();
            PlayerInputs playerInputs = inputs;
            playerInputs.DeltaAimAngles *= 2;
            float invertMultiplier = 1f;
            playerInputs.DeltaAimAngles *= invertMultiplier;

            if (_canControl)
            {
                PlayerController.SetInputs(playerInputs);
            }
            else
            {
                PlayerController.SetInputs(new PlayerInputs());
            }
        }

        public PlayerInputs GetKeyboardInputs()
        {
            return _keyboard.GetPlayerInputs();
        }
    }
}
