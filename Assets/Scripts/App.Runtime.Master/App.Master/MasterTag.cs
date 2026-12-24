using System;
using Fwk.Generic;
using Fwk.Localization;
using Fwk.Master;
using UnityEngine;

namespace App.Master
{
	[Serializable]
	public sealed class MasterTag : MasterDataModel<long>
	{
		[Header("タグ名")]
		[SerializeField]
		private string _nameTextID;

		private string _name;

		public string Name
		{
			get
			{
				string text = _name;
				if (text == null)
				{
					text = (_name = SingletonBehaviour<LocalizeManager>.Instance.GetLocalizedText(_nameTextID));
				}
				return text;
			}
		}
	}
}
