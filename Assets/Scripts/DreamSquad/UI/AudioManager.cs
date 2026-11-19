using DreamSquad.Audio;
using DreamSquad.Core;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DreamSquad.UI
{
    public class AudioManager : LazySingleton<AudioManager>
    {
        private SoundsSettings soundSettings;

        private AudioSource ambientSource;


        private void Awake()
        {
            soundSettings = Resources.Load<SoundsSettings>("settings/SoundsSettings");
            if(soundSettings == null)
            {
                Debug.Log($"[{nameof(AudioManager)}] SoundsSettings is null");
            }
        }

        public void PlayAmbient()
        {
            if (ambientSource != null) return;

            ambientSource = new GameObject("Ambient").AddComponent<AudioSource>();
            ambientSource.loop = true;
            ambientSource.volume = 0.2f;
            ambientSource.clip = soundSettings.AmbientSound;
            ambientSource.Play();
        }
    }
}
