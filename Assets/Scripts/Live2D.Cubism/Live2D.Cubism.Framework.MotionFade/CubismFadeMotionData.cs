using System;
using UnityEngine;

namespace Live2D.Cubism.Framework.MotionFade
{
	public class CubismFadeMotionData : ScriptableObject
	{
		[SerializeField]
		public string MotionName;

		[HideInInspector]
		[SerializeField]
		public float ModelFadeInTime = -1f;

		[HideInInspector]
		[SerializeField]
		public float ModelFadeOutTime = -1f;

		[SerializeField]
		public float FadeInTime;

		[SerializeField]
		public float FadeOutTime;

		[SerializeField]
		public string[] ParameterIds;

		[SerializeField]
		public AnimationCurve[] ParameterCurves;

		[SerializeField]
		public float[] ParameterFadeInTimes;

		[SerializeField]
		public float[] ParameterFadeOutTimes;

		[SerializeField]
		public float MotionLength;

		private CubismFadeMotionIdDictionary _fadeMotionIdDictionary;

		public int GetParameterIdIndex(string parameterId)
		{
			CubismFadeMotionIdDictionary fadeMotionIdDictionary = _fadeMotionIdDictionary;
			if (fadeMotionIdDictionary == null)
			{
				_fadeMotionIdDictionary = new CubismFadeMotionIdDictionary(this);
				fadeMotionIdDictionary = _fadeMotionIdDictionary;
			}
			return fadeMotionIdDictionary.GetIndexOfParameterId(parameterId);
		}
	}
}
