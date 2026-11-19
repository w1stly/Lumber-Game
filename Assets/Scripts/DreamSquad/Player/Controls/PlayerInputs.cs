using UnityEngine;

namespace DreamSquad.Player.Controls
{
    public class PlayerInputs
    {
        public float Horizontal;
        public float Vertical;
        public bool IsCrouching;
        public bool IsToJump;
        public bool IsInteract;
        public bool IsDrop;

        public Vector3 AimEulerAngles = Vector3.zero;
        public Vector2 DeltaAimAngles = Vector2.zero;

        public float ScrollDelta;
        public int SlotNumberInput = -1; 

        public void ResetValues()
        {
            Horizontal = 0f;
            Vertical = 0f;
            IsCrouching = false;
            IsToJump = false;
            IsInteract = false;
            IsDrop = false;

            ScrollDelta = 0f;
            SlotNumberInput = -1;
        }
    }
}