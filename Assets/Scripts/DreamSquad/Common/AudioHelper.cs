using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

namespace DreamSquad.Common
{
    public class AudioHelper : MonoBehaviour
    {
        private static AudioHelper _instance;

        public static AudioHelper Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = UnityEngine.Object.FindObjectOfType<AudioHelper>();
                    if (_instance == null)
                    {
                        GameObject obj = new GameObject("[AudioHelper]");
                        _instance = obj.AddComponent<AudioHelper>();
                        DontDestroyOnLoad(obj);
                    }
                }
                return _instance;
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            _instance = null;
        }

        [Tooltip("Микшер по умолчанию (например, канал SFX)")]
        public AudioMixerGroup DefaultMixerGroup;

        private readonly Queue<AudioSource> _pool = new Queue<AudioSource>();

        public AudioSource Play2D(AudioClip clip, float volume = 1f, float pitch = 1f)
        {
            return PlaySound(clip, volume, pitch, 0f, Vector3.zero, null);
        }

        public AudioSource Play3D(AudioClip clip, Vector3 position, float volume = 1f, float pitch = 1f, float minDistance = 1f, float maxDistance = 25f)
        {
            AudioSource source = PlaySound(clip, volume, pitch, 1f, position, null);
            if (source != null)
            {
                source.minDistance = minDistance;
                source.maxDistance = maxDistance;
                source.rolloffMode = AudioRolloffMode.Logarithmic;
            }
            return source;
        }

        public AudioSource PlayAttached(AudioClip clip, Transform parent, float volume = 1f, float pitch = 1f)
        {
            return PlaySound(clip, volume, pitch, 1f, parent.position, parent);
        }


        private AudioSource PlaySound(AudioClip clip, float volume, float pitch, float spatialBlend, Vector3 position, Transform parent)
        {
            if (clip == null)
            {
                Debug.LogWarning("[AudioHelper]: Попытка воспроизвести null AudioClip.");
                return null;
            }

            AudioSource source = GetSourceFromPool();

            source.transform.position = position;
            if (parent != null)
            {
                source.transform.SetParent(parent);
            }

            source.clip = clip;
            source.volume = volume;
            source.pitch = pitch;
            source.spatialBlend = spatialBlend;
            source.outputAudioMixerGroup = DefaultMixerGroup;

            source.Play();

            float duration = clip.length / Mathf.Abs(pitch != 0 ? pitch : 1f);

            StartCoroutine(ReturnToPoolRoutine(source, duration));

            return source;
        }

        private AudioSource GetSourceFromPool()
        {
            while (_pool.Count > 0)
            {
                AudioSource source = _pool.Dequeue();
                if (source != null)
                {
                    source.gameObject.SetActive(true);
                    return source;
                }
            }

            GameObject obj = new GameObject("PooledAudioSource");
            obj.transform.SetParent(transform);

            AudioSource newSource = obj.AddComponent<AudioSource>();
            newSource.playOnAwake = false;

            return newSource;
        }

        private IEnumerator ReturnToPoolRoutine(AudioSource source, float delay)
        {
            yield return new WaitForSeconds(delay);

            if (source != null)
            {
                source.Stop();
                source.clip = null;
                source.gameObject.SetActive(false);

                source.transform.SetParent(transform);

                _pool.Enqueue(source);
            }
        }
    }
}