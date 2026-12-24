using UnityEngine;

namespace Fwk.Master
{
	public abstract class MasterDataModel<TId>
	{
		[SerializeField]
		private TId _id;

		public TId GetMasterID()
		{
			return _id;
		}
	}
}
