using System.Threading;
using App.LiveBase;
using App.Utility;
using Cysharp.Threading.Tasks;
using Fwk.Utility;
using SiriusAsset;
using UnityEngine;
using UnityEngine.UI;

namespace App.Live
{
	[RequireComponent(typeof(CanvasGroup))]
	public class UILiveRankingMyRankNumberView : MonoBehaviour
	{
		private static readonly int IDLING_ANIMATOR_HASH = Animator.StringToHash("Idling");

		[SerializeField]
		private Image _numberImage;

		[SerializeField]
		private Image _numberEffectImage;

		[SerializeField]
		private Animator _animator;

		[SerializeField]
		private bool _twoSplitLaneTerms;

		[SerializeField]
		private CanvasGroup _canvasGroup;

		private Sprite[] _rankSprites;

		private Sprite[] _rankEffectSprites;

		private int _currentRank;

		private CancellationTokenSource? _cancellationTokenSource = new CancellationTokenSource();

		private void OnDestroy()
		{
			CancellationTokenSource cancellationTokenSource = _cancellationTokenSource;
			if (cancellationTokenSource != null)
			{
				cancellationTokenSource.Cancel();
				CancellationTokenSource cancellationTokenSource2 = _cancellationTokenSource;
				if (cancellationTokenSource2 == null)
				{
					_cancellationTokenSource = null;
					return;
				}
				cancellationTokenSource2.Dispose();
			}
			_cancellationTokenSource = null;
		}

		public void Initialize(IReadOnlyLiveBootData bootData, LiveRankSpriteAsset rankSpriteAsset)
		{
			if ((bootData.Gameplay.LivePlaySettings.LiveMode | LiveMode.Tutorial) != LiveMode.Tutorial)
			{
				if (rankSpriteAsset == null)
				{
					gameObject.SetActiveFast(active: false);
					return;
				}
				_rankSprites = rankSpriteAsset.RankNumberSprites;
				_rankEffectSprites = rankSpriteAsset.RankNumberEffectSprites;
				_animator.SetTrigger(IDLING_ANIMATOR_HASH);
				Sprite[] rankSprites = _rankSprites;
				_numberImage.sprite = rankSprites[0];
				_numberImage.SetNativeSize();
				Sprite[] rankEffectSprites = _rankEffectSprites;
				_numberEffectImage.sprite = rankEffectSprites[0];
				_numberEffectImage.SetNativeSize();
				_currentRank = 1;
			}
			else
			{
				gameObject.SetActiveFast(active: false);
			}
		}

		public void SetActive(bool isActive)
		{
			_canvasGroup.alpha = ((!isActive) ? 0f : 1f);
		}
	}
}
