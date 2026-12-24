using System;
using System.Collections.Generic;
using App.LiveBase;
using App.Master;
using Fwk.Generic;
using UnityEngine;

namespace App.Local
{
	[Serializable]
	public class LiveMusicResult : IReadOnlyLiveMusicResult
	{
		[SerializeField]
		private long _mLiveMusicId;

		[SerializeField]
		private int _highScore;

		public long MasterLiveMusicId => _mLiveMusicId;

		public int HighScore => _highScore;

		public LiveMusicResult(long mLiveMusicId)
		{
			_mLiveMusicId = mLiveMusicId;
		}
	}
}
