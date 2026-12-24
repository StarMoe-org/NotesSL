using System;
using System.Collections.Generic;
using UnityEngine;
using ZLinq;
using ZLinq.Linq;

namespace Fwk
{
	[Serializable]
	public class FiniteStateMachine : IFiniteStateMachine
	{
		private readonly Dictionary<Type, IStateNode> _stateDictionary = new Dictionary<Type, IStateNode>();

		[SerializeField]
		private string _currentStateName;

		private IStateNode _currentStateNode;

		private Type _transitionState;

		private IStateTransitionParam _transitionParam;

		public virtual void Initialize(Type initStateType, params IStateNode[] stateArray)
		{
			if (stateArray.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					IStateNode stateNode = stateArray[(nint)num];
					_stateDictionary.Add(stateNode.GetType(), stateNode);
					if (num2 + 1 >= stateArray.Length)
					{
						break;
					}
					num++;
					num2++;
				}
			}
			IStateNode stateNode2 = _stateDictionary[initStateType];
			stateNode2.Enter(this, null);
			_currentStateName = stateNode2.GetType().Name;
			_currentStateNode = stateNode2;
			OnTransitionState(stateNode2);
		}

		void IFiniteStateMachine.ChangeState<T>(IStateTransitionParam param)
		{
			ChangeStateInternal(typeof(T), param);
		}

		public void ChangeState(Type nextStateType, IStateTransitionParam param = null)
		{
			ChangeStateInternal(nextStateType, param);
		}

		void IFiniteStateMachine.ChangeStateImmediate<T>(IStateTransitionParam param)
		{
			ChangeStateImmediate(typeof(T), param);
		}

		public void Update(float deltaTime)
		{
			if (_transitionState != null)
			{
				if (TryOverrideNextState(_transitionState, out var overrideStateType))
				{
					_transitionState = overrideStateType;
				}
				_currentStateNode?.Exit(this);
				IStateNode stateNode = _stateDictionary[_transitionState];
				_transitionState = null;
				_currentStateNode = stateNode;
				_currentStateName = stateNode.GetType().Name;
				OnTransitionState(stateNode);
				stateNode.Enter(this, _transitionParam);
				_transitionParam = null;
			}
			_currentStateNode?.Update(this, deltaTime);
		}

		public void LateUpdate(float deltaTime)
		{
			_currentStateNode?.LateUpdate(this, deltaTime);
		}

		protected virtual bool TryOverrideNextState(Type nextStateType, out Type overrideStateType)
		{
			overrideStateType = null;
			return false;
		}

		protected virtual void OnTransitionState(IStateNode stateNode)
		{
		}

		public virtual void Shutdown()
		{
			_currentStateNode?.Exit(this);
			using (ValueEnumerator<FromDictionary<Type, IStateNode>, KeyValuePair<Type, IStateNode>> valueEnumerator = _stateDictionary.AsValueEnumerable().GetEnumerator<FromDictionary<Type, IStateNode>, KeyValuePair<Type, IStateNode>>())
			{
				while (true)
				{
					bool flag = valueEnumerator.MoveNext();
					KeyValuePair<Type, IStateNode> current = valueEnumerator.Current;
					if (!flag)
					{
						break;
					}
					current.Value.Dispose();
				}
			}
			_stateDictionary.Clear();
		}

		protected virtual void ChangeStateInternal(Type stateType, IStateTransitionParam param = null)
		{
			_transitionState = stateType;
			_transitionParam = param;
		}

		protected virtual void ChangeStateImmediate(Type stateType, IStateTransitionParam param = null)
		{
			_currentStateNode?.Exit(this);
			IStateNode stateNode = (_currentStateNode = _stateDictionary[stateType]);
			_currentStateName = stateNode.GetType().Name;
			OnTransitionState(stateNode);
			stateNode.Enter(this, null);
		}
	}
}
