using UnityEngine;

namespace DreamSquad.Core
{
	public abstract class LazySingleton<T> : MonoBehaviour where T : LazySingleton<T>
	{
		private static T _instance;

		public static T Instance
		{
			get
			{
				if ((Object)_instance != (Object)null)
				{
					return _instance;
				}
				GameObject gameObject = new GameObject(typeof(T).Name);
				_instance = gameObject.AddComponent<T>();

                GameObject managersContainer = GameObject.Find("Managers");
                if (managersContainer == null)
                {
                    managersContainer = new GameObject("Managers");
                }

                gameObject.transform.SetParent(managersContainer.transform);
                return _instance;
			}
		}

		public static bool IsInitialized()
		{
			return (Object)_instance != (Object)null;
		}

		protected virtual void OnDestroy()
		{
			_instance = null;
		}
	}
}
