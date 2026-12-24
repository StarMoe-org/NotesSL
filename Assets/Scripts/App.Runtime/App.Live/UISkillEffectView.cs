using System;
using System.Collections.Generic;
using System.Threading;
using App.LiveLogic;
using App.LiveLogic.Skill;
using Cysharp.Threading.Tasks;
using Fwk.UI;
using NaughtyAttributes;
using UnityEngine;
using ZLinq;
using ZLinq.Linq;

namespace App.Live
{
	public class UISkillEffectView : UIPart, ILivePausable
	{
		[Serializable]
		internal class Param
		{
			public SkillType skillType;

			public Sprite frameSprite;

			public Sprite baseSprite;
		}

		[SerializeField]
		private Param[] _params;

		[SerializeField]
		private UISkillEffectCell _skilLEffectCellPrefab;

		[SerializeField]
		private int _capacity = 5;

		[SerializeField]
		private RectTransform _cellStackRoot;

		[SerializeField]
		private RectTransform _cellViewRoot;

		private Dictionary<SkillType, Param> _skillTypeParamMap;

		private Stack<UISkillEffectCell> _reusableSkillEffectCellStack;

		private ILiveDataContainer _liveDataContainer;

		private ILiveResourceContainer _resourceContainer;

		private IReadOnlyDictionary<SkillEffectType, string> _skillEffectTypeNameDictionary;

		private readonly List<IReadOnlySkillEffectState> _currentFrameAddedSkillEffects = new List<IReadOnlySkillEffectState>();

		private Dictionary<SkillType, List<string>[]> _currentFrameViewSkillEffectMap;

		private Dictionary<SkillType, Stack<string>[]> _stackSkillEffectMap;

		private bool _isShowSkillEffect;

		private bool _hasStackedSkillEffect;

		private CellLayOuter _cellLayOuter;

		public void Initialize(ILiveDataContainer liveDataContainer, ILiveResourceContainer resourceContainer, IReadOnlyDictionary<SkillEffectType, string> skillEffectTypeNameDictionary, bool isShowSkillEffect = true)
		{
			_isShowSkillEffect = isShowSkillEffect;
			if (isShowSkillEffect)
			{
				_liveDataContainer = liveDataContainer;
				_resourceContainer = resourceContainer;
				_skillEffectTypeNameDictionary = skillEffectTypeNameDictionary;
				_reusableSkillEffectCellStack = new Stack<UISkillEffectCell>(_capacity);
				if (_capacity >= 1)
				{
					int num = 0;
					while (true)
					{
						UISkillEffectCell uISkillEffectCell = CreateCell();
						uISkillEffectCell.Initialize();
						uISkillEffectCell.gameObject.SetActiveFast(active: false);
						_reusableSkillEffectCellStack.Push(uISkillEffectCell);
						if (num + 1 >= _capacity)
						{
							break;
						}
						num++;
					}
				}
				_skillTypeParamMap = _params.AsValueEnumerable().ToDictionary((Param p) => p.skillType, (Param p) => p);
				_currentFrameViewSkillEffectMap = new Dictionary<SkillType, List<string>[]>(_params.Length);
				_stackSkillEffectMap = new Dictionary<SkillType, Stack<string>[]>(_params.Length);
				int count = liveDataContainer.MemberDataContainer.SelfMemberList.Count;
				Param[] array = _params;
				int num2 = 0;
				long num3 = 0L;
				while (num2 < array.Length)
				{
					Param param = array[(nint)num3];
					_currentFrameViewSkillEffectMap[param.skillType] = new List<string>[count];
					_stackSkillEffectMap[param.skillType] = new Stack<string>[count];
					if (count >= 1)
					{
						long num4 = 0L;
						while (true)
						{
							List<string>[] array2 = _currentFrameViewSkillEffectMap[param.skillType];
							List<string> list = new List<string>(3);
							if (array2 == null)
							{
								throw new NullReferenceException();
							}
							if (list != null)
							{
								object obj = list;
								if (((!array2.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
								{
									throw new ArrayTypeMismatchException();
								}
							}
							array2[(nint)num4] = list;
							Stack<string>[] array3 = _stackSkillEffectMap[param.skillType];
							Stack<string> stack = new Stack<string>(3);
							if (array3 == null)
							{
								throw new NullReferenceException();
							}
							if (stack != null)
							{
								object obj2 = stack;
								if (((!array3.GetType().GetElementType().IsInstanceOfType(obj2)) ? null : obj2) == null)
								{
									throw new ArrayTypeMismatchException();
								}
							}
							array3[(nint)num4] = stack;
							if ((uint)count == num4 + 1L)
							{
								break;
							}
							num4++;
						}
					}
					array = _params;
					num3 = (uint)(num2 + 1);
					num2++;
				}
				_cellLayOuter = new CellLayOuter(_cellViewRoot);
			}
			else
			{
				gameObject.SetActiveFast(active: false);
			}
		}

		public void UpdateView(IReadOnlySkillFrameResult frameResult)
		{
			if (!_isShowSkillEffect)
			{
				return;
			}
			ReadOnlySpan<IReadOnlySkillEffectState> currentFrameUpdateSkillEffect = frameResult.GetCurrentFrameUpdateSkillEffect();
			ValueEnumerator<FromDictionary<SkillType, List<string>[]>, KeyValuePair<SkillType, List<string>[]>> enumerator;
			if (currentFrameUpdateSkillEffect.Length == 0)
			{
				if (!_hasStackedSkillEffect)
				{
					return;
				}
				enumerator = _currentFrameViewSkillEffectMap.AsValueEnumerable().GetEnumerator<FromDictionary<SkillType, List<string>[]>, KeyValuePair<SkillType, List<string>[]>>();
			}
			else
			{
				enumerator = _currentFrameViewSkillEffectMap.AsValueEnumerable().GetEnumerator<FromDictionary<SkillType, List<string>[]>, KeyValuePair<SkillType, List<string>[]>>();
			}
			try
			{
				while (true)
				{
					bool flag = enumerator.MoveNext();
					KeyValuePair<SkillType, List<string>[]> current = enumerator.Current;
					if (!flag)
					{
						break;
					}
					Span<List<string>> span = current.Value.AsSpan();
					if (span.Length < 1)
					{
						continue;
					}
					int num = span.Length;
					int num2 = 0;
					while (true)
					{
						span[num2].Clear();
						if (num == 1)
						{
							break;
						}
						num2++;
						num += -1;
					}
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			using (ValueEnumerator<FromDictionary<SkillType, Stack<string>[]>, KeyValuePair<SkillType, Stack<string>[]>> valueEnumerator = _stackSkillEffectMap.AsValueEnumerable().GetEnumerator<FromDictionary<SkillType, Stack<string>[]>, KeyValuePair<SkillType, Stack<string>[]>>())
			{
				while (true)
				{
					bool flag2 = valueEnumerator.MoveNext();
					KeyValuePair<SkillType, Stack<string>[]> current2 = valueEnumerator.Current;
					if (!flag2)
					{
						break;
					}
					int num3 = current2.Value.Length;
					if (num3 < 1)
					{
						continue;
					}
					long num4 = 0L;
					int num5 = 0;
					while (true)
					{
						if (current2.Value[(nint)num4].Count > 0)
						{
							List<string>[] array = _currentFrameViewSkillEffectMap[current2.Key];
							if ((uint)num4 >= (uint)array.Length)
							{
								throw new IndexOutOfRangeException();
							}
							Stack<string> stack = current2.Value[(nint)num4];
							if (stack == null)
							{
								throw new NullReferenceException();
							}
							array[(nint)num4].Add(stack.Pop());
							num3 = current2.Value.Length;
							if ((ulong)num4 >= (ulong)(uint)num3)
							{
								throw new IndexOutOfRangeException();
							}
						}
						else
						{
							if (num5 + 1 >= num3)
							{
								break;
							}
							num4++;
							num5++;
						}
					}
				}
			}
			List<IReadOnlySkillEffectState> currentFrameAddedSkillEffects = _currentFrameAddedSkillEffects;
			_hasStackedSkillEffect = false;
			currentFrameAddedSkillEffects.Clear();
			ValueEnumerator<FromDictionary<SkillType, List<string>[]>, KeyValuePair<SkillType, List<string>[]>> enumerator2;
			if (currentFrameUpdateSkillEffect.Length >= 1)
			{
				long num6 = 0L;
				while (true)
				{
					IReadOnlySkillEffectState readOnlySkillEffectState = currentFrameUpdateSkillEffect[(int)num6];
					if (readOnlySkillEffectState.SimulateState == SkillSimulateState.ExecuteFrame)
					{
						IReadOnlySkillEffect skillEffect = readOnlySkillEffectState.SkillEffect;
						IReadOnlySkill skill = readOnlySkillEffectState.ParentSkillState.Skill;
						if (_currentFrameViewSkillEffectMap.ContainsKey(skill.Type) && !IsAddedInCurrentFrame(readOnlySkillEffectState))
						{
							_currentFrameAddedSkillEffects.Add(readOnlySkillEffectState);
							string valueOrDefault = _skillEffectTypeNameDictionary.GetValueOrDefault(skillEffect.SkillEffectType, "null");
							_currentFrameViewSkillEffectMap[skill.Type][skill.MemberSkillIndex].Add(valueOrDefault);
						}
					}
					if (num6 + 1L == (uint)currentFrameUpdateSkillEffect.Length)
					{
						break;
					}
					num6++;
				}
				enumerator2 = _currentFrameViewSkillEffectMap.AsValueEnumerable().GetEnumerator<FromDictionary<SkillType, List<string>[]>, KeyValuePair<SkillType, List<string>[]>>();
			}
			else
			{
				enumerator2 = _currentFrameViewSkillEffectMap.AsValueEnumerable().GetEnumerator<FromDictionary<SkillType, List<string>[]>, KeyValuePair<SkillType, List<string>[]>>();
			}
			try
			{
				while (true)
				{
					bool flag3 = enumerator2.MoveNext();
					KeyValuePair<SkillType, List<string>[]> current3 = enumerator2.Current;
					if (!flag3)
					{
						break;
					}
					if (current3.Value.Length < 1)
					{
						continue;
					}
					long num7 = 0L;
					int num8 = 0;
					while (true)
					{
						foreach (string item in current3.Value[(nint)num7])
						{
							if (_reusableSkillEffectCellStack.Count >= 1)
							{
								ShowCell(current3.Key, num8, item);
								continue;
							}
							_stackSkillEffectMap[current3.Key][(nint)num7].Push(item);
							_hasStackedSkillEffect = true;
						}
						if (num8 + 1 >= current3.Value.Length)
						{
							break;
						}
						num7 = (uint)(num8 + 1);
						num8++;
					}
				}
			}
			finally
			{
				enumerator2.Dispose();
			}
		}

		private bool IsAddedInCurrentFrame(IReadOnlySkillEffectState skillEffectState)
		{
			SkillEffectType skillEffectType = skillEffectState.SkillEffect.SkillEffectType;
			bool flag;
			using (List<IReadOnlySkillEffectState>.Enumerator enumerator = _currentFrameAddedSkillEffects.GetEnumerator())
			{
				IReadOnlySkillEffectState current;
				do
				{
					flag = enumerator.MoveNext();
					if (!flag)
					{
						break;
					}
					current = enumerator.Current;
				}
				while (current.SkillEffect.SkillEffectType != skillEffectType || !current.ParentSkillState.Equals(skillEffectState.ParentSkillState));
			}
			return flag;
		}

		private UISkillEffectCell CreateCell()
		{
			UISkillEffectCell uISkillEffectCell = UnityEngine.Object.Instantiate(_skilLEffectCellPrefab, _cellViewRoot);
			uISkillEffectCell.gameObject.SetActiveFast(active: false);
			return uISkillEffectCell;
		}

		private void ShowCell(SkillType skillType, int memberIndex, string skillEffectName)
		{
			UISkillEffectCell uISkillEffectCell = _reusableSkillEffectCellStack.Pop();
			_cellLayOuter.InsertCellToTop(uISkillEffectCell);
			if (!_skillTypeParamMap.TryGetValue(skillType, out var value))
			{
				Debug.LogError(string.Format("SkillType {0} 用の設定がないので{1}に追加してください", skillType, "UISkillEffectView"));
			}
			IMemberDataContainer memberDataContainer = _liveDataContainer.MemberDataContainer;
			Sprite memberSprite;
			if (skillType != SkillType.GekisouSupport && skillType != SkillType.Support)
			{
				IMemberData memberData = memberDataContainer.SelfMemberSkillOrderMemberList[memberIndex];
				memberSprite = _resourceContainer.PlayerMemberSkillSpriteAssetDictionary[memberData.ID];
			}
			else
			{
				int index = memberDataContainer.SelfMemberSkillOrderIndexList[memberIndex];
				ISupportData supportData = memberDataContainer.SelfSupportList[index];
				memberSprite = _resourceContainer.PlayerSupportSkillSpriteAssetDictionary[supportData.MasterSupportCardId];
			}
			Sprite frameSprite;
			Sprite baseSprite;
			if (value != null)
			{
				frameSprite = value.frameSprite;
				baseSprite = value.baseSprite;
			}
			else
			{
				frameSprite = null;
				baseSprite = null;
			}
			uISkillEffectCell.ShowCell(skillEffectName, frameSprite, baseSprite, memberSprite, OnShowComplete);
		}

		private void OnShowComplete(UISkillEffectCell cell)
		{
			_cellLayOuter.DisableCell(cell);
			_reusableSkillEffectCellStack.Push(cell);
		}

		public UniTask RenderOneFrame(CancellationToken ct)
		{
			if (_isShowSkillEffect)
			{
				return LiveEffectWarmupUtility.RenderOneFrameAsync(gameObject, ct);
			}
			UniTask completedTask = UniTask.CompletedTask;
			UniTask completedTask2 = UniTask.CompletedTask;
			return UniTask.CompletedTask;
		}

		public void StateInitialize()
		{
			if (!_isShowSkillEffect)
			{
				return;
			}
			foreach (Transform item in _cellViewRoot)
			{
				if (item.gameObject.activeSelf && item.TryGetComponent<UISkillEffectCell>(out var component))
				{
					component.Resume();
					_cellLayOuter.DisableCell(component);
					_reusableSkillEffectCellStack.Push(component);
				}
			}
			using (ValueEnumerator<FromDictionary<SkillType, Stack<string>[]>, KeyValuePair<SkillType, Stack<string>[]>> valueEnumerator = _stackSkillEffectMap.AsValueEnumerable().GetEnumerator<FromDictionary<SkillType, Stack<string>[]>, KeyValuePair<SkillType, Stack<string>[]>>())
			{
				while (true)
				{
					bool flag = valueEnumerator.MoveNext();
					KeyValuePair<SkillType, Stack<string>[]> current = valueEnumerator.Current;
					if (!flag)
					{
						break;
					}
					Span<Stack<string>> span = current.Value.AsSpan();
					if (span.Length < 1)
					{
						continue;
					}
					int num = span.Length;
					int num2 = 0;
					while (true)
					{
						span[num2].Clear();
						if (num == 1)
						{
							break;
						}
						num2++;
						num += -1;
					}
				}
			}
			_hasStackedSkillEffect = false;
		}

		public void Pause()
		{
			if (!_isShowSkillEffect)
			{
				return;
			}
			foreach (Transform item in _cellViewRoot)
			{
				if (item.gameObject.activeSelf && item.TryGetComponent<UISkillEffectCell>(out var component))
				{
					component.Pause();
				}
			}
		}

		public void Resume()
		{
			if (!_isShowSkillEffect)
			{
				return;
			}
			foreach (Transform item in _cellViewRoot)
			{
				if (item.gameObject.activeSelf && item.TryGetComponent<UISkillEffectCell>(out var component))
				{
					component.Resume();
				}
			}
		}
	}
}
