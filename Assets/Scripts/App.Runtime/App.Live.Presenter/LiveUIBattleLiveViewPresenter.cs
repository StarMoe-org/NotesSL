using System;
using App.LiveBase;
using App.Network;

namespace App.Live.Presenter
{
	public sealed class LiveUIBattleLiveViewPresenter : IDisposable
	{
		private readonly UIBattleLiveView _battleLiveView;

		public LiveUIBattleLiveViewPresenter(UIBattleLiveView battleLiveView)
		{
			_battleLiveView = battleLiveView;
		}

		public void Initialize(IReadOnlyLiveBootData bootData, IReadOnlyLiveMusicScore useMusicScore, IReadOnlyMultiPlayNetworkState multiPlayNetworkState, ILiveDataContainer dataContainer, ILiveResourceContainer resourceContainer, bool isLightweightMode)
		{
			_battleLiveView.Initialize(bootData, useMusicScore, multiPlayNetworkState, dataContainer, resourceContainer, isLightweightMode);
			SetActiveBattleLiveView(bootData.Gameplay.LivePlaySettings.LiveMode.IsVersusLive());
		}

		public void SetActiveBattleLiveView(bool isActive)
		{
			_battleLiveView.SetActive(isActive);
		}

		public void Dispose()
		{
		}
	}
}
