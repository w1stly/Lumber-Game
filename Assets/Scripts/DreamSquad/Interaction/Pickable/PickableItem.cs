using DreamSquad.Player.Hands;
using System;
using UnityEngine;

namespace DreamSquad.Interaction.Pickable
{
    public class PickableItem : MonoBehaviour, IPickable
    {
        [SerializeField]
        private Vector3 _handPositionOffset;

        [SerializeField] 
        private Vector3 _handRotationOffset;

        public Vector3 HandPositionOffset => _handPositionOffset;
        public Vector3 HandRotationOffset => _handRotationOffset;

        public virtual void PickUp(HandsController controller)
        {
            controller.Get(this);
        }
    }
}
