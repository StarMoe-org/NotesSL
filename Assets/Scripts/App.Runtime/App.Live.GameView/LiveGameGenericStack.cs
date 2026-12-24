using System.Collections.Generic;

namespace App.Live.GameView
{
	public class LiveGameGenericStack<T> where T : class, ILiveGameStackElement, new()
	{
		private readonly Stack<T> _stack;

		private readonly int _addingCapacity;

		public LiveGameGenericStack(int initCapacity, int addingCapacity)
		{
			_addingCapacity = addingCapacity;
			_stack = new Stack<T>(initCapacity);
			AddStack(initCapacity);
		}

		private void AddStack(int count)
		{
			if (count < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				T item = new T();
				item.Initialize();
				_stack.Push(item);
				if (num + 1 == count)
				{
					break;
				}
				num++;
			}
		}

		public T Rent()
		{
			Stack<T> stack = _stack;
			if (stack.Count == 0)
			{
				AddStack(_addingCapacity);
				stack = _stack;
			}
			T result = stack.Pop();
			result.OnRent();
			return result;
		}

		public void Return(T element)
		{
			element.OnReturn();
			_stack.Push(element);
		}
	}
}
