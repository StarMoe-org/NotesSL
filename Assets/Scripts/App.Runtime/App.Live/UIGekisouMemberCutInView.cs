using System;
using System.Collections.Generic;
using App.LiveBase;
using App.LiveLogic;
using App.LiveLogic.Gekisou;
using App.LiveLogic.Skill;
using Fwk.UI;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace App.Live
{
	public class UIGekisouMemberCutInView : UIPart
	{
		[FormerlySerializedAs("_memberImages")]
		[SerializeField]
		private Image[] _characterImages;

		[SerializeField]
		private RawImage[] _backgroundImages;

		[SerializeField]
		private UIGekisouMemberCutInCellSetter _setter;

		[SerializeField]
		private Animator _animator;

		[SerializeField]
		private int _maxShowMemberCount = 5;

		[SerializeField]
		private string _inAnimClipNameFormat = "cutin_member_{0}_in";

		[SerializeField]
		private string _outAnimClipNameFormat = "cutin_member_{0}_out";

		private int[] _inAnimHashArray;

		private int[] _outAnimHashArray;

		private readonly List<int> _cachedMemberIndexList = new List<int>(5);

		private ILiveDataContainer _liveDataContainer;

		private ILiveResourceContainer _resourceContainer;

		private int _currentShowMemberCount;

		private GekisouEffectMode _isGekisouEffectMode;

		private bool IsDisableCutin => _isGekisouEffectMode == GekisouEffectMode.Off;

		public void Initialize(ILiveDataContainer liveDataContainer, ILiveResourceContainer resourceContainer, GekisouEffectMode gekisouEffectMode = GekisouEffectMode.Standard)
		{
			_isGekisouEffectMode = gekisouEffectMode;
			_liveDataContainer = liveDataContainer;
			_resourceContainer = resourceContainer;
			_inAnimHashArray = new int[_maxShowMemberCount + 1];
			_outAnimHashArray = new int[_maxShowMemberCount + 1];
			if ((uint)_maxShowMemberCount > 2147483646u)
			{
				return;
			}
			int num = 0;
			long num2 = 0L;
			while (true)
			{
				string text = string.Format(_inAnimClipNameFormat, num);
				string text2 = string.Format(_outAnimClipNameFormat, num);
				int[] inAnimHashArray = _inAnimHashArray;
				int num3 = Animator.StringToHash(text);
				int[] outAnimHashArray = _outAnimHashArray;
				inAnimHashArray[(nint)num2] = num3;
				outAnimHashArray[(nint)num2] = Animator.StringToHash(text2);
				if (num2 + 1L >= _maxShowMemberCount + 1)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		public void StateInitialize()
		{
			Animator animator = _animator;
			_currentShowMemberCount = 0;
			animator.Rebind();
		}

		public void ManualUpdate(IReadOnlyLiveFrameResult frameResult)
		{
			if (IsDisableCutin)
			{
				return;
			}
			IReadOnlyGekisouFrameResult gekisouFrameResult = frameResult.GekisouFrameResult;
			if (gekisouFrameResult == null)
			{
				return;
			}
			ReadOnlySpan<int> currentFrameStateUpdateRangeIndexList = gekisouFrameResult.CurrentFrameStateUpdateRangeIndexList;
			if (currentFrameStateUpdateRangeIndexList.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				IReadOnlyGekisouRangeState gekisouRangeState = gekisouFrameResult.GetGekisouRangeState(currentFrameStateUpdateRangeIndexList[(int)num]);
				switch (gekisouRangeState.SimulateState)
				{
				case GekisouRangeSimulateState.Standby:
					ShowCutIn(UpdateMemberImages(gekisouRangeState.GekisouRange.GekisouMissionType));
					break;
				case GekisouRangeSimulateState.RangeStartFrame:
					HideCutIn();
					break;
				}
				if (num + 1L == (uint)currentFrameStateUpdateRangeIndexList.Length)
				{
					break;
				}
				num++;
			}
		}

		public void ShowCutIn(int count)
		{
			_currentShowMemberCount = count;
			if (count >= 1)
			{
				int[] inAnimHashArray = _inAnimHashArray;
				int num = inAnimHashArray.Length;
				UIGekisouMemberCutInCellSetter setter = _setter;
				int stateNameHash = inAnimHashArray[count];
				setter.Setup(count);
				_animator.Play(stateNameHash);
			}
		}

		public void HideCutIn()
		{
			int currentShowMemberCount = _currentShowMemberCount;
			if (currentShowMemberCount >= 1)
			{
				int[] outAnimHashArray = _outAnimHashArray;
				int num = outAnimHashArray.Length;
				_animator.Play(outAnimHashArray[currentShowMemberCount]);
			}
		}

		private int UpdateMemberImages(GekisouMissionType missionType)
		{
			IMemberDataContainer memberDataContainer = _liveDataContainer.MemberDataContainer;
			ISkillDataContainer skillDataContainer = _liveDataContainer.SkillDataContainer;
			_cachedMemberIndexList.Clear();
			int count = memberDataContainer.SelfMemberList.Count;
			List<int>.Enumerator enumerator;
			int num2;
			if (count >= 1)
			{
				int num = 0;
				while (true)
				{
					if (skillDataContainer.GekisouSkillOrder[num].GekisouMissionType == missionType)
					{
						_cachedMemberIndexList.Add(memberDataContainer.SelfMemberSkillOrderIndexList[num]);
					}
					if (num + 1 == count)
					{
						break;
					}
					num++;
				}
				enumerator = _cachedMemberIndexList.GetEnumerator();
				num2 = 0;
			}
			else
			{
				enumerator = _cachedMemberIndexList.GetEnumerator();
				num2 = 0;
			}
			try
			{
				while (enumerator.MoveNext())
				{
					int current = enumerator.Current;
					long iD = memberDataContainer.SelfMemberList[current].ID;
					SetupBackground(num2, iD);
					SetupCharacter(num2, iD);
					num2++;
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			return _cachedMemberIndexList.Count;
		}

		private void SetupBackground(int cellIndex, long memberId)
		{
			RawImage[] backgroundImages = _backgroundImages;
			int num = backgroundImages.Length;
			ILiveResourceContainer resourceContainer = _resourceContainer;
			backgroundImages[cellIndex].texture = resourceContainer.MemberBackgroundSpriteCenterFaceAssetDictionary[memberId];
		}

		private void SetupCharacter(int cellIndex, long memberId)
		{
			Image[] characterImages = _characterImages;
			int num = characterImages.Length;
			ILiveResourceContainer resourceContainer = _resourceContainer;
			Image image = characterImages[cellIndex];
			Sprite sprite = (image.sprite = resourceContainer.MemberResultSpriteAssetDictionary[memberId]);
			image.SetNativeSize();
			Rect rect = sprite.rect;
			if (!(rect.width <= 0f) && !(rect.height <= 0f))
			{
				RectTransform rectTransform = image.rectTransform;
				Vector2 pivot = sprite.pivot;
				Vector2 pivot2 = sprite.pivot;
				rectTransform.pivot = new Vector2
				{
					x = pivot.x / rect.width,
					y = pivot2.y / rect.height
				};
			}
		}
	}
}
