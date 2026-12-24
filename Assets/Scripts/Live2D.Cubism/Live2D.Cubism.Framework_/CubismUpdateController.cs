using System;
using System.Collections.Generic;
using Live2D.Cubism.Core;
using UnityEngine;

namespace Live2D.Cubism.Framework
{
	[ExecuteInEditMode]
	public class CubismUpdateController : MonoBehaviour
	{
		private Action _onLateUpdate;

		private bool _isInitialized;

		public void Init()
		{
			if (!_isInitialized)
			{
				if (_onLateUpdate == null)
				{
					Refresh();
				}
				_isInitialized = true;
			}
		}

		public void Refresh()
		{
			CubismModel cubismModel = this.FindCubismModel();
			if (cubismModel == null)
			{
				return;
			}
			_onLateUpdate = null;
			List<ICubismUpdatable> list = new List<ICubismUpdatable>(cubismModel.GetComponents<ICubismUpdatable>());
			CubismUpdateExecutionOrder.SortByExecutionOrder(list);
			foreach (ICubismUpdatable item in list)
			{
				Action onLateUpdate = _onLateUpdate;
				if (item == null)
				{
					throw new NullReferenceException();
				}
				Delegate obj = Delegate.Combine(onLateUpdate, new Action(item.OnLateUpdate));
				if (obj is not null)
				{
					if (!(obj is Action))
					{
						throw new InvalidCastException();
					}
					_onLateUpdate = obj as Action;
					if (!(obj is Action))
					{
						throw new InvalidCastException();
					}
				}
				else
				{
					_onLateUpdate = null;
				}
			}
		}

		public void OnLateUpdate()
		{
			if (_isInitialized)
			{
				_onLateUpdate?.Invoke();
			}
		}
	}
}
