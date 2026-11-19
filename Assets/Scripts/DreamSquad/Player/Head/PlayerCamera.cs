using System;
using UnityEngine;

namespace DreamSquad.Player.Head
{
    public class PlayerCamera<T> : MonoBehaviour, IPlayerCamera where T : PlayerCamera<T>
    {
        [SerializeField]
        protected Camera _camera;

        public Camera Camera => _camera;

        public static T Instance { get; private set; }

        public PlayerController PlayerController { get; private set; }

        public bool IsActive { get; private set; }

        public virtual void Init(PlayerController controller)
        {
            PlayerController = controller;
            Instance = (T)this;
        }
        public virtual void SetActive(bool active)
        {
            IsActive = active;

            if (_camera != null)
            {
                _camera.enabled = active;
            }

            this.enabled = active;

            gameObject.SetActive(active);
        }

        protected virtual void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }
    }
}