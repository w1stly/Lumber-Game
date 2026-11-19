using DreamSquad.Game.Door;
using DreamSquad.Interaction;
using DreamSquad.Interaction.Pickable;
using DreamSquad.Player;
using UnityEngine;

namespace DreamSquad.Game.Interactions.Keys
{
    public class DoorKey : PickableItem, IInteractable
    {
        [SerializeField]
        private string _id;

        public string Name => "Key";

        public string Id => _id;

        public void SetKey(string id)
        {
            _id = id;
        }

        public void Interact(GameObject target)
        {
            if (target.TryGetComponent<PlayerController>(out PlayerController controller))
            {
                if (controller != null)
                {
                    PickUp(controller.HandsController);
                }
            }
        }
    }
}
