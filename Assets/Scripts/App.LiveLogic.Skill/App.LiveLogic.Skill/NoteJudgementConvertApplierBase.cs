using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using App.LiveBase;
using Cpp2CS.Layouts;
using FTLiveSimulator;
using ZLinq;
using ZLinq.Linq;

namespace App.LiveLogic.Skill
{
	public abstract class NoteJudgementConvertApplierBase<TContext> : ISkillApplier, IDisposable
	{
		private struct ConvertParam
		{
			public long skillStateId;

			public int count;

			public int maxCount;

			public TContext context;

			public ConvertParam(long skillStateId, int maxCount, TContext context)
			{
				this = default;
				this.skillStateId = skillStateId;
				this.maxCount = maxCount;
				this.context = context;
			}
		}

		private readonly INoteJudgementConvertHandle _judgementConvertHandle;

		private readonly Dictionary<long, int> _idMap;

		private readonly Dictionary<int, ConvertParam> _convertParams = new Dictionary<int, ConvertParam>(3);

		private readonly Dictionary<long, int> _limitFinishedIds = new Dictionary<long, int>(3);

		private int _remainingCount;

		protected NoteJudgementConvertApplierBase(INoteJudgementConvertHandle judgementConvertHandle)
		{
			_judgementConvertHandle = judgementConvertHandle;
			_idMap = new Dictionary<long, int>(3);
			_remainingCount = 0;
		}

		protected abstract TContext CreateContext(IReadOnlySkillEffectState skillEffectState);

		protected abstract bool TryConvertCore(in TContext context, INoteSimulateJudgementResult judgementResult, out NoteSimulateJudgement converted);

		protected virtual void OnExecuted(in TContext context, IReadOnlySkillEffectState skillEffectState)
		{
		}

		protected virtual void OnEnded()
		{
		}

		public virtual void OnConverted(NoteSimulateJudgement from, NoteSimulateJudgement to, int count, int maxCount, bool limitReached)
		{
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
				TContext context = CreateContext(skillEffectState);
				bool isGekisouSkill = FactorOwnerIdUtility.IsGekisouSkill(skillEffectState);
				int num = _judgementConvertHandle.RegisterConvertJudgementFunc(TryConvert, insertAtHead: true, isGekisouSkill);
				_idMap.Add(stateId, num);
				Dictionary<int, ConvertParam> convertParams = _convertParams;
				int effectLimitCount = skillEffectState.SkillEffect.EffectLimitCount;
				ConvertParam convertParam = new ConvertParam
				{
					context = default
				};
				convertParams.Add(num, new ConvertParam(stateId, effectLimitCount, context));
				UpdateRemainingCount();
				OnExecuted(in context, skillEffectState);
				break;
			}
			case SkillSimulateState.EndFrame:
			{
				if (_idMap.TryGetValue(stateId, out var value2))
				{
					_judgementConvertHandle.UnregisterConvertJudgementFunc(value2);
					bool flag2 = _idMap.Remove(stateId);
					bool flag3 = _convertParams.Remove(value2);
					UpdateRemainingCount();
					OnEnded();
				}
				break;
			}
			}
		}

		private NoteSimulateJudgement TryConvert(int factorId, INoteSimulateJudgementResult judgementResult)
		{
			NoteSimulateJudgement noteSimulateJudgement = judgementResult.Judgement;
			if (_convertParams.TryGetValue(factorId, out var value))
			{
				if (!TryConvertCore((TContext)value.context, judgementResult, out var converted))
				{
					return noteSimulateJudgement;
				}
				Dictionary<int, ConvertParam> convertParams = _convertParams;
				if (convertParams == null)
				{
					throw new NullReferenceException();
				}
				convertParams[factorId] = new ConvertParam
				{
					skillStateId = value.skillStateId,
					count = value.count + 1,
					maxCount = value.maxCount,
					context = value.context
				};
				if (value.maxCount > 0 && value.maxCount <= value.count + 1)
				{
					_judgementConvertHandle.UnregisterConvertJudgementFunc(factorId);
					bool flag = _idMap.Remove(value.skillStateId);
					bool flag2 = _convertParams.Remove(factorId);
					Dictionary<long, int> limitFinishedIds = _limitFinishedIds;
					int judgementTimeMs = judgementResult.JudgementTimeMs;
					limitFinishedIds[value.skillStateId] = judgementTimeMs;
				}
				UpdateRemainingCount();
				OnConverted(noteSimulateJudgement, converted, value.count + 1, value.maxCount, value.maxCount > 0 && value.maxCount <= value.count + 1);
				noteSimulateJudgement = converted;
			}
			return noteSimulateJudgement;
		}

		public virtual void Dispose()
		{
			_idMap.Clear();
			_convertParams.Clear();
			_limitFinishedIds.Clear();
		}

		private void UpdateRemainingCount()
		{
			_remainingCount = 0;
			using ValueEnumerator<FromDictionary<int, ConvertParam>, KeyValuePair<int, ConvertParam>> valueEnumerator = _convertParams.AsValueEnumerable().GetEnumerator<FromDictionary<int, ConvertParam>, KeyValuePair<int, ConvertParam>>();
			while (true)
			{
				bool flag = valueEnumerator.MoveNext();
				KeyValuePair<int, ConvertParam> source = valueEnumerator.Current;
				if (!flag)
				{
					break;
				}
				if (Unsafe.As<KeyValuePair<int, ConvertParam>, Cpp2CS.Layouts.System_Collections_Generic_KeyValuePair_2<int, ConvertParam>>(ref source).value.maxCount >= 1)
				{
					int remainingCount = _remainingCount;
					_remainingCount = Unsafe.As<KeyValuePair<int, ConvertParam>, Cpp2CS.Layouts.System_Collections_Generic_KeyValuePair_2<int, ConvertParam>>(ref source).value.maxCount - Unsafe.As<KeyValuePair<int, ConvertParam>, Cpp2CS.Layouts.System_Collections_Generic_KeyValuePair_2<int, ConvertParam>>(ref source).value.count + remainingCount;
				}
			}
		}
	}
}
