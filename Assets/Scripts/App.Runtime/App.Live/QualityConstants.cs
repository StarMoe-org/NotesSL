using System;
using App.LiveBase;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace App.Live
{
	public static class QualityConstants
	{
		public static void ApplyQualityBloomMaxIterations(Bloom bloom, LiveQuality quality)
		{
			if (quality != LiveQuality.High)
			{
				ClampedIntParameter maxIterations = bloom.maxIterations;
				maxIterations.Override(Math.Max(4, maxIterations.value + -1));
			}
		}
	}
}
