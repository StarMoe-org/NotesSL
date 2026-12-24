using System.Collections.Generic;
using Fwk.Config;
using Fwk.Generic;
using Fwk.Localization;
using TMPro;
using UnityEngine;

namespace BiliBili.Locale
{
	[DisallowMultipleComponent]
	[RequireComponent(typeof(TMP_Text))]
	public sealed class LocalizeKoreanAdjust : MonoBehaviour
	{
		[SerializeField]
		private FontStyleAdjust _koreanFontStyle = FontStyleAdjust.ForceNormal;

		private TMP_Text _text;

		private bool _registered;

		private bool _captured;

		private FontStyles _origFontStyle;

		private void Awake()
		{
			_text = GetComponent<TMP_Text>();
		}

		private void OnEnable()
		{
			Register();
			if (SingletonBehaviour<LocalizeManager>.ExistsInstance())
			{
				Apply();
			}
		}

		private void OnDisable()
		{
			Unregister();
		}

		private void OnDestroy()
		{
			Unregister();
		}

		private void Register()
		{
			if (!_registered && SingletonBehaviour<LocalizeManager>.ExistsInstance())
			{
				SingletonBehaviour<LocalizeManager>.Instance.RegisterFontChangedFunction(OnFontChanged);
				_registered = true;
			}
		}

		private void Unregister()
		{
			if (_registered)
			{
				if (SingletonBehaviour<LocalizeManager>.ExistsInstance())
				{
					SingletonBehaviour<LocalizeManager>.Instance.UnregisterFontChangedFunction(OnFontChanged);
				}
				_registered = false;
			}
		}

		private void OnFontChanged(List<TMP_FontAsset> _)
		{
			Apply();
		}

		private void Apply()
		{
			if (!(_text == null))
			{
				if (!_captured)
				{
					FontStyles fontStyle = _text.fontStyle;
					_captured = true;
					_origFontStyle = fontStyle;
				}
				TMP_Text text;
				FontStyles fontStyle2;
				if (SingletonBehaviour<LocalizeManager>.Instance.CurrentLocalizeMode == LanguageMode.Korean)
				{
					FontStyleAdjust koreanFontStyle = _koreanFontStyle;
					text = _text;
					fontStyle2 = koreanFontStyle switch
					{
						FontStyleAdjust.ForceNormal => (FontStyles)((uint)_origFontStyle >> 1 << 1), 
						FontStyleAdjust.ForceBold => _origFontStyle | FontStyles.Bold, 
						_ => _origFontStyle, 
					};
				}
				else
				{
					text = _text;
					fontStyle2 = _origFontStyle;
				}
				text.fontStyle = fontStyle2;
			}
		}
	}
}
