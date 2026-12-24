using System;
using System.Runtime.CompilerServices;
using Cysharp.Text;
using Fwk.Generic;
using Fwk.Localization;
using TMPro;
using UnityEngine;

namespace Fwk.UI
{
	public class UIText : UIPart
	{
		[SerializeField]
		private TMP_Text _targetText;

		[SerializeField]
		private LocalizeText _localizeText;

		private bool _isInitialized;

		private bool _setTextBeforeInit;

		private bool _hasAwakened;

		public TMP_Text TargetText => _targetText;

		public LocalizeText Localize => _localizeText;

		public void SoftReset()
		{
			if (CanLocalize())
			{
				_localizeText.SoftReset();
			}
		}

		protected virtual void Awake()
		{
			TMP_Text targetText = _targetText;
			_hasAwakened = true;
			if (targetText == null)
			{
				_targetText = GetComponent<TMP_Text>();
				if (_localizeText == null)
				{
					_localizeText = GetComponent<LocalizeText>();
				}
			}
			if (SingletonBehaviour<LocalizeManager>.ExistsInstance())
			{
				SingletonBehaviour<LocalizeManager>.Instance.RegisterEmojiSpriteAssetLoadedFunction(OnEmojiSpriteAssetLoaded);
			}
			Init();
		}

		protected override void OnKilled()
		{
			if (SingletonBehaviour<LocalizeManager>.ExistsInstance())
			{
				SingletonBehaviour<LocalizeManager>.Instance.UnregisterEmojiSpriteAssetLoadedFunction(OnEmojiSpriteAssetLoaded);
			}
		}

		private void Init()
		{
			if (!_isInitialized && CanLocalize())
			{
				LocalizeText localizeText = _localizeText;
				if (!localizeText.IsInitialized)
				{
					localizeText.Init((!(_targetText.font != null)) ? string.Empty : _targetText.font.name, (!(_targetText.fontSharedMaterial != null)) ? string.Empty : _targetText.fontSharedMaterial.name, OnTextChanged, OnFontChanged);
					_isInitialized = _localizeText.IsInitialized;
				}
			}
		}

		private void OnTextChanged(string text)
		{
			if (!_isInitialized)
			{
				if (!_setTextBeforeInit)
				{
					SetText(text);
				}
			}
			else
			{
				SetText(text);
			}
		}

		private void OnFontChanged(TMP_FontAsset font, Material material)
		{
			_targetText.font = font;
			_targetText.fontSharedMaterial = material;
		}

		private void OnEmojiSpriteAssetLoaded(TMP_SpriteAsset spriteAsset)
		{
			_targetText.spriteAsset = spriteAsset;
		}

		public void SetText(int value)
		{
			_targetText.SetCharNonAlloc(value);
		}

		public void SetTextBuilder(Utf16ValueStringBuilder builder)
		{
			_targetText.SetText(builder);
		}

		public virtual void SetText(string inText)
		{
			if (!_isInitialized)
			{
				_setTextBeforeInit = true;
			}
			Utf16ValueStringBuilder stringBuilder = ZString.CreateStringBuilder();
			string text = TmpTextHelper.CombineEmojiSequences(_targetText, inText);
			RuntimeHelpers.RunClassConstructor(typeof(Utf16ValueStringBuilder).TypeHandle);
			ReadOnlySpan<char> value = ((text != null) ? global::System.Runtime.InteropServices.MemoryMarshal.CreateReadOnlySpan<char>(ref global::System.Runtime.InteropServices.MemoryMarshal.GetReference(global::System.MemoryExtensions.AsSpan(text)), text.Length) : default(ReadOnlySpan<char>));
			RuntimeHelpers.RunClassConstructor(typeof(Utf16ValueStringBuilder).TypeHandle);
			stringBuilder.Append(value);
			_targetText.SetText(stringBuilder);
			stringBuilder.Dispose();
		}

		public virtual void SetText(string formatText, int inNumber)
		{
			Utf16ValueStringBuilder stringBuilder = ZString.CreateStringBuilder();
			RuntimeHelpers.RunClassConstructor(typeof(Utf16ValueStringBuilder).TypeHandle);
			stringBuilder.AppendFormat(formatText, inNumber);
			_targetText.SetText(stringBuilder);
			stringBuilder.Dispose();
		}

		public bool CanLocalize()
		{
			return _localizeText != null;
		}
	}
}
