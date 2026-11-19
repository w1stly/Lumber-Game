using DreamSquad.Common;
using DreamSquad.Core;
using DreamSquad.UI;
using System;
using System.Collections;
using UnityEngine;

namespace DreamSquad.Game.UI
{
    public class GameView : ViewContainer
    {
        public static GameView Instance { get; private set; }

        public CanvasGroup CanvasGroup { get; private set; }

        private void Awake()
        {
            CanvasGroup = base.gameObject.GetComponent<CanvasGroup>();
        }

        public static IEnumerator CreateInstance(Transform canvasTransform)
        {
            if (Instance != null)
            {
                throw new Exception("GameView already exists!");
            }
            yield return LazySingleton<ScenePrefab>.Instance.LoadPrefab<GameView>("GameView");
            Instance = LazySingleton<ScenePrefab>.Instance.Singleton<GameView>(canvasTransform);
            Instance.transform.SetAsFirstSibling();
        }

        public override IEnumerator Init()
        {
            yield return base.Init();
        }
    }
}
