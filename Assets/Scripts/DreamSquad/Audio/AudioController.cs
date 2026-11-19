using UnityEngine;

namespace DreamSquad.Audio
{
    public abstract class AudioController : MonoBehaviour
    {
        [SerializeField]
        private SoundsSettings _settings;

        protected SoundsSettings Settings => _settings;

        public abstract void Init();
    }
}
