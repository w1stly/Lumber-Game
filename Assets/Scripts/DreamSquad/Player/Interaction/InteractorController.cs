using DreamSquad.Player.Controls;
using DreamSquad.Player.Core;
using UnityEngine;

namespace DreamSquad.Player.Interaction
{
    public class InteractorController : Controller<InteractorController>
    {
        [SerializeField]
        private InteractionSensor _sensor;

        private PlayerInputs _inputs = new PlayerInputs();

        public void SetInputs(PlayerInputs inputs)
        {
            _inputs = inputs;
        }

        public override void Update()
        {
            if (_inputs == null) return;
            HandleInteract();
        }

        private void HandleInteract()
        {
            if(_inputs.IsInteract)
            {
                if(_sensor.HasTarget)
                {
                    _sensor.CurrentTarget.Interact(PlayerController.gameObject);
                }
            }
        }
    }
}
