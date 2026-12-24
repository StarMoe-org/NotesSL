using System;
using System.Collections.Generic;
using Common.Master;
using Fwk.Config;
using Fwk.Generic;
using Fwk.Master;
using TMPro;
using UnityEngine;

namespace Fwk.Localization
{
	[RequireComponent(typeof(TMP_Text))]
	public class LocalizeText : MonoBehaviour
	{
		[SerializeField]
		[MasterTextKey]
		private string _masterTextID;

		[SerializeField]
		private bool _localizeEnabled = true;

		private int _localizeFontIndex;

		private Action<string> _onTextChanged;

		private Action<TMP_FontAsset, Material> _onFontChanged;

		private string _materialType;

		private readonly Dictionary<string, string> _replacementWord = new Dictionary<string, string>();

		private readonly Dictionary<string, string> _replacementMasterTextId = new Dictionary<string, string>();

		private bool _isSongTitle;

		private bool _runtimeStaticKey;

		private bool _subscribedToFontChanges;

		private bool _subscribedToTextChanges;

		public string MasterTextID => _masterTextID;

		public bool IsInitialized { get; private set; }

		public static Func<bool> SongTitleUseTranslationProvider { get; set; }

		private void OnDestroy()
		{
			if (SingletonBehaviour<LocalizeManager>.ExistsInstance())
			{
				if (_subscribedToFontChanges)
				{
					SingletonBehaviour<LocalizeManager>.Instance.UnregisterFontChangedFunction(OnFontChanged);
				}
				if (_subscribedToTextChanges)
				{
					SingletonBehaviour<LocalizeManager>.Instance.UnregisterFontChangedFunction(OnTextRefresh);
				}
			}
			_replacementWord.Clear();
			_replacementMasterTextId.Clear();
			_materialType = "";
			_onTextChanged = null;
			_onFontChanged = null;
			IsInitialized = false;
		}

		public void SoftReset()
		{
			_replacementWord.Clear();
			_replacementMasterTextId.Clear();
		}

		public void Init(string fontName, string fontSharedMaterialName, Action<string> onChangeText, Action<TMP_FontAsset, Material> onChangeFont)
		{
			if (IsInitialized || !SingletonBehaviour<LocalizeManager>.ExistsInstance())
			{
				return;
			}
			_onTextChanged = onChangeText;
			_onFontChanged = onChangeFont;
			if (_localizeEnabled)
			{
				if (!SingletonBehaviour<LocalizeManager>.Instance.TryGetFontIndex(fontName, out var index))
				{
					EnsureRuntimeTextRefresh();
					SetMasterTextId(_masterTextID);
				}
				else
				{
					_localizeFontIndex = index;
					_subscribedToFontChanges = true;
					SingletonBehaviour<LocalizeManager>.Instance.RegisterFontChangedFunction(OnFontChanged);
					if (SingletonBehaviour<LocalizeManager>.Instance is null)
					{
						throw new NullReferenceException();
					}
					_materialType = SingletonBehaviour<LocalizeManager>.Instance.GetMaterialType(fontSharedMaterialName);
					OnFontChanged(SingletonBehaviour<LocalizeManager>.Instance.GetCurrentFonts());
				}
			}
			else
			{
				EnsureRuntimeTextRefresh();
				SetMasterTextId(_masterTextID);
			}
			IsInitialized = true;
		}

		public void SetMasterTextId(string newId)
		{
			if (!SingletonBehaviour<LocalizeManager>.ExistsInstance() || SingletonBehaviour<LocalizeManager>.Instance.MasterLocalizationLoader == null)
			{
				return;
			}
			_masterTextID = newId;
			if (string.IsNullOrEmpty(_masterTextID) || !(_masterTextID != "0"))
			{
				return;
			}
			IMasterLocalizationLoader masterLocalizationLoader = SingletonBehaviour<LocalizeManager>.Instance.MasterLocalizationLoader;
			LanguageMode currentLocalizeMode = SingletonBehaviour<LocalizeManager>.Instance.CurrentLocalizeMode;
			string text = masterLocalizationLoader.GetLocalizedText(_masterTextID, currentLocalizeMode);
			if (!string.IsNullOrEmpty(text))
			{
				foreach (KeyValuePair<string, string> item in _replacementWord)
				{
					if (text == null)
					{
						throw new NullReferenceException();
					}
					text = text.Replace(item.Key, item.Value);
				}
				foreach (KeyValuePair<string, string> item2 in _replacementMasterTextId)
				{
					string localizedText = masterLocalizationLoader.GetLocalizedText(item2.Value, currentLocalizeMode);
					if (text == null)
					{
						throw new NullReferenceException();
					}
					text = text.Replace(item2.Key, localizedText);
				}
			}
			_onTextChanged?.Invoke(text);
		}

		private void RefreshSongTitle()
		{
			if (!SingletonBehaviour<LocalizeManager>.ExistsInstance() || SingletonBehaviour<LocalizeManager>.Instance.MasterLocalizationLoader == null || string.IsNullOrEmpty(_masterTextID) || _masterTextID == "0")
			{
				return;
			}
			Func<bool> func = SongTitleUseTranslationProvider;
			LanguageMode languageMode;
			bool flag;
			if (func != null)
			{
				if (!func())
				{
					languageMode = LanguageMode.Japanese;
					flag = true;
				}
				else
				{
					languageMode = SingletonBehaviour<LocalizeManager>.Instance.CurrentLocalizeMode;
					flag = false;
				}
			}
			else
			{
				languageMode = LanguageMode.Japanese;
				flag = true;
			}
			IMasterLocalizationLoader masterLocalizationLoader = SingletonBehaviour<LocalizeManager>.Instance.MasterLocalizationLoader;
			string text = masterLocalizationLoader.GetLocalizedText(_masterTextID, languageMode);
			if (!flag && string.IsNullOrEmpty(text))
			{
				text = masterLocalizationLoader.GetLocalizedText(_masterTextID, LanguageMode.Japanese);
			}
			if (!string.IsNullOrEmpty(text))
			{
				foreach (KeyValuePair<string, string> item in _replacementWord)
				{
					if (text == null)
					{
						throw new NullReferenceException();
					}
					text = text.Replace(item.Key, item.Value);
				}
				foreach (KeyValuePair<string, string> item2 in _replacementMasterTextId)
				{
					string localizedText = masterLocalizationLoader.GetLocalizedText(item2.Value, languageMode);
					if (text == null)
					{
						throw new NullReferenceException();
					}
					text = text.Replace(item2.Key, localizedText);
				}
			}
			_onTextChanged?.Invoke(text);
		}

		private void OnFontChanged(List<TMP_FontAsset> fonts)
		{
			if (this == null || !_localizeEnabled)
			{
				return;
			}
			int count = fonts.Count;
			if (count != 0)
			{
				int num = _localizeFontIndex;
				if ((uint)num >> 31 << 31 != 0 || num >= count)
				{
					Debug.LogWarning("FontIndex is out of range. Use default font.");
					num = 0;
				}
				TMP_FontAsset arg = fonts[num];
				Material arg2 = ((!SingletonBehaviour<LocalizeManager>.Instance.ExistsFontMaterial(num, _materialType)) ? SingletonBehaviour<LocalizeManager>.Instance.GetDefaultFontMaterial(num) : SingletonBehaviour<LocalizeManager>.Instance.GetFontMaterial(num, _materialType));
				_onFontChanged?.Invoke(arg, arg2);
				TMP_Text component = GetComponent<TMP_Text>();
				if (component != null)
				{
					SingletonBehaviour<LocalizeManager>.Instance.ApplyLanguageLineSpacing(component);
				}
				if (SingletonBehaviour<LocalizeManager>.Instance.CurrentLocalizeMode == LanguageMode.English && (uint)name.IndexOf("nowrap", StringComparison.OrdinalIgnoreCase) >> 31 << 31 != 0)
				{
					component.enableWordWrapping = true;
					component.overflowMode = TextOverflowModes.Overflow;
				}
				if (!_isSongTitle)
				{
					SetMasterTextId(_masterTextID);
					return;
				}
			}
			else if (!_isSongTitle)
			{
				return;
			}
			RefreshSongTitle();
		}

		public void RegisterReplacementWord(string oldWord, string newWord)
		{
			_replacementWord[oldWord] = newWord;
			SetMasterTextId(_masterTextID);
		}

		private void EnsureRuntimeTextRefresh()
		{
			if (_runtimeStaticKey && !_subscribedToFontChanges && !_subscribedToTextChanges)
			{
				SingletonBehaviour<LocalizeManager>.Instance.RegisterFontChangedFunction(OnTextRefresh);
				_subscribedToTextChanges = true;
			}
		}

		private void OnTextRefresh(List<TMP_FontAsset> fonts)
		{
			if (this != null)
			{
				if (_isSongTitle)
				{
					RefreshSongTitle();
				}
				else
				{
					SetMasterTextId(_masterTextID);
				}
			}
		}
	}
}
