using UnityEngine;

namespace DreamSquad.Player.Core
{
    public class Controller<T> : MonoBehaviour, IController where T : Controller<T>
    {
        public static T Instance = null!;

        [HideInInspector]
        public PlayerController PlayerController = null!;

        private bool _isEnabled;

        public virtual bool IsEnabled
        {
            get
            {
                return _isEnabled;
            }
            set
            {
                _isEnabled = value;
            }
        }

        public virtual void Init(PlayerController controller)
        {
            PlayerController = controller;
            Instance = (T)this;
        }

        public virtual void Update()
        {
        }
    }
}
