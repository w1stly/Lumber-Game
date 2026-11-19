using System;
using JetBrains.Annotations;
using UnityEngine;

namespace DreamSquad.UI
{
	public class ViewPool<T> where T : View
	{
		private readonly T[] _pool;

		private int _iteratorIndex;

		public T[] Items { get; private set; } = new T[0];

		public int Count { get; private set; }

		public ViewPool([NotNull] T viewPrefab, int count)
		{
			if (viewPrefab == null)
			{
				throw new ArgumentNullException("viewPrefab");
			}
			_pool = new T[count];
			Count = count;
			for (int i = 0; i < count; i++)
			{
				T val = UnityEngine.Object.Instantiate(viewPrefab, viewPrefab.transform.parent, false);
				Hide(val);
				_pool[i] = val;
			}
			Hide(viewPrefab);
		}

		public T[] GetItems(int lenght)
		{
			if (lenght > _pool.Length)
			{
				throw new IndexOutOfRangeException("Pool size exceeded, can't return " + lenght + " elements, pool size is " + _pool.Length);
			}
			_iteratorIndex = 0;
			Items = new T[lenght];
			int i;
			for (i = 0; i < lenght; i++)
			{
				Items[i] = _pool[i];
				Show(Items[i]);
			}
			while (i < _pool.Length)
			{
				Hide(_pool[i++]);
			}
			return Items;
		}

		public void Clear()
		{
			GetItems(0);
		}

		protected virtual void Show(T view)
		{
			view.Show();
		}

		protected virtual void Hide(T view)
		{
			view.Hide();
		}

		public void BeginIteration()
		{
			_iteratorIndex = 0;
		}

		public T GetNext()
		{
			if (!HasNext())
			{
				throw new IndexOutOfRangeException(string.Format("Pool size exceeded, can't return {0} element, pool size is {1}", _iteratorIndex, _pool.Length));
			}
			T val = _pool[_iteratorIndex++];
			Show(val);
			return val;
		}

		public bool HasNext()
		{
			return _iteratorIndex < _pool.Length;
		}

		public void EndIteration()
		{
			for (int i = _iteratorIndex; i < _pool.Length; i++)
			{
				Hide(_pool[i]);
			}
		}
	}
}
