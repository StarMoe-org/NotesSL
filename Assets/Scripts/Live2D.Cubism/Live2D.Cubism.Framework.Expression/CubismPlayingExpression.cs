using System;
using Live2D.Cubism.Core;
using UnityEngine;

namespace Live2D.Cubism.Framework.Expression
{
	[Serializable]
	public class CubismPlayingExpression
	{
		[SerializeField]
		public string Type;

		[SerializeField]
		public float FadeInTime;

		[SerializeField]
		public float FadeOutTime;

		[SerializeField]
		[Range(0f, 1f)]
		public float Weight;

		[SerializeField]
		public float ExpressionUserTime;

		[SerializeField]
		public float ExpressionStartTime;

		[SerializeField]
		public float ExpressionEndTime;

		[SerializeField]
		public CubismParameter[] Destinations;

		[SerializeField]
		public float[] Value;

		[SerializeField]
		public CubismParameterBlendMode[] Blend;

		[NonSerialized]
		[HideInInspector]
		public float FadeWeight;

		[NonSerialized]
		[HideInInspector]
		public float FadeInWeight;

		[NonSerialized]
		[HideInInspector]
		public float FadeOutWeight;

		public static CubismPlayingExpression Create(CubismModel model, CubismExpressionData expressionData)
		{
			if (model == null)
			{
				return null;
			}
			if (expressionData == null)
			{
				return null;
			}
			CubismPlayingExpression cubismPlayingExpression = new CubismPlayingExpression();
			cubismPlayingExpression.Type = expressionData.Type;
			float fadeInTime = expressionData.FadeInTime;
			float fadeOutTime = expressionData.FadeOutTime;
			CubismExpressionData.SerializableExpressionParameter[] parameters = expressionData.Parameters;
			cubismPlayingExpression.Weight = 1f;
			cubismPlayingExpression.ExpressionUserTime = 0f;
			cubismPlayingExpression.ExpressionStartTime = 0f;
			cubismPlayingExpression.ExpressionEndTime = 0f;
			cubismPlayingExpression.FadeInTime = BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits(fadeInTime) ^ ((BitConverter.SingleToInt32Bits(fadeInTime) ^ 0x3F800000) & ((fadeInTime < 0f) ? (-1) : 0)));
			cubismPlayingExpression.FadeOutTime = BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits(fadeOutTime) ^ ((BitConverter.SingleToInt32Bits(fadeOutTime) ^ 0x3F800000) & ((fadeOutTime < 0f) ? (-1) : 0)));
			int num = parameters.Length;
			cubismPlayingExpression.Destinations = new CubismParameter[num];
			cubismPlayingExpression.Value = new float[num];
			cubismPlayingExpression.Blend = new CubismParameterBlendMode[num];
			if (num < 1)
			{
				return cubismPlayingExpression;
			}
			long num2 = 0L;
			while (true)
			{
				cubismPlayingExpression.Destinations[(nint)num2] = model.Parameters.FindById(expressionData.Parameters[(nint)num2].Id);
				CubismExpressionData.SerializableExpressionParameter[] parameters2 = expressionData.Parameters;
				if ((uint)num2 >= (uint)parameters2.Length)
				{
					throw new IndexOutOfRangeException();
				}
				float[] value = cubismPlayingExpression.Value;
				if ((uint)num2 >= (uint)value.Length)
				{
					throw new IndexOutOfRangeException();
				}
				float value2 = parameters2[(nint)num2].Value;
				CubismParameterBlendMode[] blend = cubismPlayingExpression.Blend;
				value[(nint)num2] = value2;
				if ((uint)num2 >= (uint)blend.Length)
				{
					throw new IndexOutOfRangeException();
				}
				blend[(nint)num2] = parameters2[(nint)num2].Blend;
				if ((uint)num == num2 + 1L)
				{
					break;
				}
				num2++;
			}
			return cubismPlayingExpression;
		}
	}
}
