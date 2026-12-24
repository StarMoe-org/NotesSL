using System;
using FTLiveSimulator;
using Fwk.Master;
using UnityEngine;

namespace App.Master
{
	[Serializable]
	public sealed class MasterLiveJudgementAreaOffset : MasterDataModel<long>
	{
		[Header("アシストレベル")]
		[SerializeField]
		private int _assistLevel;

		[Header("判定エリアのオフセットタイプ")]
		[SerializeField]
		private JudgementAreaOffsetType _offsetType;

		[Header("判定エリアのオフセット値X")]
		[SerializeField]
		private float _x;

		[Header("判定エリアのオフセット値Y")]
		[SerializeField]
		private float _y;

		public int AssistLevel => _assistLevel;

		public JudgementAreaOffsetType OffsetType => _offsetType;

		public float X => _x;

		public float Y => _y;
	}
}
