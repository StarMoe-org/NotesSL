using System;
using System.Collections.Generic;
using App.LiveBase;
using FTLiveSimulator;

namespace App.LiveLogic.Skill
{
	public class GekisouComboProtectApplier : ISkillApplier, IDisposable
	{
		private readonly IGekisouComboProtectHandle _gekisouHandle;

		private readonly Dictionary<long, int> _idMap;

		private readonly HashSet<long> _limitExhaustedStateIds = new HashSet<long>(3);

		private readonly Dictionary<long, int> _limitFinishedIds = new Dictionary<long, int>(3);

		public GekisouComboProtectApplier(IGekisouComboProtectHandle gekisouHandle)
		{
			_gekisouHandle = gekisouHandle;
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
				int executeTimeMs = skillEffectState.ExecuteTimeMs;
				int effectLimitCount = skillEffectState.SkillEffect.EffectLimitCount;
				byte targetJudgementMask = BuildJudgementMask(skillEffectState.SkillEffect.SkillTargets);
				int value3 = _gekisouHandle.EnableComboProtect(executeTimeMs, effectLimitCount, targetJudgementMask);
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
					int finishTimeMs = skillEffectState.FinishTimeMs;
					_gekisouHandle.DisableComboProtect(finishTimeMs, value2);
					bool flag3 = _idMap.Remove(stateId);
				}
				break;
			}
			}
		}

		private void CheckLimitExhausted(long stateId, int currentTimeMs)
		{
			if (_idMap.TryGetValue(stateId, out var value) && !_gekisouHandle.IsComboProtectActive(value))
			{
				int lastConsumedTimeMs = _gekisouHandle.GetLastConsumedTimeMs(value);
				_gekisouHandle.DisableComboProtect((lastConsumedTimeMs >= 0) ? lastConsumedTimeMs : currentTimeMs, value);
				bool flag = _idMap.Remove(stateId);
				bool flag2 = _limitExhaustedStateIds.Add(stateId);
				_limitFinishedIds[stateId] = ((lastConsumedTimeMs >= 0) ? lastConsumedTimeMs : currentTimeMs);
			}
		}

		private static byte BuildJudgementMask(IReadOnlyList<IReadOnlySkillTarget> targets)
		{
			if (targets == null)
			{
				return 0;
			}
			if (targets.Count != 0)
			{
				using (IEnumerator<IReadOnlySkillTarget> enumerator = targets.GetEnumerator())
				{
					if (enumerator != null)
					{
						sbyte b = 0;
						NoteSimulateJudgement judgement;
						while (true)
						{
							if (!enumerator.MoveNext())
							{
								return (byte)b;
							}
							judgement = enumerator.Current.Judgement;
							if ((uint)(judgement + 1) > 1u)
							{
								if (enumerator == null)
								{
									break;
								}
								b = (sbyte)((byte)b | (byte)((1 << (int)judgement) & 0xFF));
							}
						}
						b = (sbyte)((byte)b | (byte)((1 << (int)judgement) & 0xFF));
					}
					else
					{
						sbyte b = 0;
					}
					throw new NullReferenceException();
				}
			}
			return 0;
		}

		public void Dispose()
		{
			_idMap.Clear();
			_limitExhaustedStateIds.Clear();
			_limitFinishedIds.Clear();
		}
	}
}
