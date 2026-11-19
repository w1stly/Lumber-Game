using UnityEngine;

namespace DreamSquad.Interaction
{
    public interface IInteractable
    {
        string Name { get; }
        void Interact(GameObject target);
    }
}
