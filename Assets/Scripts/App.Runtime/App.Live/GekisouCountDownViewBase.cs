using System;
using System.Collections.Generic;
using App.LiveBase;
using App.LiveLogic;
using App.LiveLogic.Gekisou;
using UnityEngine;

namespace App.Live
{
	public abstract class GekisouCountDownViewBase : MonoBehaviour, IGekisouCountDownView
	{
		[Serializable]
		protected class MissionSpriteParam
		{
			public GekisouMissionType _gekisouMissionType;

			public Sprite _missionTextSprite;
		}

		[SerializeField]
		private Animator _animator;

		[SerializeField]
		private string _inAnimClipName = "gekisou_countdown_in";

		[SerializeField]
		private string _outAnimClipName = "gekisou_countdown_out";

		[SerializeField]
		private string _number1AnimClipName = "gekisou_countdown_1";

		[SerializeField]
		private string _number2AnimClipName = "gekisou_countdown_2";

		[SerializeField]
		private string _number3AnimClipName = "gekisou_countdown_3";

		[SerializeField]
		private float _intAnimDuration = 0.25f;

		[SerializeField]
		protected MissionSpriteParam[] _missionSpriteParams;

		private int _inAnimClipHash;

		private int _outAnimClipHash;

		private int _number1AnimClipHash;

		private int _number2AnimClipHash;

		private int _number3AnimClipHash;

		private bool _initialized;

		private bool _isActive;

		private IReadOnlyList<IReadOnlyGekisouRange> _ranges;

		private Dictionary<GekisouMissionType, MissionSpriteParam> _missionSpriteParamDict;

		private readonly IntCache _currentCountCache = new IntCache();

		protected abstract void SetMissionSprite(Sprite sprite);

		public void SetScale(float scale)
		{
			Transform transform = base.transform;
			float x = Vector3.one.x;
			float y = Vector3.one.y;
			float z = Vector3.one.z;
			transform.localScale = new Vector3
			{
				x = x * scale,
				y = y * scale,
				z = z * scale
			};
		}

		public void Initialize(IReadOnlyList<IReadOnlyGekisouRange> ranges)
		{
			_ranges = ranges;
			_missionSpriteParamDict = new Dictionary<GekisouMissionType, MissionSpriteParam>();
			MissionSpriteParam[] missionSpriteParams = _missionSpriteParams;
			if (missionSpriteParams.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					MissionSpriteParam missionSpriteParam = missionSpriteParams[(nint)num];
					_missionSpriteParamDict[missionSpriteParam._gekisouMissionType] = missionSpriteParam;
					if (num2 + 1 >= missionSpriteParams.Length)
					{
						break;
					}
					num++;
					num2++;
				}
			}
			SetActive(isActive: false);
			string inAnimClipName = _inAnimClipName;
			_initialized = true;
			int inAnimClipHash = Animator.StringToHash(inAnimClipName);
			string outAnimClipName = _outAnimClipName;
			_inAnimClipHash = inAnimClipHash;
			int outAnimClipHash = Animator.StringToHash(outAnimClipName);
			string number1AnimClipName = _number1AnimClipName;
			_outAnimClipHash = outAnimClipHash;
			int number1AnimClipHash = Animator.StringToHash(number1AnimClipName);
			string number2AnimClipName = _number2AnimClipName;
			_number1AnimClipHash = number1AnimClipHash;
			int number2AnimClipHash = Animator.StringToHash(number2AnimClipName);
			string number3AnimClipName = _number3AnimClipName;
			_number2AnimClipHash = number2AnimClipHash;
			_number3AnimClipHash = Animator.StringToHash(number3AnimClipName);
		}

		public void StateInitialize()
		{
			SetActive(isActive: false);
			IntCache currentCountCache = _currentCountCache;
			currentCountCache.PrevValue = 0;
			currentCountCache.CurrentValue = 0;
		}

		public void ManualUpdate(IReadOnlyLiveFrameResult frameResult)
		{
			if (!_initialized)
			{
				return;
			}
			IReadOnlyGekisouFrameResult gekisouFrameResult = frameResult.GekisouFrameResult;
			if (gekisouFrameResult == null)
			{
				return;
			}
			int completedGekisouCount = gekisouFrameResult.CompletedGekisouCount;
			if (completedGekisouCount < _ranges.Count)
			{
				IReadOnlyGekisouRangeState gekisouRangeState = gekisouFrameResult.GetGekisouRangeState(completedGekisouCount);
				IReadOnlyGekisouRange gekisouRange = gekisouRangeState.GekisouRange;
				if (gekisouRange == null)
				{
					SetActive(isActive: false);
					return;
				}
				SetMissionSprite(_missionSpriteParamDict[gekisouRange.GekisouMissionType]._missionTextSprite);
				int gekisouCountDownMax = LivePresenterConstants.GekisouCountDownMax;
				float num = (float)Math.Floor((float)gekisouRangeState.TimeToGekisouRangeMs / 1000f);
				int num2;
				if (num == float.PositiveInfinity)
				{
					num2 = -2147483647;
				}
				else
				{
					float num3 = num;
					num2 = ((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0) + 1;
				}
				int num4 = num2;
				if (num4 < 1)
				{
					SetActive(isActive: false);
					return;
				}
				if (_intAnimDuration + (float)gekisouCountDownMax <= (float)num4)
				{
					SetActive(isActive: false);
					return;
				}
				_currentCountCache.Update(num4);
				SetActive(isActive: true);
				if (_currentCountCache.IsChanged)
				{
					int animHash = GetAnimHash(_currentCountCache.CurrentValue);
					_animator.Play(animHash);
				}
			}
			else
			{
				SetActive(isActive: false);
			}
		}

		private void SetActive(bool isActive)
		{
			if (_isActive != isActive)
			{
				Animator animator = _animator;
				int inAnimClipHash = _inAnimClipHash;
				int outAnimClipHash = _outAnimClipHash;
				animator.Play((!isActive) ? outAnimClipHash : inAnimClipHash);
				_isActive = isActive;
			}
		}

		private int GetAnimHash(int count)
		{
			return count switch
			{
				1 => _number1AnimClipHash, 
				2 => _number2AnimClipHash, 
				3 => _number3AnimClipHash, 
				_ => -1, 
			};
		}
	}
}
