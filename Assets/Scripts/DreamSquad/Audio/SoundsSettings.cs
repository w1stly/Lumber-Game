using UnityEngine;

namespace DreamSquad.Audio
{
    [CreateAssetMenu(fileName = "SoundsSettings", menuName = "DreamSquad/Audio/SoundsSettings")]
    public class SoundsSettings : ScriptableObject
    {
        [SerializeField]
        private AudioClip _killSound;

        [SerializeField]
        private AudioClip _ambientSound;

        public AudioClip KillSound => _killSound;

        public AudioClip AmbientSound => _ambientSound;
    }
}
