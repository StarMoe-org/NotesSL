using System.Collections.Generic;
using App.LiveBase;
using FTLiveSimulator;

namespace App.LiveLogic
{
	public class LiveComboController : IGekisouComboProtectHandle
	{
		internal class Parameter : IReadOnlyComboParameter
		{
			public int CurrentCombo { get; set; }

			public int MaxCombo { get; set; }

			public bool IsAllPerfect { get; set; } = true;

			public bool IsFullCombo { get; set; } = true;
		}

		private readonly Parameter _parameter = new Parameter();

		private readonly List<int> _comboProtectIdList = new List<int>(3);

		private readonly Dictionary<int, int> _comboProtectLimitMap = new Dictionary<int, int>(3);

		private readonly List<int> _expiredIdCache = new List<int>(3);

		private readonly Dictionary<int, int> _lastConsumedTimeMsDictionary = new Dictionary<int, int>(3);

		private int _comboProtectIdCounter;

		public IReadOnlyComboParameter ComboParameter => _parameter;

		public void ResetCombo(int judgementTimeMs)
		{
			if (_comboProtectIdList.Count >= 1)
			{
				ConsumeLimitedProtects(judgementTimeMs);
				return;
			}
			Parameter parameter = _parameter;
			parameter.CurrentCombo = 0;
			parameter.IsFullCombo = false;
		}

		public int EnableComboProtect(int timeMs)
		{
			int comboProtectIdCounter = _comboProtectIdCounter;
			List<int> comboProtectIdList = _comboProtectIdList;
			_comboProtectIdCounter = comboProtectIdCounter + 1;
			comboProtectIdList.Add(comboProtectIdCounter + 1);
			return _comboProtectIdCounter;
		}

		public int EnableComboProtect(int timeMs, int effectLimitCount)
		{
			if (effectLimitCount > 0)
			{
				int comboProtectIdCounter = _comboProtectIdCounter;
				List<int> comboProtectIdList = _comboProtectIdList;
				_comboProtectIdCounter = comboProtectIdCounter + 1;
				comboProtectIdList.Add(comboProtectIdCounter + 1);
				_comboProtectLimitMap.Add(_comboProtectIdCounter, effectLimitCount);
				return _comboProtectIdCounter;
			}
			return EnableComboProtect(timeMs);
		}

		public void DisableComboProtect(int timeMs, int id)
		{
			bool flag = _comboProtectIdList.Remove(id);
			_comboProtectLimitMap.Remove(id);
		}

		public bool IsComboProtectActive(int id)
		{
			return _comboProtectIdList.Contains(id);
		}

		public int GetLastConsumedTimeMs(int id)
		{
			if (_lastConsumedTimeMsDictionary.TryGetValue(id, out var value))
			{
				bool flag = _lastConsumedTimeMsDictionary.Remove(id);
				return value;
			}
			return -1;
		}

		private void ConsumeLimitedProtects(int judgementTimeMs)
		{
			if (_comboProtectLimitMap.Count == 0)
			{
				return;
			}
			_expiredIdCache.Clear();
			foreach (KeyValuePair<int, int> item in _comboProtectLimitMap)
			{
				_expiredIdCache.Add(item.Key);
			}
			List<int> expiredIdCache = _expiredIdCache;
			for (int num = 0; num < expiredIdCache.Count; num++)
			{
				int num2 = expiredIdCache[num];
				int num3 = _comboProtectLimitMap[num2];
				if (num3 + -1 > 0)
				{
					_comboProtectLimitMap[num2] = num3 + -1;
				}
				else
				{
					_lastConsumedTimeMsDictionary[num2] = judgementTimeMs;
					bool flag = _comboProtectLimitMap.Remove(num2);
					bool flag2 = _comboProtectIdList.Remove(num2);
				}
				expiredIdCache = _expiredIdCache;
			}
		}
	}
}
