using System;
using System.Collections.Generic;
using App.LiveBase;

namespace App.LiveLogic.Skill
{
	public class GekisouLuckMinimumResultApplier : ISkillApplier, IDisposable
	{
		private readonly ILuckMinimumResultHandle _handle;

		private readonly Dictionary<long, int> _idMap;

		private readonly HashSet<long> _limitExhaustedStateIds = new HashSet<long>(3);

		private readonly Dictionary<long, int> _limitFinishedIds = new Dictionary<long, int>(3);

		public GekisouLuckMinimumResultApplier(ILuckMinimumResultHandle handle)
		{
			_handle = handle;
			_idMap = new Dictionary<long, int>(3);
		}

		public void Update(IReadOnlySkillEffectState skillEffectState, IReadOnlySkillFrameResult skillFrameResult, LimitFinishedHandler limitFinishedHandler)
		{
			long stateId = skillEffectState.StateId;
			if (_limitFinishedIds.TryGetValue(stateId, out var value))
			{
				bool flag = _limitFinishedIds.Remove(stateId);
				limitFinishedHandler?.Invoke(stateId, value);
			}
			switch (skillEffectState.SimulateState)
			{
			case SkillSimulateState.ExecuteFrame:
			{
				int effectLimitCount = skillEffectState.SkillEffect.EffectLimitCount;
				int effectValue = skillEffectState.SkillEffect.EffectValue;
				int value3 = _handle.EnableMinimumResult(skillEffectState.ExecuteTimeMs, ((uint)(effectValue + -2) < 3u) ? ((ChanceNoteLotResult)(effectValue + -1)) : ChanceNoteLotResult.Miss, effectLimitCount);
				_idMap.Add(stateId, value3);
				break;
			}
			case SkillSimulateState.Executing:
				CheckLimitExhausted(stateId, skillFrameResult.CurrentMusicTimeMillSeconds);
				break;
			case SkillSimulateState.EndFrame:
			{
				bool flag2 = _limitExhaustedStateIds.Remove(stateId);
				Dictionary<long, int> idMap = _idMap;
				int value2;
				if (flag2)
				{
					bool flag3 = idMap.Remove(stateId);
				}
				else if (idMap.TryGetValue(stateId, out value2))
				{
					_handle.DisableMinimumResult(skillEffectState.FinishTimeMs, value2);
					bool flag3 = _idMap.Remove(stateId);
				}
				break;
			}
			}
		}

		private void CheckLimitExhausted(long stateId, int currentTimeMs)
		{
			if (_idMap.TryGetValue(stateId, out var value) && !_handle.IsMinimumResultActive(value))
			{
				int lastConsumedTimeMs = _handle.GetLastConsumedTimeMs(value);
				_handle.DisableMinimumResult((lastConsumedTimeMs >= 0) ? lastConsumedTimeMs : currentTimeMs, value);
				bool flag = _idMap.Remove(stateId);
				bool flag2 = _limitExhaustedStateIds.Add(stateId);
				_limitFinishedIds[stateId] = ((lastConsumedTimeMs >= 0) ? lastConsumedTimeMs : currentTimeMs);
			}
		}

		public void Dispose()
		{
			_idMap.Clear();
			_limitExhaustedStateIds.Clear();
			_limitFinishedIds.Clear();
		}
	}
}
