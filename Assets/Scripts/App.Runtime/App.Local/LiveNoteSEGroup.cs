using System;
using App.Master;
using Fwk.Generic;
using UnityEngine;

namespace App.Local
{
	[Serializable]
	public class LiveNoteSEGroup
	{
		[SerializeField]
		private long _masterId;

		[SerializeField]
		private bool _unlocked;

		public LiveNoteSEGroup(long masterId, bool unlocked)
		{
			_masterId = masterId;
			_unlocked = unlocked;
		}
	}
}
