using System;
using Live2D.Cubism.Core;
using Live2D.Cubism.Framework;
using Live2D.CubismMotionSyncPlugin.Framework.Processor;
using Live2D.CubismMotionSyncPlugin.Framework.Processor.CRI;
using UnityEngine;

namespace Live2D.CubismMotionSyncPlugin.Framework
{
	public class CubismMotionSyncController : MonoBehaviour, ICubismUpdatable
	{
		[SerializeField]
		[HideInInspector]
		private CubismMotionSyncData _motionSyncData;

		[SerializeField]
		[HideInInspector]
		private ICubismMotionSyncProcessor[] _processors;

		public bool IsMotionSyncEnabled;

		private CubismModel _model { get; set; }

		public CubismMotionSyncData MotionSyncData
		{
			get
			{
				return _motionSyncData;
			}
			set
			{
				_motionSyncData = value;
			}
		}

		public ICubismMotionSyncProcessor[] Processors
		{
			get
			{
				return _processors;
			}
			set
			{
				_processors = value;
			}
		}

		[HideInInspector]
		public bool HasUpdateController { get; set; }

		public int ExecutionOrder => CubismUpdateExecutionOrder.CubismMouthController + 1;

		public void OnLateUpdate()
		{
			if (!IsMotionSyncEnabled || !enabled || _model == null)
			{
				return;
			}
			CubismMotionSyncData motionSyncData = _motionSyncData;
			if (motionSyncData == null)
			{
				return;
			}
			for (long num = 0L; num < motionSyncData.Settings.Length; num++)
			{
				ICubismMotionSyncProcessor cubismMotionSyncProcessor = _processors[(nint)num];
				if (cubismMotionSyncProcessor != null)
				{
					cubismMotionSyncProcessor.UpdateCubismMotionSync(motionSyncData);
					motionSyncData = _motionSyncData;
				}
			}
		}

		private void OnEnable()
		{
			_model = this.FindCubismModel();
			bool flag = GetComponent<CubismUpdateController>() != null;
			ICubismMotionSyncProcessor[] processors = _processors;
			HasUpdateController = flag;
			if (processors != null)
			{
				return;
			}
			CubismMotionSyncData motionSyncData = _motionSyncData;
			if (motionSyncData != null)
			{
				_processors = new ICubismMotionSyncProcessor[motionSyncData.Settings.Length];
				ICubismMotionSyncProcessor[] components = GetComponents<ICubismMotionSyncProcessor>();
				CubismMotionSyncData motionSyncData2 = _motionSyncData;
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					CubismMotionSyncData.SerializableSetting[] settings = motionSyncData2.Settings;
					if (num >= settings.Length)
					{
						return;
					}
					string message;
					if (settings[(nint)num].AnalysisType != CubismMotionSyncData.AnalysisType.CRI)
					{
						_processors[(nint)num] = null;
						message = $"[CubismMotionSyncController.OnEnable]: index{num2} Invalid AnalysisType. Processors[{num2}] will be null.";
					}
					else
					{
						if (!(components[(nint)num].GetType() != typeof(CubismMotionSyncCriProcessor)))
						{
							if ((uint)num >= (uint)components.Length)
							{
								throw new IndexOutOfRangeException();
							}
							ICubismMotionSyncProcessor[] processors2 = _processors;
							if (processors2 == null)
							{
								throw new NullReferenceException();
							}
							ICubismMotionSyncProcessor cubismMotionSyncProcessor = components[(nint)num];
							if (cubismMotionSyncProcessor != null)
							{
								object obj = cubismMotionSyncProcessor;
								if (((!processors2.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
								{
									break;
								}
							}
							processors2[(nint)num] = cubismMotionSyncProcessor;
							_processors[(nint)num].SettingIndex = num2;
							goto IL_0369;
						}
						message = $"[CubismMotionSyncController.OnEnable]: index{num2} AnalysisType is {CubismMotionSyncData.AnalysisType.CRI} .\n but Processors[{num2}] is null.";
					}
					Debug.LogError(message);
					IL_0369:
					motionSyncData2 = _motionSyncData;
					num++;
					num2++;
				}
				throw new ArrayTypeMismatchException();
			}
			Debug.LogWarning("[CubismMotionSyncController.OnEnable]: Motion sync data does not exist, so generation is skipped. Please set `MotionSyncData` and then use `CubismMotionSyncController.CreateProcessors` function");
		}
	}
}
