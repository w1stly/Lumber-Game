using DreamSquad.UI;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace DreamSquad.Game.UI
{
    public class FinalGameView : View
    {
        [SerializeField]
        private Text _resultText;

        [SerializeField]
        private Button _backToMenuButton;

        public void Init()
        {
            _backToMenuButton.onClick.AddListener(delegate
            {
                SceneManager.LoadScene("Main");
            });
        }

        public void Show(bool isVictory)
        {
            if(isVictory)
            {
                _resultText.text = "ВИ ВИГРАЛИ";
            }
            else
            {
                _resultText.text = "ВИ ПРОГРАЛИ";
            }

            base.Show();
        }
    }
}
