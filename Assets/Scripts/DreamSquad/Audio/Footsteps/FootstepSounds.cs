using System;
using System.Collections.Generic;
using UnityEngine;

namespace DreamSquad.Audio.Footsteps
{
    [Serializable]
    public class FootstepSounds
    {
        [SerializeField]
        private string _surface;

        [SerializeField]
        private List<AudioClip> _sounds;

        public string Surface => _surface;

        public List<AudioClip> Sounds => _sounds;
    }
}
