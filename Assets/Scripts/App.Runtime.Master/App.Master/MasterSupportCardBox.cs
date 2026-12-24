using System;
using System.Collections.Generic;
using Fwk.Master;
using ZLinq;

namespace App.Master
{
	[Serializable]
	public sealed class MasterSupportCardBox : MasterDataModelBox<MasterSupportCard, long>
	{
		private readonly Dictionary<long, IReadOnlyList<MasterSupportCard>> _cardsByCharacterId = new Dictionary<long, IReadOnlyList<MasterSupportCard>>();

		public static MasterSupportCardBox Load()
		{
			return MasterDataModelBox<MasterSupportCard, long>.Load<MasterSupportCardBox>("MasterSupportCard");
		}

		protected override void OnChange()
		{
			_cardsByCharacterId.Clear();
		}
	}
}
