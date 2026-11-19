using System;
using System.Collections.Concurrent;
using UnityEngine;

namespace DreamSquad.Common
{
	public class Log2 : MonoBehaviour
	{
		private static Log2 _instance;

		private ConcurrentQueue<Exception> _exceptions = new ConcurrentQueue<Exception>();

		public static Log2 Instance
		{
			get
			{
				if (_instance != null)
				{
					return _instance;
				}
				GameObject gameObject = new GameObject(typeof(Log2).Name);
				_instance = gameObject.AddComponent<Log2>();
				UnityEngine.Object.DontDestroyOnLoad(_instance.gameObject);
				return _instance;
			}
		}

		public static bool DebugEnabled => UnityEngine.Debug.unityLogger.logEnabled;

		public static bool LogEnabled => UnityEngine.Debug.unityLogger.logEnabled;

		public static void Exception(Exception ex)
		{
			Instance._exceptions.Enqueue(ex);
		}

		public static void Log(string logTag, object message)
		{
			Instance.LogInternal(logTag, message);
		}

		public static void Error(string logTag, object message)
		{
			Instance.LogError(logTag, message);
		}

		public static void Warning(string logTag, object message)
		{
			Instance.LogWarning(logTag, message);
		}

		private void LogInternal(string logTag, object message)
		{
			if (Debug.unityLogger.logEnabled)
			{
				UnityEngine.Debug.unityLogger.Log(logTag, message);
			}
		}

		public void LogWarning(string logTag, object message)
		{
			if (Debug.unityLogger.logEnabled)
			{
				UnityEngine.Debug.unityLogger.LogWarning(logTag, message);
			}
		}

		public void LogError(string logTag, object message, UnityEngine.Object context)
		{
			if (Debug.unityLogger.logEnabled)
			{
				UnityEngine.Debug.unityLogger.LogError(logTag, message, context);
			}
		}

		public void LogError(string logTag, object message)
		{
			if (Debug.unityLogger.logEnabled)
			{
				UnityEngine.Debug.unityLogger.LogError(logTag, message);
			}
		}

		private void Update()
		{
			if (_exceptions.TryDequeue(out Exception result))
			{
				throw result;
			}
		}

		protected virtual void OnDestroy()
		{
			_instance = null;
		}
	}
}
