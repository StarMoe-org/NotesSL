using App.Master;
using Fwk.Generic;

namespace App.Live
{
	public static class LiveResourceBandResolver
	{
		public static MasterBand Resolve(ILiveResourceLoadParameter param)
		{
			long iD = param.MemberDataContainer.SelfMemberList[2].ID;
			return SingletonBase<MasterLoader>.Instance.GetMemberCard(iD).Character.Band;
		}
	}
}
