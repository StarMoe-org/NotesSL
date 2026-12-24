using System;
using System.Diagnostics;
using App.LiveBase;

namespace App.LiveLogic.Gekisou
{
	public class LuckEventFrameResult
	{
		private ChanceNoteLotResult _luckBonusResult;

		private ChanceNoteLotResult[] _lotResults = new ChanceNoteLotResult[4];

		private int _lotResultCount;

		private int _addedLuckGauge;

		private int _lotBuffPercent;

		internal int _noteCount;

		internal float _gaugeUpFactorSnapshot;

		private int _addedLuckGaugeByPercent;

		private int _addedLuckPointBySkill;

		public ChanceNoteLotResult LotResult => _luckBonusResult;

		public int NoteCount => _noteCount;

		public int AddedLuckPointBySkill => _addedLuckPointBySkill;

		public ReadOnlySpan<ChanceNoteLotResult> GetLotResultList()
		{
			ChanceNoteLotResult[] lotResults = _lotResults;
			int lotResultCount = _lotResultCount;
			if (lotResults != null)
			{
				if ((uint)lotResultCount > (uint)lotResults.Length)
				{
					throw new global::System.ArgumentOutOfRangeException();
					throw null;
				}
				return new ReadOnlySpan<ChanceNoteLotResult>(lotResults, 0, lotResultCount);
			}
			if (lotResultCount != 0)
			{
				throw new global::System.ArgumentOutOfRangeException();
				throw null;
			}
			return default;
		}

		public void AddCurrentFrameChanceNoteLotResult(int id, ChanceNoteLotResult lotResult)
		{
			if (lotResult != ChanceNoteLotResult.Invalid)
			{
				ChanceNoteLotResult[] lotResults = _lotResults;
				_luckBonusResult = lotResult;
				int lotResultCount = _lotResultCount;
				int num = lotResults.Length;
				if (lotResultCount >= num)
				{
					Array.Resize(ref _lotResults, (num & 0x7FFFFFFF) << 1);
					lotResults = _lotResults;
				}
				lotResults[_lotResultCount] = lotResult;
				_lotResultCount++;
			}
		}

		public void AddLuckGauge(int gaugeValue)
		{
			_addedLuckGauge += gaugeValue;
		}

		public void SetLuckLotBuff(int lotBuffPercent)
		{
			_lotBuffPercent = lotBuffPercent;
		}

		public void AddLuckGaugeByPercent(int gaugeValue)
		{
			_addedLuckGaugeByPercent += gaugeValue;
		}

		public void AddLuckPointBySkill(int addPoint)
		{
			_addedLuckPointBySkill += addPoint;
		}

		public void Clear()
		{
			_lotResultCount = 0;
			_addedLuckGauge = 0;
			_luckBonusResult = ChanceNoteLotResult.Invalid;
			_addedLuckGaugeByPercent = 0;
			_addedLuckPointBySkill = 0;
			_noteCount = 0;
			_gaugeUpFactorSnapshot = 0f;
		}
	}
}
