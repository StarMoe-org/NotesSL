using Fwk.Generic;
using UnityEngine;

namespace Fwk.UI
{
	[RequireComponent(typeof(UIButton))]
	public class ButtonSound : MonoBehaviour
	{
		[SerializeField]
		private bool _forceManualSoundId;

		[Header("タップ音")]
		[SerializeField]
		private long _masterSoundIDForTappedSe = 2200000000001L;

		[Header("ロングタップ音")]
		[SerializeField]
		private long _masterSoundIDForLongTappingSe;

		[Header("タップ音")]
		[SerializeField]
		private UISoundEffectType _tapSoundType = UISoundEffectType.Select;

		[Header("ロングタップ音")]
		[SerializeField]
		private UISoundEffectType _longTapSoundType;

		private long _defaultMasterSoundIDForTappedSe;

		private long _defaultMasterSoundIDForLongTappingSe;

		private UISoundEffectType _defaultTapSoundType;

		private bool _isInitialized;

		public void SoftReset()
		{
			if (_isInitialized)
			{
				long defaultMasterSoundIDForTappedSe = _defaultMasterSoundIDForTappedSe;
				long defaultMasterSoundIDForLongTappingSe = _defaultMasterSoundIDForLongTappingSe;
				UISoundEffectType defaultTapSoundType = _defaultTapSoundType;
				_masterSoundIDForTappedSe = defaultMasterSoundIDForTappedSe;
				_masterSoundIDForLongTappingSe = defaultMasterSoundIDForLongTappingSe;
				_tapSoundType = defaultTapSoundType;
			}
		}

		public void Init()
		{
			if (!_isInitialized)
			{
				long masterSoundIDForTappedSe = _masterSoundIDForTappedSe;
				long masterSoundIDForLongTappingSe = _masterSoundIDForLongTappingSe;
				UISoundEffectType tapSoundType = _tapSoundType;
				_isInitialized = true;
				_defaultMasterSoundIDForTappedSe = masterSoundIDForTappedSe;
				_defaultMasterSoundIDForLongTappingSe = masterSoundIDForLongTappingSe;
				_defaultTapSoundType = tapSoundType;
			}
		}

		public void PlayTappedSound()
		{
			if (!SingletonBehaviour<UIManager>.ExistsInstance())
			{
				return;
			}
			if (_forceManualSoundId)
			{
				if (_masterSoundIDForTappedSe >= 1L)
				{
					SingletonBehaviour<UIManager>.Instance.PlayUISound(_masterSoundIDForTappedSe);
				}
			}
			else if (_tapSoundType != UISoundEffectType.None)
			{
				SingletonBehaviour<UIManager>.Instance.PlayUISound(_tapSoundType);
			}
		}

		public void PlayLongTappingSound()
		{
			if (!SingletonBehaviour<UIManager>.ExistsInstance())
			{
				return;
			}
			if (_forceManualSoundId)
			{
				if (_masterSoundIDForLongTappingSe >= 1L)
				{
					SingletonBehaviour<UIManager>.Instance.PlayUISound(_masterSoundIDForLongTappingSe);
				}
			}
			else if (_longTapSoundType != UISoundEffectType.None)
			{
				SingletonBehaviour<UIManager>.Instance.PlayUISound(_longTapSoundType);
			}
		}

		public void SetMasterSoundIDForTappedSe(long masterSoundId)
		{
			_masterSoundIDForTappedSe = masterSoundId;
		}

		public void SetSoundEffectTypeForTappedSe(UISoundEffectType soundEffectType)
		{
			_tapSoundType = soundEffectType;
		}
	}
}
