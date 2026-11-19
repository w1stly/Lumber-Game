using DreamSquad.Audio;
using DreamSquad.Common;
using UnityEngine;

namespace DreamSquad.Enemy.Audio
{
    public class EnemyAudioController : AudioController
    {
        private const float KillSoundVolume = 0.7f;

        public override void Init()
        {
        }

        public void PlayKillSound()
        {
            if (AudioHelper.Instance == null)
            {
                return;
            }

            AudioHelper.Instance.Play2D(Settings.KillSound, volume: KillSoundVolume);
        }
    }
}