using System;
using System.Collections.Generic;
using App.LiveBase;
using App.LiveLogic.Score;
using FTLiveSimulator;
using UnityEngine;
using ZLinq;
using ZLinq.Linq;

namespace App.LiveLogic
{
	[Serializable]
	public class LiveLifeController : ILifeDamageHandle, ILifeRecoveryHandle, ILifeGuardHandle, ILifeLimitHandle, ILifeDamageReductionHandle
	{
		[SerializeField]
		private LifeParameter _lifeParameter;

		private readonly IReadOnlyDictionary<NoteSimulateJudgement, int> _damageDictionary;

		private readonly Action<int> _lifeChanged;

		private readonly List<int> _guardIdList = new List<int>(3);

		private int _guardIdCounter;

		private readonly Dictionary<int, int> _damageReductionDictionary = new Dictionary<int, int>(3);

		private int _damageReductionIdCounter;

		private Dictionary<int, int> _maxLifeLimitDictionary = new Dictionary<int, int>(3);

		private int _maxLifeIdCounter;

		private readonly List<LifeCommand>[] _commands;

		private readonly int _maxFrame;

		private int _cachedCompleteFrame = -1;

		private int _cachedLife;

		[SerializeField]
		private int _cachedGuardCount;

		[SerializeField]
		private int _cachedDamageReductionBP;

		public IReadOnlyLifeParameter LifeParameter => _lifeParameter;

		public LiveLifeController(LifeParameter lifeParameter, IReadOnlyDictionary<NoteSimulateJudgement, int> damageDictionary, Action<int> lifeChanged, int musicLengthMs)
		{
			_lifeParameter = lifeParameter;
			_damageDictionary = damageDictionary;
			_lifeChanged = lifeChanged;
			int frame = ScoreCalculationUtility.GetFrame(musicLengthMs);
			_maxFrame = frame + 2;
			_commands = new List<LifeCommand>[frame + 2];
			if (frame + 2 < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				List<LifeCommand>[] commands = _commands;
				List<LifeCommand> list = new List<LifeCommand>(4);
				if (commands == null)
				{
					throw new NullReferenceException();
				}
				if (list != null)
				{
					object obj = list;
					if (((!commands.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
					{
						throw new ArrayTypeMismatchException();
					}
				}
				commands[(nint)num] = list;
				if ((uint)(frame + 2) == num + 1L)
				{
					break;
				}
				num++;
			}
		}

		public void AddNoteDamage(int timeMs, NoteSimulateJudgement judgement)
		{
			if (judgement != NoteSimulateJudgement.Wait && judgement != NoteSimulateJudgement.Pass)
			{
				int damage = GetDamage(judgement);
				if (damage >= 1)
				{
					AddCommand(new LifeCommand
					{
						TimeMs = timeMs,
						Value = damage
					});
				}
			}
		}

		public void Recovery(int timeMs, int amount, bool allowOverHeal)
		{
			if (amount >= 1)
			{
				AddCommand(new LifeCommand
				{
					TimeMs = timeMs,
					Type = LifeCommandType.Recovery,
					Value = ((int)(((!allowOverHeal) ? 0L : 1099511627776L) & 0xFFFFFFFFL) | amount),
					Safety = ((((ulong)((!allowOverHeal) ? 0L : 1099511627776L) >> 32) & 0xFFL) != 0L),
					AllowOverHeal = ((((ulong)((!allowOverHeal) ? 0L : 1099511627776L) >> 40) & 0xFFL) != 0L)
				});
			}
		}

		public void Damage(int timeMs, int amount, bool safety)
		{
			if (amount >= 1)
			{
				AddCommand(new LifeCommand
				{
					TimeMs = timeMs,
					Type = LifeCommandType.SkillDamage,
					Value = ((int)(((!safety) ? 0L : 4294967296L) & 0xFFFFFFFFL) | amount),
					Safety = ((((ulong)((!safety) ? 0L : 4294967296L) >> 32) & 0xFFL) != 0L),
					AllowOverHeal = ((((ulong)((!safety) ? 0L : 4294967296L) >> 40) & 0xFFL) != 0L)
				});
			}
		}

		public int EnableGuard(int timeMs)
		{
			int guardIdCounter = _guardIdCounter;
			List<int> guardIdList = _guardIdList;
			_guardIdCounter = guardIdCounter + 1;
			guardIdList.Add(guardIdCounter + 1);
			AddCommand(new LifeCommand
			{
				TimeMs = timeMs,
				Type = LifeCommandType.GuardStart
			});
			return guardIdCounter + 1;
		}

		public void DisableGuard(int timeMs, int id)
		{
			if (_guardIdList.Contains(id))
			{
				bool flag = _guardIdList.Remove(id);
				AddCommand(new LifeCommand
				{
					TimeMs = timeMs,
					Type = LifeCommandType.GuardEnd
				});
			}
		}

		public int EnableDamageReduction(int timeMs, int reductionBP)
		{
			int damageReductionIdCounter = _damageReductionIdCounter;
			Dictionary<int, int> damageReductionDictionary = _damageReductionDictionary;
			_damageReductionIdCounter = damageReductionIdCounter + 1;
			damageReductionDictionary.Add(damageReductionIdCounter + 1, reductionBP);
			AddCommand(new LifeCommand
			{
				TimeMs = timeMs,
				Type = LifeCommandType.DamageReductionStart,
				Value = reductionBP
			});
			return _damageReductionIdCounter;
		}

		public void DisableDamageReduction(int timeMs, int id)
		{
			if (_damageReductionDictionary.TryGetValue(id, out var value))
			{
				bool flag = _damageReductionDictionary.Remove(id);
				AddCommand(new LifeCommand
				{
					TimeMs = timeMs,
					Type = LifeCommandType.DamageReductionEnd,
					Value = value
				});
			}
		}

		private int GetDamage(NoteSimulateJudgement judgement)
		{
			return _damageDictionary[judgement];
		}

		private void AddCommand(LifeCommand command)
		{
			int frame = ScoreCalculationUtility.GetFrame(command.TimeMs);
			int maxFrame = _maxFrame;
			List<LifeCommand> list = _commands[(frame >= maxFrame) ? (maxFrame + -1) : frame];
			int num = list.Count;
			while (num >= 1 && list[num + -1].TimeMs > command.TimeMs)
			{
				num += -1;
			}
			list.Insert(num, command);
			if (_cachedCompleteFrame >= ((frame >= maxFrame) ? (maxFrame + -1) : frame))
			{
				_cachedCompleteFrame = -1;
				_cachedLife = 0;
				_cachedGuardCount = 0;
				_cachedDamageReductionBP = 0;
			}
		}

		public int GetLifeAtMs(int ms)
		{
			int frame = ScoreCalculationUtility.GetFrame(ms);
			int targetFrame = ((frame < _maxFrame) ? frame : (_maxFrame - 1));
			int guardCount = 0;
			int damageReductionBP = 0;
			int life;
			int startFrame;
			bool isBeforeCachedFrame = false;
			if (_cachedCompleteFrame >= 0 && _cachedCompleteFrame < targetFrame)
			{
				life = _cachedLife;
				guardCount = _cachedGuardCount;
				damageReductionBP = _cachedDamageReductionBP;
				startFrame = _cachedCompleteFrame + 1;
			}
			else
			{
				isBeforeCachedFrame = _cachedCompleteFrame >= 0;
				life = _lifeParameter.InitialLife;
				startFrame = 0;
			}
			for (int i = startFrame; i < targetFrame; i++)
			{
				foreach (LifeCommand command in _commands[i])
				{
					life = ApplyCommand(life, command, ref guardCount, ref damageReductionBP);
				}
			}
			if (targetFrame < 0)
			{
				return life;
			}
			if (!isBeforeCachedFrame)
			{
				_cachedCompleteFrame = targetFrame - 1;
				_cachedLife = life;
				_cachedGuardCount = guardCount;
				_cachedDamageReductionBP = damageReductionBP;
			}
			if (targetFrame < _maxFrame)
			{
				foreach (LifeCommand command in _commands[targetFrame])
				{
					if (command.TimeMs > ms)
					{
						break;
					}
					life = ApplyCommand(life, command, ref guardCount, ref damageReductionBP);
				}
			}
			return life;
		}

		private int ApplyCommand(int life, LifeCommand cmd, ref int guardCount, ref int damageReductionBP)
		{
			if (cmd.Type > LifeCommandType.Recovery)
			{
				if (cmd.Type <= LifeCommandType.GuardEnd)
				{
					if (cmd.Type != LifeCommandType.GuardStart)
					{
						if (cmd.Type == LifeCommandType.GuardEnd)
						{
							int num = guardCount;
							guardCount = (num + -1) & ~((int)((uint)(num + -1) >> 31 << 31) >> 31);
						}
					}
					else
					{
						guardCount++;
					}
				}
				else if (cmd.Type != LifeCommandType.DamageReductionStart)
				{
					if (cmd.Type == LifeCommandType.DamageReductionEnd)
					{
						int num2 = damageReductionBP;
						damageReductionBP = (num2 - cmd.Value) & ~((int)((uint)(num2 - cmd.Value) >> 31 << 31) >> 31);
					}
				}
				else
				{
					damageReductionBP += cmd.Value;
				}
			}
			else if (cmd.Type != LifeCommandType.NoteDamage)
			{
				if (cmd.Type != LifeCommandType.SkillDamage)
				{
					if (cmd.Type == LifeCommandType.Recovery && life >= 1)
					{
						LifeParameter lifeParameter = _lifeParameter;
						int num3 = (((ulong)(byte)((cmd.AllowOverHeal ? 1 : 0) & 1) << 40 != 0L) ? ((lifeParameter.MaxLife & 0x7FFFFFFF) << 1) : lifeParameter.MaxLife);
						return (life > ((cmd.Value + life >= num3) ? num3 : (cmd.Value + life))) ? life : ((cmd.Value + life >= num3) ? num3 : (cmd.Value + life));
					}
				}
				else if (guardCount <= 0 && (life > 0 || (ulong)(byte)((cmd.Safety ? 1 : 0) & 1) << 32 == 0L))
				{
					int num4 = damageReductionBP;
					int num5 = ((num4 >= 1) ? (((uint)num4 >> 4 <= 624) ? (((int)(((long)((ulong)((10000 - num4) * cmd.Value * 1759218605L) >> 44 << 44) >> 44) & 0xFFFFFFFFL) + (int)((ulong)((10000 - num4) * cmd.Value * 1759218605L) >> 63)) & ~((int)((uint)((int)(((long)((ulong)((10000 - num4) * cmd.Value * 1759218605L) >> 44 << 44) >> 44) & 0xFFFFFFFFL) + (int)((ulong)((10000 - num4) * cmd.Value * 1759218605L) >> 63)) >> 31 << 31) >> 31)) : 0) : cmd.Value);
					return (life - num5 <= (byte)((cmd.Safety ? 1 : 0) & 1)) ? ((byte)((cmd.Safety ? 1 : 0) & 1)) : (life - num5);
				}
			}
			else if (guardCount <= 0)
			{
				int num6 = damageReductionBP;
				int num7 = ((num6 >= 1) ? (((uint)num6 >> 4 <= 624) ? (((int)(((long)((ulong)((10000 - num6) * cmd.Value * 1759218605L) >> 44 << 44) >> 44) & 0xFFFFFFFFL) + (int)((ulong)((10000 - num6) * cmd.Value * 1759218605L) >> 63)) & ~((int)((uint)((int)(((long)((ulong)((10000 - num6) * cmd.Value * 1759218605L) >> 44 << 44) >> 44) & 0xFFFFFFFFL) + (int)((ulong)((10000 - num6) * cmd.Value * 1759218605L) >> 63)) >> 31 << 31) >> 31)) : 0) : cmd.Value);
				return (life - num7) & ~((int)((uint)(life - num7) >> 31 << 31) >> 31);
			}
			return life;
		}

		public void SyncCurrentLife(int currentTimeMs)
		{
			int lifeAtMs = GetLifeAtMs(currentTimeMs);
			LifeParameter lifeParameter = _lifeParameter;
			Action<int> lifeChanged = _lifeChanged;
			lifeParameter.SetCurrentLife(lifeAtMs);
			lifeChanged?.Invoke(lifeAtMs);
		}

		public int AddLifeLimit(int timeMs, int limit)
		{
			int maxLifeIdCounter = _maxLifeIdCounter;
			Dictionary<int, int> maxLifeLimitDictionary = _maxLifeLimitDictionary;
			_maxLifeIdCounter = maxLifeIdCounter + 1;
			maxLifeLimitDictionary.Add(maxLifeIdCounter + 1, limit);
			UpdateLifeMax();
			return maxLifeIdCounter + 1;
		}

		public void SubtractLifeLimit(int timeMs, int factorId)
		{
			if (_maxLifeLimitDictionary.ContainsKey(factorId))
			{
				bool flag = _maxLifeLimitDictionary.Remove(factorId);
				UpdateLifeMax();
			}
		}

		private void UpdateLifeMax()
		{
			ValueEnumerator<FromDictionary<int, int>, KeyValuePair<int, int>> enumerator = _maxLifeLimitDictionary.AsValueEnumerable().GetEnumerator<FromDictionary<int, int>, KeyValuePair<int, int>>();
			int num = 0;
			try
			{
				while (true)
				{
					bool flag = enumerator.MoveNext();
					KeyValuePair<int, int> current = enumerator.Current;
					if (!flag)
					{
						break;
					}
					num += current.Value;
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			LifeParameter lifeParameter = _lifeParameter;
			lifeParameter.SetInternalMaxLife(lifeParameter.BaseMaxLife + num);
		}
	}
}
