using DreamSquad.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace DreamSquad.Player.Controls
{
    public class KeyboardControl : MonoBehaviour
    {
        [SerializeField] 
        private InputActionReference moveAction;

        [SerializeField] 
        private InputActionReference lookAction;

        [SerializeField] 
        private InputActionReference jumpAction;

        [SerializeField] 
        private InputActionReference crouchAction;

        [SerializeField] 
        private InputActionReference interactAction;

        [SerializeField] 
        private InputActionReference scrollAction;

        [SerializeField]
        private InputActionReference dropAction;

        private void OnEnable()
        {
            moveAction?.action?.Enable();
            lookAction?.action?.Enable();
            jumpAction?.action?.Enable();
            crouchAction?.action?.Enable();
            interactAction?.action?.Enable();
            dropAction?.action?.Enable();

            scrollAction?.action?.Enable();
        }

        private void OnDisable()
        {
            moveAction?.action?.Disable();
            lookAction?.action?.Disable();
            jumpAction?.action?.Disable();
            crouchAction?.action?.Disable();
            interactAction?.action?.Disable();
            dropAction?.action?.Disable();

            scrollAction?.action?.Disable();
        }

        public PlayerInputs GetPlayerInputs()
        {
            PlayerInputs playerInputs = new PlayerInputs();

            if (moveAction == null || moveAction.action == null)
            {
                return playerInputs;
            }

            Vector2 moveInput = moveAction.action.ReadValue<Vector2>();
            moveInput = Vector2.ClampMagnitude(moveInput, 1f);

            playerInputs.Horizontal = moveInput.x;
            playerInputs.Vertical = moveInput.y;

            if (LazySingleton<CursorManager>.Instance?.IsCursorActive == true)
            {
                playerInputs.DeltaAimAngles = Vector2.zero;
                playerInputs.IsCrouching = false;
                playerInputs.IsInteract = false;
                playerInputs.IsDrop = false;
            }
            else
            {
                Vector2 lookDelta = lookAction.action.ReadValue<Vector2>();
                playerInputs.DeltaAimAngles.y = lookDelta.y;
                playerInputs.DeltaAimAngles.x = lookDelta.x;

                playerInputs.IsCrouching = crouchAction.action.IsPressed();
                playerInputs.IsInteract = interactAction.action.IsPressed();
                playerInputs.IsDrop = dropAction.action.IsPressed();
            }

            if (scrollAction != null && scrollAction.action != null)
            {
                playerInputs.ScrollDelta = scrollAction.action.ReadValue<Vector2>().y;
            }

            playerInputs.SlotNumberInput = -1;

            return playerInputs;
        }
    }
}