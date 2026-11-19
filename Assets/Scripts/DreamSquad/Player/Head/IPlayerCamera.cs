using UnityEngine;

namespace DreamSquad.Player.Head
{
    public interface IPlayerCamera
    {
        void Init(PlayerController playerController);
        void SetActive(bool active);
    }
}
