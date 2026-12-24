using System;
using Fwk.Master;

namespace App.Master
{
	[Serializable]
	public sealed class MasterLiveHapticRecipeBox : MasterDataModelBox<MasterLiveHapticRecipe, long>
	{
		public static MasterLiveHapticRecipeBox Load()
		{
			return MasterDataModelBox<MasterLiveHapticRecipe, long>.Load<MasterLiveHapticRecipeBox>("MasterLiveHapticRecipe");
		}
	}
}
