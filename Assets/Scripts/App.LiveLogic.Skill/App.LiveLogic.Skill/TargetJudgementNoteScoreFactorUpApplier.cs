using System;
using System.Collections.Generic;
using App.LiveBase;
using FTLiveSimulator;
using ZLinq;
using ZLinq.Linq;

namespace App.LiveLogic.Skill
{
	public class TargetJudgementNoteScoreFactorUpApplier : ISkillApplier, IDisposable
	{
		private readonly int _initCapacity = 3;

		private readonly IJudgementNoteScoreUpFactorHandle _noteScoreUpFactorHandle;

		private readonly Stack<List<int>> _idListCache;

		private readonly Dictionary<long, List<int>> _idMap;

		private readonly Dictionary<long, bool> _isGekisouSkillMap;

		public TargetJudgementNoteScoreFactorUpApplier(IJudgementNoteScoreUpFactorHandle noteScoreUpFactorHandle)
		{
			_noteScoreUpFactorHandle = noteScoreUpFactorHandle;
			_idListCache = new Stack<List<int>>(_initCapacity);
			_idMap = new Dictionary<long, List<int>>(_initCapacity);
			_isGekisouSkillMap = new Dictionary<long, bool>(_initCapacity);
			if (_initCapacity < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				_idListCache.Push(new List<int>(1));
				if (num + 1 >= _initCapacity)
				{
					break;
				}
				num++;
			}
		}

		public void Update(IReadOnlySkillEffectState skillEffectState, IReadOnlySkillFrameResult skillFrameResult, LimitFinishedHandler limitFinishedHandler)
		{
			long stateId = skillEffectState.StateId;
			bool flag = FactorOwnerIdUtility.IsGekisouSkill(skillEffectState);
			switch (skillEffectState.SimulateState)
			{
			case SkillSimulateState.ExecuteFrame:
			{
				int executeTimeMs = skillEffectState.ExecuteTimeMs;
				IReadOnlySkillEffect skillEffect = skillEffectState.SkillEffect;
				List<int> emptyIdList = GetEmptyIdList();
				ValueEnumerable<FromEnumerable<IReadOnlySkillTarget>, IReadOnlySkillTarget> valueEnumerable = skillEffect.SkillTargets.AsValueEnumerable();
				ValueEnumerator<FromEnumerable<IReadOnlySkillTarget>, IReadOnlySkillTarget> enumerator2 = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
				using (FromEnumerable<IReadOnlySkillTarget> fromEnumerable = valueEnumerable.Enumerator)
				{
					IReadOnlySkillTarget current2;
					while (fromEnumerable.TryGetNext(out current2))
					{
						NoteSimulateJudgement judgement = current2.Judgement;
						int ownerId = FactorOwnerIdUtility.ConvertOwnerId(skillEffectState);
						emptyIdList.Add(_noteScoreUpFactorHandle.AddJudgementNoteScoreUpFactor(ownerId, executeTimeMs, judgement, (float)skillEffect.EffectValue / 10000f, flag));
					}
				}
				_idMap[stateId] = emptyIdList;
				_isGekisouSkillMap[stateId] = flag;
				break;
			}
			case SkillSimulateState.EndFrame:
			{
				int finishTimeMs = skillEffectState.FinishTimeMs;
				List<int> list = _idMap[stateId];
				bool isGekisouSkill = _isGekisouSkillMap[stateId];
				foreach (int item in list)
				{
					_noteScoreUpFactorHandle.DisableJudgementNoteScoreUpFactor(finishTimeMs, item, isGekisouSkill);
				}
				_idListCache.Push(list);
				bool flag2 = _idMap.Remove(stateId);
				bool flag3 = _isGekisouSkillMap.Remove(stateId);
				break;
			}
			}
		}

		private List<int> GetEmptyIdList()
		{
			Stack<List<int>> idListCache = _idListCache;
			List<int> list;
			if (idListCache.Count >= 1)
			{
				list = idListCache.Pop();
				list.Clear();
			}
			else
			{
				list = new List<int>(_initCapacity);
			}
			return list;
		}

		public void Dispose()
		{
			_idMap.Clear();
			_isGekisouSkillMap.Clear();
		}
	}
}
