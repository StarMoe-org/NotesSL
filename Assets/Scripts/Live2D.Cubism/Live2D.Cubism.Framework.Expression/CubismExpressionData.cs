using System;
using UnityEngine;

namespace Live2D.Cubism.Framework.Expression
{
	public class CubismExpressionData : ScriptableObject
	{
		[Serializable]
		public struct SerializableExpressionParameter
		{
			[SerializeField]
			public string Id;

			[SerializeField]
			public float Value;

			[SerializeField]
			public CubismParameterBlendMode Blend;
		}

		[SerializeField]
		public string Type;

		[SerializeField]
		public float FadeInTime;

		[SerializeField]
		public float FadeOutTime;

		[SerializeField]
		public SerializableExpressionParameter[] Parameters;
	}
}
