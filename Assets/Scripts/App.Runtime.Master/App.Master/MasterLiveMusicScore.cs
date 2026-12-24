using System;
using App.Live;
using Fwk.Master;
using UnityEngine;

namespace App.Master
{
	[Serializable]
	public sealed class MasterLiveMusicScore : MasterDataModel<long>, IReadOnlyLiveMusicScoreData
	{
		[Header("譜面テキストのファイル名")]
		[SerializeField]
		private string _musicScoreTextFileName;

		[Header("譜面のレベル")]
		[SerializeField]
		private int _musicScoreLevel;

		[Header("譜面レベルの表示やソートに使用する値")]
		[SerializeField]
		private float _musicScoreDisplayLevel;

		[Header("フルコンボ数")]
		[SerializeField]
		private int _fullComboCount;

		public string MusicScoreTextFileName => _musicScoreTextFileName;

		public int MusicScoreLevel => _musicScoreLevel;

		public float MusicScoreDisplayLevel => _musicScoreDisplayLevel;

		public int FullComboCount => _fullComboCount;
	}
}
