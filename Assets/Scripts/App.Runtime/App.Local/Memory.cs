using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using App.CardParameter;
using App.LiveBase;
using App.Master;
using App.Utility;
using Fwk.Generic;
using UnityEngine;
using ZLinq;
using ZLinq.Linq;

namespace App.Local
{
	[Serializable]
	public class Memory
	{
		[SerializeField]
		private List<MemoryMusicGroup> _musicGroups = new List<MemoryMusicGroup>();

		private MasterMemoryMemberLevel _currentMemberLevel;

		private MasterMemorySupportLevel _currentSupportLevel;

		public IReadOnlyList<IReadOnlyMemoryMusicGroup> MusicGroups => _musicGroups;

		public CardPower MemberCurrentBonus
		{
			get
			{
				MasterMemoryMemberLevel currentMemberLevel = _currentMemberLevel;
				if (currentMemberLevel != null)
				{
					return currentMemberLevel.GetPowerBonus();
				}
				long bPPerformance = CardPower.Empty.BPPerformance;
				long bPTechnique = CardPower.Empty.BPTechnique;
				long bPVisual = CardPower.Empty.BPVisual;
				return CardPower.Empty;
			}
		}

		public CardPower SupportCurrentBonus
		{
			get
			{
				MasterMemorySupportLevel currentSupportLevel = _currentSupportLevel;
				if (currentSupportLevel != null)
				{
					return currentSupportLevel.GetPowerBonus();
				}
				long bPPerformance = CardPower.Empty.BPPerformance;
				long bPTechnique = CardPower.Empty.BPTechnique;
				long bPVisual = CardPower.Empty.BPVisual;
				return CardPower.Empty;
			}
		}
	}
}
