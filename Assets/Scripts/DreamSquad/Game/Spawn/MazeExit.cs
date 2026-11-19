using DreamSquad.Player;
using System;
using UnityEngine;

namespace DreamSquad.Game.Spawn
{
    public class MazeExit : MonoBehaviour
    {
        public event Action onReached;

        void OnTriggerEnter(Collider other)
        {
            if (other.GetComponent<PlayerController>() == null) return;
            onReached?.Invoke();
        }
    }
}
