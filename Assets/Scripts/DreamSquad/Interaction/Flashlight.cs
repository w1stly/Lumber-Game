using DreamSquad.Interaction.Pickable;
using DreamSquad.Player;
using DreamSquad.Player.Hands;
using UnityEngine;

namespace DreamSquad.Interaction
{
    public class Flashlight : PickableItem, IInteractable
    {
        public string Name => "Ліхтарик";

        public void Interact(GameObject target)
        {
            if(target.TryGetComponent<PlayerController>(out PlayerController controller))
            {
                if(controller != null)
                {
                    PickUp(controller.HandsController);
                }
            }
        }
    }
}
