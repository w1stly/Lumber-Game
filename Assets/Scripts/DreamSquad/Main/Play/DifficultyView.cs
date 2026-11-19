using DreamSquad.Game;
using DreamSquad.UI;
using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace DreamSquad.Main
{
    public class DifficultyView : View, IPointerEnterHandler
    {
        [SerializeField]
        private Text _label;

        [SerializeField]
        private Text _description;

        [SerializeField]
        private Image _selectedMarker;

        private GameDifficulty _difficulty;

        public Action<GameDifficulty> OnSelected;

        public void OnPointerClick(PointerEventData eventData)
        {
            OnSelected?.Invoke(_difficulty);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
        }
    }
}
