using System;
using System.Collections;
using System.Collections.Generic;

namespace DreamSquad.UI
{
	public class ViewContainer : View
	{
		private readonly Dictionary<Type, View> _views = new Dictionary<Type, View>();

		private bool _initialized;

		public virtual IEnumerator Init()
		{
			_initialized = true;
			for (int i = 0; i < transform.childCount; i++)
			{
				View view = transform.GetChild(i).GetComponent<View>();
				if (view != null)
				{
					_views[view.GetType()] = view;
					view.gameObject.SetActive(true);
				}
			}
			yield return null;
			for (int j = 0; j < transform.childCount; j++)
			{
				View view2 = transform.GetChild(j).GetComponent<View>();
				if (view2 != null)
				{
					_views[view2.GetType()] = view2;
					view2.gameObject.SetActive(false);
				}
			}
		}

		public T GetView<T>() where T : View
		{
			CheckInitialized();
			View value;
			if (_views.TryGetValue(typeof(T), out value))
			{
				return (T)value;
			}
			throw new KeyNotFoundException(string.Format("View {0} not found", typeof(T).Name));
		}

		protected void CheckInitialized()
		{
			if (!_initialized)
			{
				throw new InvalidOperationException("Not initialized yet");
			}
		}
	}
}
