using System;
using DreamSquad.Core;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using DG.Tweening;

namespace DreamSquad.Game.Effects
{
    public class GameEffectsManager : Singleton<GameEffectsManager>
    {
        private static readonly Color BloodColor = new Color(0.55f, 0f, 0f, 1f);
        private const float TargetVignetteIntensity = 0.65f;
        private const float BloodShockDuration = 0.15f;
        private const float FadeToBlackDuration = 1.0f;

        private Volume _postProcessVolume;

        private Vignette _vignette;
        private ColorAdjustments _colorAdjustments;
        private ChromaticAberration _chromaticAberration;

        private bool _defaultsCaptured;
        private Color _defaultVignetteColor;
        private float _defaultVignetteIntensity;
        private float _defaultVignetteSmoothness;
        private Color _defaultColorFilter;
        private float _defaultPostExposure;
        private float _defaultSaturation;
        private float _defaultChromaticAberration;

        private Sequence _effectsSequence;

        protected override void OnInit()
        {
            FindAndSetupVolume();
        }

        public void FindAndSetupVolume()
        {
            if (_postProcessVolume != null && _postProcessVolume.profile != null)
                return;

            Volume[] volumes = UnityEngine.Object.FindObjectsByType<Volume>(FindObjectsSortMode.None);

            foreach (var vol in volumes)
            {
                if (vol.isGlobal && vol.profile != null)
                {
                    _postProcessVolume = vol;
                    break;
                }
            }

            if (_postProcessVolume == null && volumes.Length > 0)
            {
                _postProcessVolume = volumes[0];
            }

            if (_postProcessVolume == null || _postProcessVolume.profile == null)
            {
                return;
            }

            VolumeProfile profile = _postProcessVolume.profile;

            if (!profile.TryGet(out _vignette))
            {
                _vignette = profile.Add<Vignette>(true);
            }

            if (!profile.TryGet(out _colorAdjustments))
            {
                _colorAdjustments = profile.Add<ColorAdjustments>(true);
            }

            if (!profile.TryGet(out _chromaticAberration))
            {
                _chromaticAberration = profile.Add<ChromaticAberration>(true);
            }

            CaptureDefaultValues();
        }

        private void CaptureDefaultValues()
        {
            if (_defaultsCaptured) return;
            _defaultsCaptured = true;

            if (_vignette != null)
            {
                _defaultVignetteColor = _vignette.color.value;
                _defaultVignetteIntensity = _vignette.intensity.value;
                _defaultVignetteSmoothness = _vignette.smoothness.value;
            }

            if (_colorAdjustments != null)
            {
                _defaultColorFilter = _colorAdjustments.colorFilter.value;
                _defaultPostExposure = _colorAdjustments.postExposure.value;
                _defaultSaturation = _colorAdjustments.saturation.value;
            }

            if (_chromaticAberration != null)
            {
                _defaultChromaticAberration = _chromaticAberration.intensity.value;
            }
        }

        public void PlayKillEffects(float fallDelay, Action onComplete = null)
        {
            if (_postProcessVolume == null)
            {
                FindAndSetupVolume();
            }

            ResetEffects();

            _effectsSequence = DOTween.Sequence();

            if (_vignette != null)
            {
                _vignette.active = true;
                _vignette.color.Override(BloodColor);
                _vignette.smoothness.Override(0.45f);

                _effectsSequence.Join(DOTween.To(
                    () => _vignette.intensity.value,
                    x => _vignette.intensity.Override(x),
                    TargetVignetteIntensity,
                    BloodShockDuration).SetEase(Ease.OutCubic));
            }

            if (_chromaticAberration != null)
            {
                _chromaticAberration.active = true;

                _effectsSequence.Join(DOTween.To(
                    () => _chromaticAberration.intensity.value,
                    x => _chromaticAberration.intensity.Override(x),
                    1f,
                    BloodShockDuration).SetEase(Ease.OutFlash));
            }

            if (_colorAdjustments != null)
            {
                _colorAdjustments.active = true;

                _effectsSequence.Insert(fallDelay * 0.5f, DOTween.To(
                    () => _colorAdjustments.saturation.value,
                    x => _colorAdjustments.saturation.Override(x),
                    -80f,
                    FadeToBlackDuration));

                _effectsSequence.Insert(fallDelay, DOTween.To(
                    () => _colorAdjustments.colorFilter.value,
                    x => _colorAdjustments.colorFilter.Override(x),
                    Color.black,
                    FadeToBlackDuration).SetEase(Ease.InQuad));

                _effectsSequence.Insert(fallDelay, DOTween.To(
                    () => _colorAdjustments.postExposure.value,
                    x => _colorAdjustments.postExposure.Override(x),
                    -5f,
                    FadeToBlackDuration).SetEase(Ease.InQuad));
            }

            if (onComplete != null)
            {
                _effectsSequence.OnComplete(() => onComplete.Invoke());
            }
        }

        public void ResetEffects()
        {
            _effectsSequence?.Kill();

            if (!_defaultsCaptured) return;

            if (_vignette != null)
            {
                _vignette.color.Override(_defaultVignetteColor);
                _vignette.intensity.Override(_defaultVignetteIntensity);
                _vignette.smoothness.Override(_defaultVignetteSmoothness);
            }

            if (_colorAdjustments != null)
            {
                _colorAdjustments.colorFilter.Override(_defaultColorFilter);
                _colorAdjustments.postExposure.Override(_defaultPostExposure);
                _colorAdjustments.saturation.Override(_defaultSaturation);
            }

            if (_chromaticAberration != null)
            {
                _chromaticAberration.intensity.Override(_defaultChromaticAberration);
            }
        }

        private void OnDestroy()
        {
            ResetEffects();
        }
    }
}