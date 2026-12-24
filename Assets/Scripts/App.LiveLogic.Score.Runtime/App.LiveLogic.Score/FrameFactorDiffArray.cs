using System;
using System.Runtime.CompilerServices;

namespace App.LiveLogic.Score
{
	public struct FrameFactorDiffArray
	{
		internal FrameFactorDiff[] _array;

		public int Length
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return _array.Length;
			}
		}
	}
}
