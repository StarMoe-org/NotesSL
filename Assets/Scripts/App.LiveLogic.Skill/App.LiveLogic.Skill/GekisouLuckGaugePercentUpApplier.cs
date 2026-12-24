using System;
using App.LiveBase;

namespace App.LiveLogic.Skill
{
	public sealed class GekisouLuckGaugePercentUpApplier : ISkillApplier, IDisposable
	{
		private readonly ILuckGaugePercentHandle _handle;

		public GekisouLuckGaugePercentUpApplier(ILuckGaugePercentHandle handle)
		{
			_handle = handle;
		}

		public void Update(IReadOnlySkillEffectState skillEffectState, IReadOnlySkillFrameResult skillFrameResult, LimitFinishedHandler limitFinishedHandler)
		{
			if (skillEffectState.SimulateState == SkillSimulateState.ExecuteFrame)
			{
				int effectValue = skillEffectState.SkillEffect.EffectValue;
				float num = (float)Math.Floor((float)(_handle.GetCurrentGaugeMax() * effectValue) / 10000f);
				ILuckGaugePercentHandle handle = _handle;
				int currentMusicTimeMillSeconds = skillFrameResult.CurrentMusicTimeMillSeconds;
				int gaugePoint;
				if (num == float.PositiveInfinity)
				{
					gaugePoint = int.MinValue;
				}
				else
				{
					float num2 = num;
					gaugePoint = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
				}
				handle.AddLuckGaugePercent(currentMusicTimeMillSeconds, gaugePoint);
			}
		}

		public void Dispose()
		{
		}
	}
}
