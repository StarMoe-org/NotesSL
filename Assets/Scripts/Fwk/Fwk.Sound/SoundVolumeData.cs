using System;
using UnityEngine;

namespace Fwk.Sound
{
	[Serializable]
	public class SoundVolumeData
	{
		[Header("サウンドカテゴリ名")]
		public string CategoryName;

		[Header("デフォルト音量")]
		public float DefaultVolume = 1f;
	}
}
