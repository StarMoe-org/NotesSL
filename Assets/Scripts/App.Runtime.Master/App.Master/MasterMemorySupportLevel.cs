using System;
using Fwk.Master;
using UnityEngine;

namespace App.Master
{
	[Serializable]
	public sealed class MasterMemorySupportLevel : MasterDataModel<long>
	{
		[SerializeField]
		private int _performance;

		[SerializeField]
		private int _technic;

		[SerializeField]
		private int _visual;

		public int Performance => _performance;

		public int Technic => _technic;

		public int Visual => _visual;
	}
}
