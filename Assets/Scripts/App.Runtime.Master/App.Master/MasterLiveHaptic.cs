using System;
using Fwk.Master;
using UnityEngine;

namespace App.Master
{
	[Serializable]
	public sealed class MasterLiveHaptic : MasterDataModel<long>
	{
		[Header("セットID (当面1固定)")]
		[SerializeField]
		private int _setID;

		[Header("振動させる判定")]
		[SerializeField]
		private LiveHapticType _liveHapticType;

		[Header("レシピID")]
		[SerializeField]
		private long _recipeID;

		public new int SetID => _setID;

		public LiveHapticType LiveHapticType => _liveHapticType;

		public long RecipeID => _recipeID;
	}
}
