using System;
using System.Collections.Generic;
using System.Linq;
using App.CardParameter;
using App.LiveBase;
using App.Master;
using App.Sort;
using Fwk.Generic;
using UnityEngine;
using ZLinq;
using ZLinq.Linq;

namespace App.Local
{
	[Serializable]
	public class MemoryMusicGroup : IReadOnlyMemoryMusicGroup, IMemoryMusicGroupFilterTarget, IIdentifier, IOrderNum, ICardPower, IProgress
	{
		private MasterMemoryMusicGroup _master;

		private MasterMemoryMusicBonus? _currentBonus;

		public MasterMemoryMusicGroup Master => _master;

		public MasterMemoryMusicBonus? CurrentBonus => _currentBonus;
	}
}
