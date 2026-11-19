using DreamSquad.Player.Hands;
using UnityEngine;

namespace DreamSquad.Interaction.Pickable
{
    public interface IPickable
    {
        Vector3 HandPositionOffset { get; }

        Vector3 HandRotationOffset { get; }

        void PickUp(HandsController controller);
    }
}
