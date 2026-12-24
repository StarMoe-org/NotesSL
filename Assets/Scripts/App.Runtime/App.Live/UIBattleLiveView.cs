using App.LiveBase;
using App.LiveLogic.Gekisou;
using App.Network;
using UnityEngine;

namespace App.Live
{
	public class UIBattleLiveView : MonoBehaviour
	{
		[SerializeField]
		private UILiveRankingMyRankNumberView _myRankNumberView;

		[SerializeField]
		private UIBattleLiveRankAnim _myRankAnim;

		[SerializeField]
		private UIBattleLiveHeaderView _battleLiveHeaderView;

		[SerializeField]
		private AnimationPlayer _lastSpurtAnimationPlayer;

		private bool _isBattleLiveActive;

		private void Awake()
		{
			SetActive(isActive: false);
		}

		public void Initialize(IReadOnlyLiveBootData bootData, IReadOnlyLiveMusicScore useMusicScore, IReadOnlyMultiPlayNetworkState multiPlayNetworkState, ILiveDataContainer dataContainer, ILiveResourceContainer resourceContainer, bool isLightweightMode)
		{
			LiveMode liveMode = bootData.Gameplay.LivePlaySettings.LiveMode;
			if (_isBattleLiveActive = liveMode.IsVersusLive())
			{
				_lastSpurtAnimationPlayer.Initialize();
				_myRankNumberView.Initialize(bootData, resourceContainer.LiveRankSpriteAsset);
				_myRankAnim.Initialize(liveMode, resourceContainer.RankingNumberInstances);
				_myRankNumberView.SetActive(isActive: true);
				_battleLiveHeaderView.Initialize(multiPlayNetworkState, resourceContainer);
			}
			else
			{
				_myRankNumberView.SetActive(isActive: false);
				_myRankAnim.SetActive(isActive: false);
				_myRankAnim.gameObject.SetActiveFast(active: false);
				_myRankNumberView.SetActive(isActive: false);
				_battleLiveHeaderView.gameObject.SetActive(value: false);
			}
		}

		public void SetActive(bool isActive)
		{
			gameObject.SetActive(isActive);
			_battleLiveHeaderView.gameObject.SetActive(isActive);
		}
	}
}
