using System;
using App.Master;
using Fwk.Generic;
using UnityEngine;

namespace App.Local
{
	[Serializable]
	public class LiveNoteEffectSkin
	{
		[SerializeField]
		private long _masterId;

		[SerializeField]
		private bool _unlocked;

		public LiveNoteEffectSkin(long masterId, bool unlocked)
		{
			_masterId = masterId;
			_unlocked = unlocked;
		}
	}
}
