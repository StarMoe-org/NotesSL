using System.Collections.Generic;
using Fwk.Generic;
using TMPro;
using UnityEngine;

namespace Fwk.Localization
{
	public sealed class LocalizeFontBinder
	{
		private readonly TMP_Text _target;

		private readonly string _textKey;

		private readonly bool _applyMaterial;

		private readonly string _baseFontName;

		private readonly string _materialType;

		private bool _registered;

		public LocalizeFontBinder(TMP_Text target, string textKey = null, bool applyMaterial = false)
		{
			_target = target;
			_textKey = textKey;
			_applyMaterial = applyMaterial;
			_baseFontName = ((target != null) ? ((target.font != null) ? target.font.name : null) : null);
			if (applyMaterial && target != null && target.fontSharedMaterial != null && SingletonBehaviour<LocalizeManager>.ExistsInstance())
			{
				_materialType = SingletonBehaviour<LocalizeManager>.Instance.GetMaterialType(target.fontSharedMaterial.name);
			}
		}

		public void Bind()
		{
			if (!_registered && !(_target == null) && SingletonBehaviour<LocalizeManager>.ExistsInstance())
			{
				SingletonBehaviour<LocalizeManager>.Instance.RegisterFontChangedFunction(OnFontChanged);
				_registered = true;
				OnFontChanged(SingletonBehaviour<LocalizeManager>.Instance.GetCurrentFonts());
			}
		}

		public void Unbind()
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

		private void OnFontChanged(List<TMP_FontAsset> fonts)
		{
			bool flag = _target == null;
			if (fonts == null || flag || fonts.Count == 0)
			{
				return;
			}
			int num;
			if (_baseFontName != null)
			{
				if (!SingletonBehaviour<LocalizeManager>.Instance.TryGetFontIndex(_baseFontName, out var index))
				{
					num = 0;
				}
				else
				{
					if ((uint)index >> 31 << 31 != 0)
					{
						num = 0;
						goto IL_0182;
					}
					num = index;
				}
			}
			else
			{
				num = 0;
			}
			if (num >= fonts.Count)
			{
				num = 0;
			}
			IL_0182:
			_target.font = fonts[num];
			if (_applyMaterial)
			{
				Material material = ((!SingletonBehaviour<LocalizeManager>.Instance.ExistsFontMaterial(num, _materialType)) ? SingletonBehaviour<LocalizeManager>.Instance.GetDefaultFontMaterial(num) : SingletonBehaviour<LocalizeManager>.Instance.GetFontMaterial(num, _materialType));
				if (material != null)
				{
					_target.fontSharedMaterial = material;
				}
			}
			SingletonBehaviour<LocalizeManager>.Instance.ApplyLanguageLineSpacing(_target);
			if (!string.IsNullOrEmpty(_textKey))
			{
				string localizedText = SingletonBehaviour<LocalizeManager>.Instance.GetLocalizedText(_textKey);
				if (!string.IsNullOrEmpty(localizedText))
				{
					_target.text = localizedText;
				}
			}
		}
	}
}
