using System;
using Fwk.Master;
using UnityEngine;

namespace Common.Master
{
	[Serializable]
	public sealed class MasterText : MasterDataModel<string>
	{
		[Header("日本語")]
		[SerializeField]
		private string _japanese;

		[Header("英語")]
		[SerializeField]
		private string _english;

		[Header("繁体字")]
		[SerializeField]
		private string _traditionalChinese;

		[Header("簡体字")]
		[SerializeField]
		private string _simplifiedChinese;

		[Header("韓国語")]
		[SerializeField]
		private string _korean;

		public string Japanese => _japanese;

		public string English => _english;

		public string TraditionalChinese => _traditionalChinese;

		public string SimplifiedChinese => _simplifiedChinese;

		public string Korean => _korean;
	}
}
