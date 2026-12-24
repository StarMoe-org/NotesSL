using App.Network;
using Fwk.UI;
using UnityEngine;

namespace App.Live
{
	public class UIBattleLiveHeaderView : UIPart
	{
		[SerializeField]
		private int _minDisplayDigits = 8;

		[SerializeField]
		private LiveScoreView _scoreView;

		[SerializeField]
		private UIBattleLiveHeaderPlayerIcons _playerIcons;

		[SerializeField]
		private GameObject _rankIconRoot;

		public void Initialize(IReadOnlyMultiPlayNetworkState multiPlayNetworkState, ILiveResourceContainer resourceContainer)
		{
			_scoreView.Initialize();
			_playerIcons.Initialize(multiPlayNetworkState, resourceContainer);
		}
	}
}
