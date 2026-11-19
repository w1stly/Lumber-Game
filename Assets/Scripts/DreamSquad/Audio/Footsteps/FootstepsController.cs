using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Audio;

namespace DreamSquad.Audio.Footsteps
{
    public class FootstepsController : MonoBehaviour
    {
        [SerializeField] 
        private Transform _feetTransform;

        [SerializeField] 
        private FootstepsSettings _settings;

        [Tooltip("Микшер для вывода звука (например, SFX)")]
        [SerializeField] 
        private AudioMixerGroup _audioMixerGroup;

        [Tooltip("0 = 2D звук (везде), 1 = 3D звук (в пространстве)")]
        [SerializeField, Range(0f, 1f)] 
        private float _spatialBlend = 1f;

        [SerializeField, Range(0f, 1f)] 
        private float _baseVolume = 1f;

        [Tooltip("Случайное отклонение громкости при каждом шаге")]
        [SerializeField, Range(0f, 0.5f)] 
        private float _volumeVariance = 0.1f;
        [Tooltip("Случайное отклонение высоты тона при каждом шаге")]

        [SerializeField, Range(0f, 0.5f)] 
        private float _pitchVariance = 0.1f;

        private AudioSource _audioSource;

        public void Init()
        {
            if (_feetTransform == null)
            {
                Debug.LogError($"[{nameof(FootstepsController)}]: Feet transform is null on {gameObject.name}");
                return;
            }

            if (_settings == null)
            {
                Debug.LogError($"[{nameof(FootstepsController)}]: Footsteps Settings is not assigned on {gameObject.name}");
                return;
            }

            SetupAudioSource();
        }

        private void SetupAudioSource()
        {
            if (_feetTransform.TryGetComponent<AudioSource>(out _audioSource))
            {
                if(_audioSource == null)
                {
                    _audioSource = _feetTransform.AddComponent<AudioSource>();
                }
            }

            _audioSource.playOnAwake = false;
            _audioSource.spatialBlend = _spatialBlend;

            if (_audioMixerGroup != null)
            {
                _audioSource.outputAudioMixerGroup = _audioMixerGroup;
            }
        }

        public void Play(string surface, bool isCrouch = false)
        {
            if (_settings == null || _audioSource == null) return;

            AudioClip clip = _settings.GetStepBySurface(surface);

            if (clip != null)
            {
                _audioSource.pitch = 1f + Random.Range(-_pitchVariance, _pitchVariance);

                float volume = _baseVolume + Random.Range(-_volumeVariance, _volumeVariance);
                volume = Mathf.Clamp01(volume);

                _audioSource.PlayOneShot(clip, !isCrouch ? volume : (volume / 4));
            }
        }
    }
}