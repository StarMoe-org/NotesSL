using System;
using Live2D.Cubism.Core;
using Live2D.Cubism.Framework.Utils;
using Live2D.CubismMotionSyncPlugin.Plugins;
using UnityEngine;

namespace Live2D.CubismMotionSyncPlugin.Framework.Processor.CRI
{
	public class CubismMotionSyncCriProcessor : MonoBehaviour, ICubismMotionSyncProcessor
	{
		public enum Viseme
		{
			SIL,
			A,
			I,
			U,
			E,
			O
		}

		public struct CubismCriParameterPair
		{
			public int VisemeIndex;

			public CubismParameter[] BindCubismParameters;
		}

		public readonly string[] VisemeNames;

		public readonly Viseme[] Visemes;

		[SerializeField]
		[HideInInspector]
		private CubismParameter[] _targetModelParameters;

		[SerializeField]
		[HideInInspector]
		private CubismCriParameterPair[] _cubismCriParameterPairs;

		[SerializeField]
		[HideInInspector]
		private CubismMotionSyncCriAudioInput _motionSyncAudioInput;

		public CubismParameter[] TargetModelParameters
		{
			get
			{
				return _targetModelParameters;
			}
			private set
			{
				_targetModelParameters = value;
			}
		}

		public int SettingIndex { get; set; }

		public CubismMotionSyncCriAudioInput MotionSyncAudioInput
		{
			get
			{
				return _motionSyncAudioInput;
			}
			set
			{
				_motionSyncAudioInput = value;
			}
		}

		private CubismMotionSyncController MotionSyncController { get; set; }

		private CubismMotionSyncCriContextConfig ContextConfig { get; set; }

		private CubismMotionSyncCriContext Context { get; set; }

		private CubismMotionSyncCriAnalysisConfig AnalysisConfig { get; set; }

		private CubismMotionSyncCriAnalysisResult AnalysisResult { get; set; }

		private CubismMotionSyncCriPostProcessor PostProcessor { get; set; }

		private CubismMotionSyncCriMappingInfoCollection MappingInfoCollection { get; set; }

		private float CurrentRemainTime { get; set; }

		private bool IsEngineInitialized { get; set; }

		public void ResetProcessorState(float[] neutralValues = null)
		{
			CubismMotionSyncCriPostProcessor cubismMotionSyncCriPostProcessor = PostProcessor;
			CurrentRemainTime = 0f;
			cubismMotionSyncCriPostProcessor?.ResetState(neutralValues);
		}

		private void Start()
		{
			CubismMotionSyncCriEngine.InitializeEngine();
			IsEngineInitialized = true;
			if (CubismMotionSyncCriEngine.IsInitialized)
			{
				if (_motionSyncAudioInput == null)
				{
					Debug.LogError("[CubismMotionSyncCriProcessor.Start]: Missing reference to CubismMotionSyncCriAudioInput component.\nPlease add CubismMotionSyncCriAudioInput component to GameObject and set a reference to CubismMotionSyncCriProcessor component.");
				}
				else
				{
					InitializeProcessor();
				}
			}
			else
			{
				enabled = false;
			}
		}

		private void OnDestroy()
		{
			if (Context != null)
			{
				ReleaseProcessor();
			}
			if (IsEngineInitialized)
			{
				CubismMotionSyncCriEngine.DisposeEngine();
			}
		}

		private void InitializeProcessor()
		{
			MotionSyncController = GetComponent<CubismMotionSyncController>();
			if (MotionSyncController == null)
			{
				return;
			}
			CubismMotionSyncData.SerializableSetting[] settings = MotionSyncController.MotionSyncData.Settings;
			int num = SettingIndex;
			int num2 = settings.Length;
			CubismMotionSyncData.SerializableSetting setting = settings[num];
			CubismMotionSyncData.SerializableCubismParameter[] cubismParameters = settings[num].CubismParameters;
			CubismMotionSyncData.SerializableAudioParameter[] audioParameters = settings[num].AudioParameters;
			CubismMotionSyncData.SerializableMapping[] mappings = setting.Mappings;
			_targetModelParameters = new CubismParameter[cubismParameters.Length];
			int num3 = cubismParameters.Length;
			if (num3 >= 1)
			{
				long num4 = 0L;
				uint num5 = (uint)num3;
				int num6 = 0;
				while (true)
				{
					if ((uint)num4 >= num5)
					{
						throw new IndexOutOfRangeException();
					}
					CubismParameter[] targetModelParameters = _targetModelParameters;
					if ((uint)num4 >= (uint)targetModelParameters.Length)
					{
						throw new IndexOutOfRangeException();
					}
					targetModelParameters[(nint)num4] = cubismParameters[num6].Parameter;
					int num7 = cubismParameters.Length;
					if (num4 + 1L >= num7)
					{
						break;
					}
					num4++;
					num5 = (uint)num7;
					num6++;
				}
			}
			_cubismCriParameterPairs = new CubismCriParameterPair[Visemes.Length];
			if (mappings.Length >= 1)
			{
				long num8 = 0L;
				while (true)
				{
					Viseme[] visemes = Visemes;
					long num9 = 0L;
					int num10 = 0;
					while (true)
					{
						if (num9 < visemes.Length)
						{
							if ((uint)num8 >= (uint)mappings.Length)
							{
								throw new IndexOutOfRangeException();
							}
							string[] visemeNames = VisemeNames;
							if ((uint)num9 >= (uint)visemeNames.Length)
							{
								throw new IndexOutOfRangeException();
							}
							if (string.Equals(mappings[(nint)num8].AudioParameterId, visemeNames[(nint)num9]))
							{
								visemes = Visemes;
								num9++;
								num10++;
								continue;
							}
							CubismCriParameterPair[] cubismCriParameterPairs = _cubismCriParameterPairs;
							int num11 = mappings.Length;
							cubismCriParameterPairs[(nint)num8].VisemeIndex = num10;
							CubismParameter[] bindCubismParameters = new CubismParameter[mappings[(nint)num8].Targets.Length];
							cubismCriParameterPairs[(nint)num8].BindCubismParameters = bindCubismParameters;
							long num12 = 0L;
							while (true)
							{
								CubismMotionSyncData.SerializableTarget[] targets = mappings[(nint)num8].Targets;
								int num13 = targets.Length;
								if (num12 >= num13)
								{
									break;
								}
								CubismCriParameterPair[] cubismCriParameterPairs2 = _cubismCriParameterPairs;
								if ((uint)num8 >= (uint)cubismCriParameterPairs2.Length)
								{
									throw new IndexOutOfRangeException();
								}
								if ((uint)num12 >= (uint)num13)
								{
									throw new IndexOutOfRangeException();
								}
								CubismParameter[] bindCubismParameters2 = cubismCriParameterPairs2[(nint)num8].BindCubismParameters;
								if ((uint)num12 >= (uint)bindCubismParameters2.Length)
								{
									throw new IndexOutOfRangeException();
								}
								bindCubismParameters2[(nint)num12] = targets[(nint)num12].Parameter;
								if ((uint)num8 >= (uint)mappings.Length)
								{
									throw new IndexOutOfRangeException();
								}
								num12++;
							}
							break;
						}
						Debug.LogError("[CubismMotionSyncCriProcessor.InitializeProcessor]: Invalid Viseme detected.");
						break;
					}
					if (num8 + 1L >= mappings.Length)
					{
						break;
					}
					num8++;
				}
			}
			Array.Sort(_cubismCriParameterPairs, (CubismCriParameterPair a, CubismCriParameterPair b) => a.VisemeIndex - b.VisemeIndex);
			CreateProcessorContents(setting);
		}

		private void CreateProcessorContents(CubismMotionSyncData.SerializableSetting setting)
		{
			PostProcessor = new CubismMotionSyncCriPostProcessor();
			PostProcessor.Create(setting);
			AnalysisConfig = new CubismMotionSyncCriAnalysisConfig();
			AnalysisConfig.Create(setting);
			AnalysisResult = new CubismMotionSyncCriAnalysisResult();
			AnalysisResult.Create(setting);
			ContextConfig = new CubismMotionSyncCriContextConfig();
			CubismMotionSyncCriAudioInput motionSyncAudioInput = _motionSyncAudioInput;
			ContextConfig.Create(motionSyncAudioInput.Frequency, 32);
			MappingInfoCollection = new CubismMotionSyncCriMappingInfoCollection();
			MappingInfoCollection.Create(setting);
			Context = new CubismMotionSyncCriContext();
			Context.Create(mappingInfoCollection: MappingInfoCollection, contextConfig: ContextConfig);
		}

		private void ReleaseProcessor()
		{
			Context.Delete();
			MappingInfoCollection.Delete();
			ContextConfig.Delete();
			AnalysisResult.Delete();
			AnalysisConfig.Delete();
			PostProcessor.Delete();
		}

		public void UpdateCubismMotionSync(CubismMotionSyncData motionSyncData)
		{
			if (enabled && !(_motionSyncAudioInput == null) && _targetModelParameters != null && !(MotionSyncController == null))
			{
				UpdateParameterToProcessor();
			}
		}

		private void UpdateParameterToProcessor()
		{
			float deltaTime = Time.deltaTime;
			float num = CurrentRemainTime;
			CubismMotionSyncController cubismMotionSyncController = MotionSyncController;
			CurrentRemainTime = deltaTime + num;
			CubismMotionSyncData.SerializableSetting[] settings = cubismMotionSyncController.MotionSyncData.Settings;
			int num2 = SettingIndex;
			float sampleRate = settings[num2].PostProcessing.SampleRate;
			float num3 = ((sampleRate < 1f) ? 1f : ((!(sampleRate > 120f)) ? sampleRate : 120f));
			float num4 = 1f / num3;
			settings[num2].PostProcessing.SampleRate = num3;
			if (deltaTime + num < num4)
			{
				CubismParameter[] targetModelParameters = _targetModelParameters;
				long num5 = 0L;
				while (true)
				{
					if (num5 >= targetModelParameters.Length)
					{
						return;
					}
					if (targetModelParameters[(nint)num5] == null)
					{
						targetModelParameters = _targetModelParameters;
					}
					else
					{
						float value = AnalysisResult.Values[(nint)num5];
						targetModelParameters = _targetModelParameters;
						if ((uint)(BitConverter.SingleToInt32Bits(value) & 0x7FFFFFFF) <= 2139095040u)
						{
							if ((uint)num5 >= (uint)targetModelParameters.Length)
							{
								throw new IndexOutOfRangeException();
							}
							float[] lastDampedParameterValues = PostProcessor.LastDampedParameterValues;
							if ((uint)num5 >= (uint)lastDampedParameterValues.Length)
							{
								throw new IndexOutOfRangeException();
							}
							CubismParameter cubismParameter = targetModelParameters[(nint)num5];
							if (cubismParameter is null)
							{
								break;
							}
							cubismParameter.Value = lastDampedParameterValues[(nint)num5];
						}
					}
					num5++;
				}
				throw new NullReferenceException();
			}
			Analyze();
			float num6 = CubismMath.ModF(CurrentRemainTime, num4);
			CubismParameter[] targetModelParameters2 = _targetModelParameters;
			CurrentRemainTime = num6;
			long num7 = 0L;
			while (true)
			{
				if (num7 >= targetModelParameters2.Length)
				{
					return;
				}
				if (targetModelParameters2[(nint)num7] == null)
				{
					targetModelParameters2 = _targetModelParameters;
				}
				else
				{
					float value2 = AnalysisResult.Values[(nint)num7];
					targetModelParameters2 = _targetModelParameters;
					if ((uint)(BitConverter.SingleToInt32Bits(value2) & 0x7FFFFFFF) <= 2139095040u)
					{
						if ((uint)num7 >= (uint)targetModelParameters2.Length)
						{
							throw new IndexOutOfRangeException();
						}
						float[] lastDampedParameterValues2 = PostProcessor.LastDampedParameterValues;
						if ((uint)num7 >= (uint)lastDampedParameterValues2.Length)
						{
							throw new IndexOutOfRangeException();
						}
						CubismParameter cubismParameter2 = targetModelParameters2[(nint)num7];
						if (cubismParameter2 is null)
						{
							break;
						}
						cubismParameter2.Value = lastDampedParameterValues2[(nint)num7];
					}
				}
				num7++;
			}
			throw new NullReferenceException();
		}

		private void Analyze()
		{
			CubismMotionSyncCriAudioInput motionSyncAudioInput = _motionSyncAudioInput;
			if (motionSyncAudioInput.AudioBuffer.Length < 1)
			{
				return;
			}
			CubismMotionSyncData.SerializableSetting[] settings = MotionSyncController.MotionSyncData.Settings;
			int num = SettingIndex;
			if ((uint)num >= (uint)settings.Length)
			{
				throw new IndexOutOfRangeException();
			}
			CubismMotionSyncCriContext cubismMotionSyncCriContext = Context;
			long currentWritePosition = motionSyncAudioInput.CurrentWritePosition;
			long num2 = motionSyncAudioInput.CurrentReadPosition;
			IntPtr address = cubismMotionSyncCriContext.Address;
			float blendRatio = settings[num].PostProcessing.BlendRatio;
			int smoothing = settings[num].PostProcessing.Smoothing;
			float emphasisLevel = settings[num].EmphasisLevel;
			uint num3 = CubismMotionSyncEngine_CRI.GetRequireSampleCount(address);
			if (num3 != 0)
			{
				AnalysisConfig._Config.BlendRatio = blendRatio;
				AnalysisConfig._Config.AudioLevelEffectRatio = emphasisLevel;
				AnalysisConfig._Config.Smoothing = smoothing;
				AnalysisConfig.CommitChanges();
				while (true)
				{
					if (num2 + num3 >= currentWritePosition)
					{
						return;
					}
					if (!Context.Analyze(analysisConfig: AnalysisConfig, requireSampleCount: num3, analysisResult: AnalysisResult, motionSyncAudioInput: _motionSyncAudioInput))
					{
						break;
					}
					AnalysisResult.PullData();
					uint requireSampleCount = CubismMotionSyncEngine_CRI.GetRequireSampleCount(Context.Address);
					PostProcessor.Process(analysisResult: AnalysisResult, targetModelParameters: _targetModelParameters);
					num2 += num3;
					num3 = requireSampleCount;
				}
				Debug.LogError("[CubismMotionSyncCriProcessor.Analyze]: Failed Analyze...");
			}
			else
			{
				Debug.LogWarning("requireSampleCount return 0. Make sure that the context and other data you have created is correct.");
			}
		}
	}
}
