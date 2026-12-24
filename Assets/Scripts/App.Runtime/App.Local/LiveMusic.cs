using System;
using System.Collections.Generic;
using App.LiveBase;
using App.Master;
using App.Utility;
using Fwk.Generic;
using UnityEngine;
using ZLinq;

namespace App.Local
{
	[Serializable]
	public class LiveMusic : IReadOnlyLiveMusic
	{
		public enum FavoriteGroup
		{
			Group1,
			Group2,
			Group3
		}

		[SerializeField]
		private long _masterId;

		[SerializeField]
		private List<bool> _favorites = new List<bool>();

		[SerializeField]
		private LiveMusicUnlockedStatus _unlockedStatus = LiveMusicUnlockedStatus.Locked;

		public long MasterId => _masterId;

		public MasterLiveMusic Master => SingletonBase<MasterLoader>.Instance.GetLiveMusic(_masterId);

		public bool IsUnlocked => _unlockedStatus == LiveMusicUnlockedStatus.Unlocked;

		public bool IsLocked => _unlockedStatus == LiveMusicUnlockedStatus.Locked;

		public DateTime? UnlockedAt { get; set; }

		public bool IsNotDelivered => _unlockedStatus == LiveMusicUnlockedStatus.NotDelivered;

		public LiveMusic(long masterId)
		{
			_masterId = masterId;
			int num = SingletonBase<MasterLoader>.Instance.GetParameterMusicFavoriteSlots();
			if (num < 1)
			{
				return;
			}
			while (true)
			{
				_favorites.Add(item: false);
				if (num == 1)
				{
					break;
				}
				num += -1;
			}
		}

		public void SetFavorite(FavoriteGroup group, bool value)
		{
			_favorites[(int)group] = value;
		}

		public void Unlock()
		{
			_unlockedStatus = LiveMusicUnlockedStatus.Unlocked;
		}

		public void Lock()
		{
			_unlockedStatus = LiveMusicUnlockedStatus.Locked;
		}

		public void NotDelivered()
		{
			_unlockedStatus = LiveMusicUnlockedStatus.NotDelivered;
		}
	}
}
