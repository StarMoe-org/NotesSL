using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace App.Local
{
	public sealed class ActionEvent
	{
		private readonly List<Action> _actions = new List<Action>();

		private int _invokeDepth;

		private bool _hasTombstone;

		public void Invoke()
		{
			List<Action> actions = _actions;
			int invokeDepth = _invokeDepth;
			int count = actions.Count;
			_invokeDepth = invokeDepth + 1;
			if (count < 1)
			{
				Exception ex = null;
				int invokeDepth2 = _invokeDepth;
				_invokeDepth = invokeDepth2 + -1;
				if (invokeDepth2 == 1 && _hasTombstone)
				{
					int num = _actions.RemoveAll((Action x) => x == null);
					_hasTombstone = false;
				}
				if (ex == null)
				{
					return;
				}
				throw ex;
			}
			int num2 = 0;
			try
			{
				while (true)
				{
					_actions[num2]?.Invoke();
					if (count == num2 + 1)
					{
						break;
					}
					num2++;
				}
			}
			finally
			{
				int invokeDepth2 = _invokeDepth;
				_invokeDepth = invokeDepth2 + -1;
				if (invokeDepth2 == 1 && _hasTombstone)
				{
					List<Action> actions2 = _actions;
					int num = actions2.RemoveAll((Action x) => x == null);
					_hasTombstone = false;
				}
			}
		}
	}
}
