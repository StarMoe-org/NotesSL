using System;
using UnityEngine;

namespace Live2D.CubismMotionSyncPlugin.Framework.Processor.CRI
{
	public class CubismMotionSyncCriAudioInput : MonoBehaviour
	{
		[SerializeField]
		public float BufferLengthPerSecond = 1f;

		[SerializeField]
		public int ListeningChannel;

		public float[] AudioBuffer { get; protected set; }

		public long CurrentWritePosition { get; protected set; }

		public long CurrentReadPosition { get; protected set; }

		public int Frequency { get; protected set; }

		protected int BufferCount
		{
			get
			{
				float bufferLengthPerSecond = BufferLengthPerSecond;
				int num = Frequency;
				int result;
				if (((!(bufferLengthPerSecond < 1f)) ? bufferLengthPerSecond : 1f) * (float)num == float.PositiveInfinity)
				{
					result = int.MinValue;
				}
				else
				{
					float num2 = ((!(bufferLengthPerSecond < 1f)) ? bufferLengthPerSecond : 1f) * (float)num;
					result = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
				}
				return result;
			}
		}

		public void WriteSample(float value)
		{
			float[] array = AudioBuffer;
			int num = array.Length;
			long num2 = CurrentWritePosition;
			uint num3 = (uint)(num2 & 0xFFFFFFFFL);
			long num4 = num2;
			long num5 = (uint)num;
			long num6 = num4;
			if ((uint)((int)num3 - (int)((num5 switch
			{
				0L => 0L, 
				-1L => -num6, 
				_ => num6 / num5, 
			}) & 0xFFFFFFFFL) * num) >= (uint)num)
			{
				throw new IndexOutOfRangeException();
			}
			CurrentWritePosition = num2 + 1L;
			long num7 = num2 & 0x3FFFFFFFFFFFFFFFL;
			long num8 = num2;
			long num9 = (uint)num;
			long num10 = num8;
			array[(nint)((num7 - ((((num9 switch
			{
				0L => 0L, 
				-1L => -num10, 
				_ => num10 / num9, 
			}) & 0x3FFFFFFFFFFFFFFFL) * (uint)num) & 0x3FFFFFFFFFFFFFFFL)) & 0x3FFFFFFFFFFFFFFFL)] = value;
		}

		public float ReadSample()
		{
			float[] array = AudioBuffer;
			int num = array.Length;
			long num2 = CurrentReadPosition;
			uint num3 = (uint)(num2 & 0xFFFFFFFFL);
			long num4 = num2;
			long num5 = (uint)num;
			long num6 = num4;
			if ((uint)((int)num3 - (int)((num5 switch
			{
				0L => 0L, 
				-1L => -num6, 
				_ => num6 / num5, 
			}) & 0xFFFFFFFFL) * num) >= (uint)num)
			{
				throw new IndexOutOfRangeException();
			}
			long num7 = num2 & 0x3FFFFFFFFFFFFFFFL;
			long num8 = num2;
			long num9 = (uint)num;
			long num10 = num8;
			float result = array[(nint)((num7 - ((((num9 switch
			{
				0L => 0L, 
				-1L => -num10, 
				_ => num10 / num9, 
			}) & 0x3FFFFFFFFFFFFFFFL) * (uint)num) & 0x3FFFFFFFFFFFFFFFL)) & 0x3FFFFFFFFFFFFFFFL)];
			CurrentReadPosition = num2 + 1L;
			return result;
		}
	}
}
