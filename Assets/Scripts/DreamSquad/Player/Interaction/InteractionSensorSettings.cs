using UnityEngine;

namespace DreamSquad.Player.Interaction
{
    [CreateAssetMenu(fileName = "InteractSensorSettings", menuName = "DreamSquad/Player/Interaction/Settings")]
    public class InteractionSensorSettings : ScriptableObject
    {
        [SerializeField]
        private float _interactionDistance = 2.5f;

        [SerializeField]
        private LayerMask _interactableLayer;

        public float InteractableDistance => _interactionDistance;

        public LayerMask InteractableLayer => _interactableLayer;
    }
}