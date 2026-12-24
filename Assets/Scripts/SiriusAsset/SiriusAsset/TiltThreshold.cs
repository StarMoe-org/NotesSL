using System;
using UnityEngine;

namespace SiriusAsset
{
	[Serializable]
	public class TiltThreshold
	{
		[Tooltip("中央からの距離がこの値未満の場合、対応するTiltValueを使用")]
		public float Distance;

		[Tooltip("使用する傾き値")]
		public int TiltValue;
	}
}
