using DreamSquad.Core;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DreamSquad.Common
{
	[RequireComponent(typeof(RectTransform))]
	public class ScenePrefab : LazySingleton<ScenePrefab>
	{
		private const string Tag = "ScenePrefab";

		private Canvas _canvas;

		private void Awake()
		{
			_canvas = GameObject.Find("Canvas").GetComponent<Canvas>();
			base.transform.SetParent(_canvas.transform, worldPositionStays: false);
			base.transform.SetAsFirstSibling();
		}

		public IEnumerator LoadPrefab<T>(string sceneName) where T : Component
		{
			if (!SceneManager.GetSceneByName(sceneName).isLoaded)
			{
				if (Log2.LogEnabled)
				{
					Log2.Log("ScenePrefab", $"Loading {sceneName}");
				}
				SceneManager.LoadScene(sceneName, LoadSceneMode.Additive);
			}
			yield return null;
			GameObject[] rootGameObjects = SceneManager.GetSceneByName(sceneName).GetRootGameObjects();
			foreach (GameObject rootObject in rootGameObjects)
			{
				T prefab = rootObject.GetComponentInChildren<T>();
				if (!((UnityEngine.Object)prefab == (UnityEngine.Object)null))
				{
					prefab.gameObject.SetActive(value: false);
					prefab.transform.SetParent(transform, worldPositionStays: false);
				}
			}
			yield return SceneManager.UnloadSceneAsync(sceneName);
		}

		public T Singleton<T>(Transform parent, bool active = true) where T : Component
		{
			T componentInChildren = GetComponentInChildren<T>(includeInactive: true);
			if ((UnityEngine.Object)componentInChildren == (UnityEngine.Object)null)
			{
				throw new InvalidOperationException($"Prefab with type {typeof(T)} not found");
			}
			componentInChildren.transform.SetParent(parent, worldPositionStays: false);
			componentInChildren.gameObject.SetActive(active);
			return componentInChildren;
		}
	}
}
