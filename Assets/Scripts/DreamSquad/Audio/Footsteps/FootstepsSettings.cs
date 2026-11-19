using UnityEngine;
using System.Collections.Generic;

namespace DreamSquad.Audio.Footsteps
{
    [CreateAssetMenu(fileName = "Footsteps Settings", menuName = "DreamSquad/Audio/FootstepsSettings")]
    public class FootstepsSettings : ScriptableObject
    {
        [SerializeField]
        private List<FootstepSounds> _footstepSounds;

        public IReadOnlyList<FootstepSounds> FootstepSounds => _footstepSounds;

        private Dictionary<string, FootstepSounds> _footstepsDictionary;

        private void InitializeDictionary()
        {
            _footstepsDictionary = new Dictionary<string, FootstepSounds>(_footstepSounds.Count);
            foreach (var item in _footstepSounds)
            {
                if (!string.IsNullOrEmpty(item.Surface) && !_footstepsDictionary.ContainsKey(item.Surface))
                {
                    _footstepsDictionary.Add(item.Surface, item);
                }
            }
        }

        public AudioClip GetStepBySurface(string surface)
        {
            if (_footstepsDictionary == null || _footstepsDictionary.Count != _footstepSounds.Count)
            {
                InitializeDictionary();
            }

            if (_footstepsDictionary.TryGetValue(surface, out FootstepSounds footstepSounds))
            {
                if (footstepSounds.Sounds == null || footstepSounds.Sounds.Count == 0)
                {
                    Debug.LogWarning($"[{nameof(FootstepsSettings)}]: No audio clips assigned for surface '{surface}'.");
                    return null;
                }

                return footstepSounds.Sounds[UnityEngine.Random.Range(0, footstepSounds.Sounds.Count)];
            }

            Debug.LogWarning($"[{nameof(FootstepsSettings)}]: Footsteps settings not found for surface '{surface}'.");
            return null;
        }
    }
}