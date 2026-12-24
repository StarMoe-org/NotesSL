using System;
using System.Collections.Generic;
using Fwk.Master;
using UnityEngine;

namespace App.Master
{
	[Serializable]
	public sealed class MasterLiveCharacterOption : MasterDataModel<long>
	{
		[Header("スケール")]
		[SerializeField]
		private float _scale;

		[Header("オフセット位置x")]
		[SerializeField]
		private float _offsetX;

		[Header("オフセット位置y")]
		[SerializeField]
		private float _offsetY;

		[Header("演奏Live2Dのカメラ位置インデックス")]
		[SerializeField]
		private List<int> _cameraPositionIndex;

		public float Scale => _scale;

		public List<int> CameraPositionIndex => _cameraPositionIndex;

		public Vector2 Offset
		{
			get
			{
				float offsetX = _offsetX;
				float offsetY = _offsetY;
				return new Vector2
				{
					x = offsetX,
					y = offsetY
				};
			}
		}
	}
}
