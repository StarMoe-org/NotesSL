using System;
using App.Master;
using Fwk.Generic;
using UnityEngine;

namespace App.Local
{
	[Serializable]
	public class LiveLaneSkin
	{
		[SerializeField]
		private long _masterId;

		[SerializeField]
		private bool _unlocked;

		public LiveLaneSkin(long masterId, bool unlocked)
		{
			_masterId = masterId;
			_unlocked = unlocked;
		}
	}
}
