using System;
using System.Collections.Generic;
using System.Threading;
using App.LiveBase;
using Cysharp.Threading.Tasks;
using Fwk.UI;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.UI;

namespace App.Live
{
	public class UILiveStartCanvas : MonoBehaviour
	{
		[Serializable]
		internal class DifficultyPair
		{
			public LiveDifficulty Difficulty;

			public Sprite Icon;
		}

		[Serializable]
		internal class GekisouMissionIconPair
		{
			public GekisouMissionType MissionType;

			public Sprite Icon;
		}

		private static readonly Dictionary<GekisouMissionType, string> _gekisouMissionNames = new Dictionary<GekisouMissionType, string>
		{
			{
				GekisouMissionType.Luck,
				"LUCK"
			},
			{
				GekisouMissionType.JustCount,
				"JUST"
			},
			{
				GekisouMissionType.Combo,
				"COMBO"
			}
		};

		[SerializeField]
		private CanvasGroup _canvasGroup;

		[SerializeField]
		private GameObject _expandBaseLabel;

		[SerializeField]
		private UIText _musicTitleText;

		[SerializeField]
		private UIText _lyricistText;

		[SerializeField]
		private UIText _singerText;

		[SerializeField]
		private RectTransform _lyricisAndCompositterArea;

		[SerializeField]
		private UITextSizeFitter _lyricistTextSizeFitter;

		[SerializeField]
		private UIText _compositterText;

		[SerializeField]
		private UIText _compositterText2;

		[SerializeField]
		private UITextSizeFitter _compositterTextSizeFitter;

		[SerializeField]
		private UIText _arrangerText;

		[SerializeField]
		private Image[] _jacketImages;

		[SerializeField]
		private Image[] _difficultyImages;

		[SerializeField]
		private DifficultyPair[] _difficultyPairs;

		[SerializeField]
		private UIText[] _musicLevelTexts;

		[SerializeField]
		private UIText[] _highScoreTexts;

		[SerializeField]
		private UIText[] _gekisouTexts;

		[SerializeField]
		private Image[] _gekisouIcons;

		[SerializeField]
		private GekisouMissionIconPair[] _gekisouMissionIconPairs;

		[SerializeField]
		private GameObject[] _battleLiveGameObjects;

		[SerializeField]
		private GameObject[] _simpleModeOnlyObjects;

		[SerializeField]
		private GameObject[] _normalModeOnlyObjects;

		[SerializeField]
		private GameObject[] _musicInfoHeaderObjects;

		[SerializeField]
		private Animator _animator;

		[SerializeField]
		private string _showAnimationClipName = "Show";

		[SerializeField]
		private string _hideAnimationClipName = "Hide";

		private int _showAnimHash;

		private AnimationFinishEventTrigger _showAnimFinishTrigger;

		private int _hideAnimHash;

		private AnimationFinishEventTrigger _hideAnimFinishTrigger;

		private bool _completedAnim;

		private void Awake()
		{
			int showAnimHash = Animator.StringToHash(_showAnimationClipName);
			Animator animator = _animator;
			string showAnimationClipName = _showAnimationClipName;
			_showAnimHash = showAnimHash;
			_showAnimFinishTrigger = new AnimationFinishEventTrigger(animator, showAnimationClipName, OnFinishAnimation);
			int hideAnimHash = Animator.StringToHash(_hideAnimationClipName);
			Animator animator2 = _animator;
			string hideAnimationClipName = _hideAnimationClipName;
			_hideAnimHash = hideAnimHash;
			_hideAnimFinishTrigger = new AnimationFinishEventTrigger(animator2, hideAnimationClipName, OnFinishAnimation);
			CanvasGroup canvasGroup = _canvasGroup;
			_completedAnim = false;
			canvasGroup.alpha = 0f;
		}

		public void Initialize(bool isGekisouEnabled, bool isLightweightMode, IReadOnlyLiveMusicScore musicScore, ILiveResourceContainer resourceContainer)
		{
			Span<GameObject> span = _simpleModeOnlyObjects.AsSpan();
			if (span.Length >= 1)
			{
				int num = span.Length;
				int num2 = 0;
				while (true)
				{
					span[num2].SetActive(isLightweightMode);
					if (num == 1)
					{
						break;
					}
					num2++;
					num += -1;
				}
			}
			Span<GameObject> span2 = _normalModeOnlyObjects.AsSpan();
			if (span2.Length >= 1)
			{
				int num3 = span2.Length;
				int num4 = 0;
				while (true)
				{
					span2[num4].SetActive(!isLightweightMode);
					if (num3 == 1)
					{
						break;
					}
					num4++;
					num3 += -1;
				}
			}
			IReadOnlyLiveMusicScore readOnlyLiveMusicScore = musicScore;
			_musicTitleText.SetText(readOnlyLiveMusicScore.MusicTitle);
			IReadOnlyLiveMusicScore readOnlyLiveMusicScore2 = musicScore;
			_singerText.SetText(readOnlyLiveMusicScore2.SingerName);
			_lyricistText.Localize.SetMasterTextId("ui_credit_lyrics");
			UIText lyricistText = _lyricistText;
			IReadOnlyLiveMusicScore readOnlyLiveMusicScore3 = musicScore;
			lyricistText.Localize.RegisterReplacementWord("{0}", readOnlyLiveMusicScore3.LyricsWriter);
			_compositterText.Localize.SetMasterTextId("ui_credit_composer");
			UIText compositterText = _compositterText;
			IReadOnlyLiveMusicScore readOnlyLiveMusicScore4 = musicScore;
			compositterText.Localize.RegisterReplacementWord("{0}", readOnlyLiveMusicScore4.Composer);
			_compositterText2.Localize.SetMasterTextId("ui_credit_composer");
			UIText compositterText2 = _compositterText2;
			IReadOnlyLiveMusicScore readOnlyLiveMusicScore5 = musicScore;
			compositterText2.Localize.RegisterReplacementWord("{0}", readOnlyLiveMusicScore5.Composer);
			_arrangerText.Localize.SetMasterTextId("ui_credit_arranger");
			UIText arrangerText = _arrangerText;
			IReadOnlyLiveMusicScore readOnlyLiveMusicScore6 = musicScore;
			arrangerText.Localize.RegisterReplacementWord("{0}", readOnlyLiveMusicScore6.Arranger);
			Sprite musicJacket = resourceContainer.MusicJacket;
			Span<Image> span3 = _jacketImages.AsSpan();
			if (span3.Length >= 1)
			{
				int num5 = span3.Length;
				int num6 = 0;
				while (true)
				{
					Image image = span3[num6];
					image.sprite = musicJacket;
					image.SetNativeSize();
					if (num5 == 1)
					{
						break;
					}
					num6++;
					num5 += -1;
				}
			}
			Sprite sprite = Array.Find(_difficultyPairs, (DifficultyPair pair) =>
			{
				IReadOnlyLiveMusicScore readOnlyLiveMusicScore9 = musicScore;
				return pair.Difficulty == readOnlyLiveMusicScore9.LiveDifficulty;
			})?.Icon;
			Span<Image> span4 = _difficultyImages.AsSpan();
			if (span4.Length >= 1)
			{
				int num7 = span4.Length;
				int num8 = 0;
				while (true)
				{
					span4[num8].sprite = sprite;
					if (num7 == 1)
					{
						break;
					}
					num8++;
					num7 += -1;
				}
			}
			Span<UIText> span5 = _musicLevelTexts.AsSpan();
			if (span5.Length >= 1)
			{
				long num9 = 0L;
				while (true)
				{
					IReadOnlyLiveMusicScore readOnlyLiveMusicScore7 = musicScore;
					if (readOnlyLiveMusicScore7 == null)
					{
						throw new NullReferenceException();
					}
					span5[(int)num9].SetText(readOnlyLiveMusicScore7.MusicLevel);
					if (num9 + 1L == (uint)span5.Length)
					{
						break;
					}
					num9++;
				}
			}
			Span<UIText> span6 = _highScoreTexts.AsSpan();
			if (span6.Length >= 1)
			{
				long num10 = 0L;
				while (true)
				{
					IReadOnlyLiveMusicScore readOnlyLiveMusicScore8 = musicScore;
					if (readOnlyLiveMusicScore8 == null)
					{
						throw new NullReferenceException();
					}
					span6[(int)num10].SetText(readOnlyLiveMusicScore8.HighScore);
					if (num10 + 1L == (uint)span6.Length)
					{
						break;
					}
					num10++;
				}
			}
			Span<GameObject> span7 = _battleLiveGameObjects.AsSpan();
			if (span7.Length >= 1)
			{
				int num11 = span7.Length;
				int num12 = 0;
				while (true)
				{
					span7[num12].SetActive(isGekisouEnabled);
					if (num11 == 1)
					{
						break;
					}
					num12++;
					num11 += -1;
				}
			}
			if (isGekisouEnabled)
			{
				IReadOnlyList<IReadOnlyGekisouRange> gekisouRanges = musicScore.GetGekisouRanges();
				long num13 = 0L;
				int num14 = 0;
				while (true)
				{
					GameObject gameObject;
					bool active;
					if (num13 < gekisouRanges.Count)
					{
						IReadOnlyGekisouRange range = gekisouRanges[num14];
						IReadOnlyGekisouRange readOnlyGekisouRange = range;
						string text = _gekisouMissionNames[readOnlyGekisouRange.GekisouMissionType];
						Sprite sprite2 = Array.Find(_gekisouMissionIconPairs, (GekisouMissionIconPair pair) =>
						{
							IReadOnlyGekisouRange readOnlyGekisouRange2 = range;
							return pair.MissionType == readOnlyGekisouRange2.GekisouMissionType;
						})?.Icon;
						_gekisouTexts[(nint)num13].SetText(text);
						_gekisouTexts[(nint)num13].gameObject.SetActive(value: true);
						_gekisouIcons[(nint)num13].sprite = sprite2;
						gameObject = _gekisouIcons[(nint)num13].gameObject;
						active = true;
					}
					else
					{
						_gekisouIcons[(nint)num13].gameObject.SetActive(value: false);
						gameObject = _gekisouTexts[(nint)num13].gameObject;
						active = false;
					}
					gameObject.SetActive(active);
					if (num13 + 1L == 3L)
					{
						break;
					}
					num13++;
					num14++;
				}
				FitUI();
			}
			else
			{
				FitUI();
			}
		}

		[Button(null, EButtonEnableMode.Always)]
		private void FitUI()
		{
			Rect rect = _lyricisAndCompositterArea.rect;
			_lyricistTextSizeFitter.FitSize();
			float textWidth = _lyricistTextSizeFitter.GetTextWidth();
			_compositterTextSizeFitter.FitSize();
			float textWidth2 = _compositterTextSizeFitter.GetTextWidth();
			_compositterText.gameObject.SetActive(textWidth + textWidth2 <= rect.width);
			_compositterText2.gameObject.SetActive(!(textWidth + textWidth2 <= rect.width));
			_expandBaseLabel.SetActive(!(textWidth + textWidth2 <= rect.width));
		}

		private void OnFinishAnimation()
		{
			_completedAnim = true;
		}
	}
}
