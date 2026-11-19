using DreamSquad.Interaction;
using System;
using UnityEngine;

namespace DreamSquad.Player.Interaction
{
    public class InteractionSensor : MonoBehaviour
    {
        [SerializeField]
        private Camera _playerCamera;

        [SerializeField]
        private InteractionSensorSettings _sensorSettings;

        public IInteractable CurrentTarget { get; private set; }

        public bool HasTarget => CurrentTarget != null;

        private void Update()
        {
            PerformReycast();
        }

        private void PerformReycast()
        {
            Ray ray = new Ray(_playerCamera.transform.position, _playerCamera.transform.forward);

            if(Physics.Raycast(ray, out RaycastHit hit, _sensorSettings.InteractableDistance, _sensorSettings.InteractableLayer))
            {
                IInteractable interactable = hit.collider.GetComponent<IInteractable>();

                if(interactable != null )
                {
                    CurrentTarget = interactable;
                }
                else
                {
                    CurrentTarget = null;
                }
            }
            else
            {
                CurrentTarget = null;
            }
        }
    }
}