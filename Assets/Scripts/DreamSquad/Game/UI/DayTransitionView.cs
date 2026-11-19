using System;
using DreamSquad.UI;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using TMPro;

namespace DreamSquad.Game.UI
{
    public class DayTransitionView : View
    {
        [SerializeField]
        private TMP_Text _currentDayText;

        [SerializeField]
        private Image _backgroundImage;

        [SerializeField] private float _textFadeDuration = 1.5f;
        [SerializeField] private float _showDuration = 2.5f;
        [SerializeField] private float _panelFadeDuration = 1.5f;

        private Sequence _sequence;

        public void StartDayTransition(int dayNumber, Action onScreenCovered = null, Action onComplete = null)
        {
            _sequence?.Kill();
            _currentDayText.DOKill();
            _backgroundImage.DOKill();

            Show();

            _currentDayText.text = $"НІЧ {dayNumber}";

            SetAlpha(_currentDayText, 0f);
            SetAlpha(_backgroundImage, 1f);

            _sequence = DOTween.Sequence();

            _sequence.Append(_currentDayText.DOFade(1f, _textFadeDuration));
            _sequence.AppendInterval(_showDuration);
            _sequence.Append(_currentDayText.DOFade(0f, _textFadeDuration));
            _sequence.AppendCallback(() => onScreenCovered?.Invoke());
            _sequence.Append(_backgroundImage.DOFade(0f, _panelFadeDuration));

            _sequence.OnComplete(() =>
            {
                Hide();
                onComplete?.Invoke();
            });
        }

        private void OnDestroy()
        {
            _sequence?.Kill();
        }

        private void SetAlpha(Graphic graphic, float alpha)
        {
            Color color = graphic.color;
            color.a = alpha;
            graphic.color = color;
        }
    }
}