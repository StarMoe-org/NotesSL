using System;
using Fwk.Master;
using UnityEngine;

namespace App.Master
{
	[Serializable]
	public sealed class MasterLiveSettings : MasterDataModel<long>
	{
		[Header("キー")]
		[SerializeField]
		private string _key;

		[Header("値")]
		[SerializeField]
		private string _value;

		public string Key => _key;

		public string Value => _value;
	}
}
