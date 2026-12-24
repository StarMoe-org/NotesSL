using System;
using System.Runtime.CompilerServices;
using System.Threading;
using Live2D.Cubism.Framework;
using UnityEngine;
using UnityEngine.LowLevel;
using UnityEngine.PlayerLoop;

namespace Live2D.Cubism.Core
{
	[ExecuteInEditMode]
	[CubismDontMoveOnReimport]
	public sealed class CubismModel : MonoBehaviour
	{
		public delegate void DynamicDrawableDataHandler(CubismModel sender, CubismDynamicDrawableData[] data);

		[SerializeField]
		[HideInInspector]
		private CubismMoc _moc;

		[NonSerialized]
		private CubismParameter[] _parameters;

		[NonSerialized]
		private CubismPart[] _parts;

		[NonSerialized]
		private CubismDrawable[] _drawables;

		[NonSerialized]
		private CubismCanvasInformation _canvasInformation;

		private CubismParameterStore _parameterStore;

		[SerializeField]
		private bool _isOverriddenParameterRepeat = true;

		[NonSerialized]
		private static Action _modelUpdateFunctions;

		private CubismTaskableModel TaskableModel { get; set; }

		public CubismParameter[] Parameters
		{
			get
			{
				CubismParameter[] parameters = _parameters;
				if (parameters == null)
				{
					Revive();
					parameters = _parameters;
				}
				return parameters;
			}
			private set
			{
				_parameters = value;
			}
		}

		public CubismPart[] Parts
		{
			get
			{
				CubismPart[] parts = _parts;
				if (parts == null)
				{
					Revive();
					parts = _parts;
				}
				return parts;
			}
			private set
			{
				_parts = value;
			}
		}

		public CubismDrawable[] Drawables
		{
			get
			{
				CubismDrawable[] drawables = _drawables;
				if (drawables == null)
				{
					Revive();
					drawables = _drawables;
				}
				return drawables;
			}
			private set
			{
				_drawables = value;
			}
		}

		private bool CanRevive => _moc != null;

		private bool WasAttachedModelUpdateFunction { get; set; }

		private bool WasJustEnabled { get; set; }

		private int LastTick { get; set; }

		public bool IgnoreModelUpdate { get; set; }

		public event DynamicDrawableDataHandler OnDynamicDrawableData;

		public bool GetOverrideFlagForModelParameterRepeat()
		{
			return _isOverriddenParameterRepeat;
		}

		private void Revive()
		{
			if (TaskableModel == null && CanRevive)
			{
				Reset(_moc);
			}
		}

		private void Reset(CubismMoc moc)
		{
			_moc = moc;
			name = moc.name;
			TaskableModel = new CubismTaskableModel(moc);
			CubismTaskableModel cubismTaskableModel = TaskableModel;
			if (cubismTaskableModel == null || cubismTaskableModel.UnmanagedModel == null)
			{
				return;
			}
			_parameters = GetComponentsInChildren<CubismParameter>();
			CubismParameter[] parameters = _parameters;
			if (parameters == null)
			{
				Revive();
				parameters = _parameters;
			}
			if (parameters.Length <= 0)
			{
				if (transform.Find("Parameters") == null)
				{
					GameObject gameObject = CubismParameter.CreateParameters(TaskableModel.UnmanagedModel);
					gameObject.transform.SetParent(transform);
					_parameters = gameObject.GetComponentsInChildren<CubismParameter>();
					goto IL_0205;
				}
				if (_parameters == null)
				{
					Revive();
				}
			}
			ArrayExtensionMethods.Revive(_parameters, TaskableModel.UnmanagedModel);
			goto IL_0205;
			IL_0389:
			_drawables = GetComponentsInChildren<CubismDrawable>();
			CubismDrawable[] drawables = _drawables;
			if (drawables == null)
			{
				Revive();
				drawables = _drawables;
			}
			if (drawables.Length <= 0)
			{
				if (transform.Find("Drawables") == null)
				{
					GameObject gameObject2 = CubismDrawable.CreateDrawables(TaskableModel.UnmanagedModel);
					gameObject2.transform.SetParent(transform);
					_drawables = gameObject2.GetComponentsInChildren<CubismDrawable>();
					goto IL_050d;
				}
				if (_drawables == null)
				{
					Revive();
				}
			}
			ArrayExtensionMethods.Revive(_drawables, TaskableModel.UnmanagedModel);
			goto IL_050d;
			IL_0205:
			_parts = GetComponentsInChildren<CubismPart>();
			CubismPart[] parts = _parts;
			if (parts == null)
			{
				Revive();
				parts = _parts;
			}
			if (parts.Length <= 0)
			{
				if (transform.Find("Parts") == null)
				{
					GameObject gameObject3 = CubismPart.CreateParts(TaskableModel.UnmanagedModel);
					gameObject3.transform.SetParent(transform);
					_parts = gameObject3.GetComponentsInChildren<CubismPart>();
					goto IL_0389;
				}
				if (_parts == null)
				{
					Revive();
				}
			}
			ArrayExtensionMethods.Revive(_parts, TaskableModel.UnmanagedModel);
			goto IL_0389;
			IL_050d:
			_canvasInformation = new CubismCanvasInformation(TaskableModel.UnmanagedModel);
			RefreshParameterStore();
		}

		public void ForceUpdateNow()
		{
			IgnoreModelUpdate = false;
			WasJustEnabled = true;
			LastTick = -1;
			Revive();
			OnModelUpdate();
		}

		public void RefreshParameterStore()
		{
			_parameterStore = GetComponent<CubismParameterStore>();
			if (!(_parameterStore == null))
			{
				_parameterStore.Refresh();
			}
		}

		private static void OnModelsUpdate()
		{
			_modelUpdateFunctions?.Invoke();
		}

		[RuntimeInitializeOnLoadMethod]
		private static void RegisterCallbackFunction()
		{
			Type typeFromHandle = typeof(CubismModel);
			PlayerLoopSystem.UpdateFunction updateDelegate = OnModelsUpdate;
			PlayerLoopSystem currentPlayerLoop = PlayerLoop.GetCurrentPlayerLoop();
			int num = currentPlayerLoop.subSystemList.Length;
			if (num >= 1)
			{
				long num2 = 0L;
				uint num3 = (uint)num;
				int num4 = 0;
				bool flag = false;
				int num5 = 0;
				while (true)
				{
					if ((uint)num2 >= num3)
					{
						throw new IndexOutOfRangeException();
					}
					if (!(currentPlayerLoop.subSystemList[num4].type != typeof(PreLateUpdate)))
					{
						break;
					}
					int num6 = currentPlayerLoop.subSystemList.Length;
					if (num2 + 1L < num6)
					{
						long num7 = num2 + 1L;
						int num8 = num4 + 1;
						bool flag2 = (((ulong)(num2 + 1L) >> 31) & 1L) != 0L;
						num5++;
						flag = flag2;
						num4 = num8;
						num3 = (uint)num6;
						num2 = num7;
						continue;
					}
					Debug.LogError("CubismModel : Failed to add processing to PlayerLoop.");
					return;
				}
				if (flag)
				{
					Debug.LogError("CubismModel : Failed to add processing to PlayerLoop.");
					return;
				}
				if ((uint)num5 >= (uint)currentPlayerLoop.subSystemList.Length)
				{
					throw new IndexOutOfRangeException();
				}
				Type type = currentPlayerLoop.subSystemList[num4].type;
				PlayerLoopSystem[] array = currentPlayerLoop.subSystemList[num4].subSystemList;
				PlayerLoopSystem.UpdateFunction updateDelegate2 = currentPlayerLoop.subSystemList[num4].updateDelegate;
				IntPtr updateFunction = currentPlayerLoop.subSystemList[num4].updateFunction;
				IntPtr loopConditionFunction = currentPlayerLoop.subSystemList[num4].loopConditionFunction;
				Array.Resize(ref array, array.Length + 1);
				int num9 = array.Length;
				if ((long)(uint)num9 == 0L)
				{
					throw new IndexOutOfRangeException();
				}
				array[num9 + -1] = new PlayerLoopSystem
				{
					type = typeFromHandle,
					updateDelegate = updateDelegate
				};
				if ((uint)num5 >= (uint)currentPlayerLoop.subSystemList.Length)
				{
					throw new IndexOutOfRangeException();
				}
				currentPlayerLoop.subSystemList[num4] = new PlayerLoopSystem
				{
					type = type,
					subSystemList = array,
					updateDelegate = updateDelegate2,
					updateFunction = updateFunction,
					loopConditionFunction = loopConditionFunction
				};
				PlayerLoop.SetPlayerLoop(currentPlayerLoop);
			}
			else
			{
				Debug.LogError("CubismModel : Failed to add processing to PlayerLoop.");
			}
		}

		public void OnUpdate()
		{
			if (!WasAttachedModelUpdateFunction)
			{
				Delegate obj = Delegate.Combine(_modelUpdateFunctions, new Action(OnModelUpdate));
				if (obj is not null)
				{
					if (!(obj is Action))
					{
						throw new InvalidCastException();
					}
					_modelUpdateFunctions = obj as Action;
					if (!(obj is Action))
					{
						throw new InvalidCastException();
					}
				}
				else
				{
					_modelUpdateFunctions = null;
				}
				WasAttachedModelUpdateFunction = true;
			}
			if (WasJustEnabled)
			{
				return;
			}
			CubismTaskableModel cubismTaskableModel = TaskableModel;
			if (cubismTaskableModel != null && cubismTaskableModel.DidExecute)
			{
				CubismTaskableModel cubismTaskableModel2 = TaskableModel;
				CubismParameter[] parameters = _parameters;
				if (parameters == null)
				{
					Revive();
					parameters = _parameters;
				}
				bool flag = cubismTaskableModel2.TryReadParameters(parameters);
				if (_parameterStore != null)
				{
					_parameterStore.RestoreParameters();
				}
				this.OnDynamicDrawableData?.Invoke(this, TaskableModel.DynamicDrawableData);
			}
		}

		private void OnModelUpdate()
		{
			if (IgnoreModelUpdate || TaskableModel == null || (LastTick == Time.frameCount && Application.isPlaying))
			{
				return;
			}
			int frameCount = Time.frameCount;
			CubismTaskableModel cubismTaskableModel = TaskableModel;
			CubismParameter[] parameters = _parameters;
			LastTick = frameCount;
			if (parameters == null)
			{
				Revive();
				parameters = _parameters;
			}
			CubismPart[] parts = _parts;
			if (parts == null)
			{
				Revive();
				parts = _parts;
			}
			bool flag = cubismTaskableModel.TryWriteParametersAndParts(parameters, parts);
			if (!TaskableModel.IsExecuting)
			{
				bool flag2 = WasJustEnabled;
				CubismTaskableModel cubismTaskableModel2 = TaskableModel;
				if (flag2)
				{
					bool flag3 = cubismTaskableModel2.UpdateNow();
					WasJustEnabled = false;
					OnUpdate();
				}
				else
				{
					cubismTaskableModel2.Update();
				}
			}
		}

		private void OnEnable()
		{
			WasJustEnabled = true;
			Revive();
		}

		private void OnDisable()
		{
			if (!WasAttachedModelUpdateFunction)
			{
				return;
			}
			Delegate obj = Delegate.Remove(_modelUpdateFunctions, new Action(OnModelUpdate));
			if (obj is not null)
			{
				if (!(obj is Action))
				{
					throw new InvalidCastException();
				}
				_modelUpdateFunctions = obj as Action;
				if (!(obj is Action))
				{
					throw new InvalidCastException();
				}
			}
			else
			{
				_modelUpdateFunctions = null;
			}
			WasAttachedModelUpdateFunction = false;
		}

		private void OnDestroy()
		{
			CubismTaskableModel cubismTaskableModel = TaskableModel;
			if (cubismTaskableModel != null)
			{
				cubismTaskableModel.ReleaseUnmanaged();
				TaskableModel = null;
			}
		}

		private void OnValidate()
		{
			WasJustEnabled = true;
			Revive();
		}
	}
}
