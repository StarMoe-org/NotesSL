using System;
using Live2D.Cubism.Core;
using UnityEngine;

namespace Live2D.CubismMotionSyncPlugin.Framework
{
	[Serializable]
	public class CubismMotionSyncData
	{
		[Serializable]
		public enum AnalysisType
		{
			CRI = 0,
			Unknown = -1
		}

		[Serializable]
		public enum UseCase
		{
			Mouth = 0,
			Unknown = -1
		}

		[Serializable]
		public enum MappingType
		{
			Shape = 0,
			Unknown = -1
		}

		[Serializable]
		public struct SerializableDictionary
		{
			[SerializeField]
			public string Id;

			[SerializeField]
			public string Name;
		}

		[Serializable]
		public struct SerializableMeta
		{
			[SerializeField]
			public int SettingCount;

			[SerializeField]
			public SerializableDictionary[] Dictionary;
		}

		[Serializable]
		public struct SerializableCubismParameter
		{
			[SerializeField]
			public CubismParameter Parameter;

			[SerializeField]
			public float Min;

			[SerializeField]
			public float Max;

			[SerializeField]
			public float Damper;

			[SerializeField]
			public int Smooth;
		}

		[Serializable]
		public struct SerializableAudioParameter
		{
			[SerializeField]
			public string Name;

			[SerializeField]
			public string Id;

			[SerializeField]
			public float Min;

			[SerializeField]
			public float Max;

			[SerializeField]
			public float Scale;

			[SerializeField]
			public bool Enabled;
		}

		[Serializable]
		public struct SerializableTarget
		{
			[SerializeField]
			public CubismParameter Parameter;

			[SerializeField]
			public float Value;
		}

		[Serializable]
		public struct SerializableMapping
		{
			[SerializeField]
			public MappingType Type;

			[SerializeField]
			public string AudioParameterId;

			[SerializeField]
			public SerializableTarget[] Targets;
		}

		[Serializable]
		public struct SerializableSetting
		{
			[SerializeField]
			public string Id;

			[SerializeField]
			public AnalysisType AnalysisType;

			[SerializeField]
			public UseCase UseCase;

			[SerializeField]
			public SerializableCubismParameter[] CubismParameters;

			[SerializeField]
			public SerializableAudioParameter[] AudioParameters;

			[SerializeField]
			public SerializableMapping[] Mappings;

			[SerializeField]
			public SerializablePostProcessing PostProcessing;

			[SerializeField]
			public float EmphasisLevel;
		}

		[Serializable]
		public struct SerializablePostProcessing
		{
			[SerializeField]
			public float BlendRatio;

			[SerializeField]
			public int Smoothing;

			[SerializeField]
			public float SampleRate;
		}

		[SerializeField]
		public int Version;

		[SerializeField]
		public SerializableMeta Meta;

		[SerializeField]
		public SerializableSetting[] Settings;
	}
}
