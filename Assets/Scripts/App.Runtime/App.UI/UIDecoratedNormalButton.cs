using System;
using System.Collections.Generic;
using Fwk.Config;
using Fwk.Generic;
using Fwk.Localization;
using Fwk.UI;
using Mingle;
using TMPro;
using UnityEngine;
using ZLinq;

namespace App.UI
{
	public class UIDecoratedNormalButton : MonoBehaviour
	{
		public enum AppearanceType
		{
			Normal,
			Positive
		}

		[Serializable]
		private class Preset
		{
			[SerializeField]
			public UIDecoratedNormalButtonFrame.FrameType FrameType;

			[SerializeField]
			public ColorIdentifier TextColorIdentifier;

			[SerializeField]
			[Tooltip("默认（日语）字体材质。语言别材质未设置时也作为兜底使用")]
			public Material TextPresetMaterial;

			[Header("语言别字体材质（未设置时回退到上面的 TextPresetMaterial）")]
			[SerializeField]
			public Material? EnglishTextPresetMaterial;

			[SerializeField]
			public Material? TraditionalChineseTextPresetMaterial;

			[SerializeField]
			public Material? SimplifiedChineseTextPresetMaterial;

			[SerializeField]
			public Material? KoreanTextPresetMaterial;

			[SerializeField]
			public UISoundEffectType TapSoundType = UISoundEffectType.Select;

			public Material ResolveTextPresetMaterial(LanguageMode languageMode)
			{
				Material material = languageMode switch
				{
					LanguageMode.TraditionalChinese => TraditionalChineseTextPresetMaterial, 
					LanguageMode.English => EnglishTextPresetMaterial, 
					LanguageMode.Korean => KoreanTextPresetMaterial, 
					LanguageMode.SimplifiedChinese => SimplifiedChineseTextPresetMaterial, 
					_ => TextPresetMaterial, 
				};
				if (!material)
				{
					material = TextPresetMaterial;
				}
				return material;
			}
		}

		[SerializeField]
		private AppearanceType _appearanceType;

		[SerializeField]
		private SerializableDictionary<AppearanceType, Preset> _presetsByAppearance;

		[SerializeField]
		[Space]
		private UIText _text;

		[SerializeField]
		private UIDecoratedNormalButtonFrame _frame;

		[SerializeField]
		private GraphicColorSynchronizer _textColorSynchronizer;

		[SerializeField]
		private UIButton _button;

		[SerializeField]
		private ButtonSound _sound;

		private bool _isFontChangedRegistered;

		private void OnEnable()
		{
			RegisterFontChanged();
		}

		private void OnDisable()
		{
			UnregisterFontChanged();
		}

		public void ChangeAppearance(AppearanceType appearanceType, bool force = false)
		{
			if (!force && _appearanceType == appearanceType)
			{
				return;
			}
			Preset preset;
			Preset preset2;
			if (_presetsByAppearance.TryGetValue(appearanceType, out Preset value))
			{
				if (value == null)
				{
					return;
				}
				preset = value;
				preset2 = value;
			}
			else
			{
				preset = _presetsByAppearance.Values.AsValueEnumerable().FirstOrDefault();
				if (preset == null)
				{
					return;
				}
				preset2 = preset;
			}
			UIText text = _text;
			_appearanceType = appearanceType;
			text.TargetText.fontMaterial = preset.ResolveTextPresetMaterial(GetCurrentLanguageMode());
			_frame.ChangeFrameType(preset2.FrameType);
			_textColorSynchronizer.SetIdentifier(preset2.TextColorIdentifier);
			if (_sound != null)
			{
				_sound.SetSoundEffectTypeForTappedSe(preset2.TapSoundType);
			}
		}

		private static LanguageMode GetCurrentLanguageMode()
		{
			if (SingletonBehaviour<LocalizeManager>.ExistsInstance())
			{
				return SingletonBehaviour<LocalizeManager>.Instance.CurrentLocalizeMode;
			}
			return LanguageMode.Japanese;
		}

		private void RegisterFontChanged()
		{
			if (!_isFontChangedRegistered && SingletonBehaviour<LocalizeManager>.ExistsInstance())
			{
				SingletonBehaviour<LocalizeManager>.Instance.RegisterFontChangedFunction(OnFontChanged);
				_isFontChangedRegistered = true;
			}
		}

		private void UnregisterFontChanged()
		{
			if (_isFontChangedRegistered)
			{
				if (!SingletonBehaviour<LocalizeManager>.ExistsInstance())
				{
					_isFontChangedRegistered = false;
					return;
				}
				SingletonBehaviour<LocalizeManager>.Instance.UnregisterFontChangedFunction(OnFontChanged);
			}
			_isFontChangedRegistered = false;
		}

		private void OnFontChanged(List<TMP_FontAsset> _)
		{
			if (!(_text == null))
			{
				ChangeAppearance(_appearanceType, force: true);
			}
		}
	}
}
