using DG.Tweening;
using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace DreamSquad.UI
{
    public class TabButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
    {
        [SerializeField]
        private bool _isSelectable = true;

        [SerializeField]
        private Image _marker;

        [SerializeField]
        private Image _background;

        [SerializeField]
        private Text _text;

        [SerializeField]
        private float _fadeDuration = 0.2f;

        [SerializeField]
        private Color _normalColor = new Color32(45, 45, 45, 255);

        [SerializeField]
        private Color _hoverColor = new Color32(80, 80, 80, 255);

        [SerializeField]
        private Color _selectedColor = new Color32(168, 32, 26, 255);

        [SerializeField, Range(0f, 1f)]
        private float _normalBgAlpha = 0f;

        [SerializeField, Range(0f, 1f)]
        private float _hoverBgAlpha = 0.4f;

        [SerializeField, Range(0f, 1f)]
        private float _selectedBgAlpha = 1f;

        public bool IsSelected { get; private set; } = false;

        public event Action OnSelected;

        private void Awake()
        {
            IsSelected = false;
            ApplyVisuals(_normalColor, _normalBgAlpha, instant: true);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (IsSelected) return;

            Select();
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (IsSelected) return;

            ApplyVisuals(_hoverColor, _hoverBgAlpha);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (IsSelected) return;

            ApplyVisuals(_normalColor, _normalBgAlpha);
        }

        public void Select()
        {
            if(_isSelectable)
            {
                IsSelected = true;
            }
            ApplyVisuals(_selectedColor, _selectedBgAlpha);
            OnSelected?.Invoke();
        }

        public void UnSelect()
        {
            IsSelected = false;
            ApplyVisuals(_normalColor, _normalBgAlpha);
        }

        private void ApplyVisuals(Color textColor, float bgAlpha, bool instant = false)
        {
            if (_text != null)
            {
                _text.DOKill();

                if (instant)
                {
                    _text.color = textColor;
                }
                else
                {
                    _text.DOColor(textColor, _fadeDuration)
                        .SetEase(Ease.OutQuad)
                        .SetUpdate(true);
                }
            }

            if (_background != null)
            {
                _background.DOKill();

                if (instant)
                {
                    Color bgColor = _background.color;
                    bgColor.a = bgAlpha;
                    _background.color = bgColor;
                }
                else
                {
                    _background.DOFade(bgAlpha, _fadeDuration)
                        .SetEase(Ease.OutQuad)
                        .SetUpdate(true);
                }
            }

            if(_marker != null)
            {
                _marker.DOKill();

                if (instant)
                {
                    Color bgColor = _marker.color;
                    bgColor.a = bgAlpha;
                    _marker.color = bgColor;
                }
                else
                {
                    _marker.DOFade(bgAlpha, _fadeDuration)
                        .SetEase(Ease.OutQuad)
                        .SetUpdate(true);
                }
            }
        }

        private void OnDestroy()
        {
            if (_text != null) _text.DOKill();
            if (_background != null) _background.DOKill();
        }
    }
}