using DreamSquad.Interaction;
using UnityEngine;

namespace DreamSquad.Game.Door
{
    public class DoorPartInteractable : MonoBehaviour, IInteractable
    {
        [SerializeField] private DoorController _doorController;

        public string Name => _doorController != null ? _doorController.Name : "Двері";

        private void Awake()
        {
            if (_doorController == null)
                _doorController = GetComponentInParent<DoorController>();
        }

        public void Interact(GameObject target)
        {
            if (_doorController != null)
                _doorController.Interact(target);
        }
    }
}