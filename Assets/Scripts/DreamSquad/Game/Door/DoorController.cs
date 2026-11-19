using DreamSquad.Game.Interactions;
using DreamSquad.Interaction;
using DreamSquad.Player;
using UnityEngine;
using DG.Tweening;
using DreamSquad.Game.Interactions.Keys;

namespace DreamSquad.Game.Door
{
    public class DoorController : MonoBehaviour, IInteractable
    {
        public string Name => "Двері";

        [Header("Ключ")]
        [SerializeField] private string _keyId;
        [SerializeField] private bool _lockOnAwake;
        [SerializeField] private bool _consumeKeyOnUnlock = true;

        [Header("Створки дверей (pivot должен быть на петлях)")]
        [SerializeField] private Transform _leftDoor;
        [SerializeField] private Transform _rightDoor;

        [Header("Анимация")]
        [SerializeField] private float _openAngle = 90f;
        [SerializeField] private bool _invertDirection = false;
        [SerializeField] private float _animationDuration = 0.5f;

        [Header("Звуки")]
        [SerializeField] private AudioClip _openSound;
        [SerializeField] private AudioClip _closeSound;
        [SerializeField] private AudioClip _lockedSound;
        [SerializeField] private AudioClip _unlockSound;

        private AudioSource source;
        private bool locked;
        private bool opened;
        private bool isAnimating;

        private Vector3 leftClosedEuler;
        private Vector3 rightClosedEuler;

        private void Awake()
        {
            source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 1f;

            if (_leftDoor != null) leftClosedEuler = _leftDoor.localEulerAngles;
            if (_rightDoor != null) rightClosedEuler = _rightDoor.localEulerAngles;

            locked = _lockOnAwake;
        }

        public void SetKey(string keyId)
        {
            _lockOnAwake = true;
            _keyId = keyId;
            locked = true;
        }

        public void Interact(GameObject target)
        {
            if (isAnimating) return;

            if (locked)
            {
                if (PlayerHasKey(target, _keyId))
                {
                    locked = false;
                    PlaySound(_unlockSound);
                    Open();
                }
                else
                {
                    PlaySound(_lockedSound);
                    ShakeLocked();
                }
            }
            else
            {
                if (opened) Close();
                else Open();
            }
        }

        private void Open()
        {
            opened = true;
            isAnimating = true;
            PlaySound(_openSound);

            float dir = _invertDirection ? -1f : 1f;
            Sequence seq = DOTween.Sequence();

            if (_leftDoor != null)
                seq.Join(_leftDoor.DOLocalRotate(leftClosedEuler + new Vector3(0f, -_openAngle * dir, 0f), _animationDuration).SetEase(Ease.OutQuad));

            if (_rightDoor != null)
                seq.Join(_rightDoor.DOLocalRotate(rightClosedEuler + new Vector3(0f, _openAngle * dir, 0f), _animationDuration).SetEase(Ease.OutQuad));

            seq.OnComplete(() => isAnimating = false);
        }

        private void Close()
        {
            opened = false;
            isAnimating = true;
            PlaySound(_closeSound);

            Sequence seq = DOTween.Sequence();

            if (_leftDoor != null)
                seq.Join(_leftDoor.DOLocalRotate(leftClosedEuler, _animationDuration).SetEase(Ease.InOutQuad));

            if (_rightDoor != null)
                seq.Join(_rightDoor.DOLocalRotate(rightClosedEuler, _animationDuration).SetEase(Ease.InOutQuad));

            seq.OnComplete(() => isAnimating = false);
        }

        private void ShakeLocked()
        {
            isAnimating = true;
            Sequence seq = DOTween.Sequence();

            if (_leftDoor != null)
                seq.Join(_leftDoor.DOShakeRotation(0.2f, new Vector3(0f, 2f, 0f)));

            if (_rightDoor != null)
                seq.Join(_rightDoor.DOShakeRotation(0.2f, new Vector3(0f, 2f, 0f)));

            seq.OnComplete(() => isAnimating = false);
        }

        private void PlaySound(AudioClip clip)
        {
            if (clip != null && source != null)
            {
                source.PlayOneShot(clip);
            }
        }

        private bool PlayerHasKey(GameObject target, string requiredKey)
        {
            if (string.IsNullOrEmpty(requiredKey)) return true;

            var controller = target.GetComponentInParent<PlayerController>();
            if (controller == null || controller.HandsController == null) return false;

            return controller.HandsController.TryGetItem<DoorKey>(
                key => key.Id == requiredKey,
                consume: _consumeKeyOnUnlock
            );
        }
    }
}