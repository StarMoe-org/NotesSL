using System;
using App.Live.GameView;
using SiriusAsset;
using UnityEngine;

namespace App.Live
{
	public class GekisouResultView : GekisouResultViewBase
	{
		[SerializeField]
		private SpriteRenderer _missionTitleImageRenderer;

		[SerializeField]
		private SpriteRenderer _rankImageRenderer;

		[SerializeField]
		private SpriteRenderer _rankImageGlowRenderer;

		[SerializeField]
		private WorldSpriteNumberView[] _scoreBonusViews;

		[SerializeField]
		private WorldSpriteNumberView _totalLuckPoint;

		[SerializeField]
		[Header("ランク別の乗算記号・パーセント（index 0..2 = 1〜3 位、index 3 = 4 位以下）")]
		private SpriteRenderer[] _scoreBonusCrossRenderers;

		[SerializeField]
		private SpriteRenderer[] _scoreBonusPercentRenderers;

		[SerializeField]
		[Header("Luck ポイントの Pt 表記")]
		private SpriteRenderer _luckPointUnitRenderer;

		[SerializeField]
		private ParticleSystem[] _rankParticleSystems;

		[SerializeField]
		private LiveGameParticleCallback[] _rankParticleCallbacks;

		protected override int ScoreBonusViewCount => _scoreBonusViews.Length;

		public override void SetSpriteAssets(GekisouNumberSpriteAsset numberSpriteAsset, GekisouRankNumberSpriteAsset rankNumberSpriteAsset)
		{
			if (numberSpriteAsset != null)
			{
				_totalLuckPoint.SetSprites(numberSpriteAsset.DigitSprites);
				if (_luckPointUnitRenderer != null)
				{
					_luckPointUnitRenderer.sprite = numberSpriteAsset.PointUnitSprite;
				}
			}
			if (!(rankNumberSpriteAsset != null))
			{
				return;
			}
			WorldSpriteNumberView[] scoreBonusViews = _scoreBonusViews;
			int num = 0;
			long num2 = 0L;
			while (true)
			{
				int num3 = scoreBonusViews.Length;
				if (num >= num3)
				{
					break;
				}
				if ((uint)num >= (uint)num3)
				{
					throw new IndexOutOfRangeException();
				}
				if (rankNumberSpriteAsset is null)
				{
					throw new NullReferenceException();
				}
				scoreBonusViews[(nint)num2].SetSprites(rankNumberSpriteAsset.GetGroup(num + 1).DigitSprites);
				scoreBonusViews = _scoreBonusViews;
				num++;
				num2++;
			}
			SpriteRenderer[] scoreBonusCrossRenderers = _scoreBonusCrossRenderers;
			long num4 = 0L;
			int num5 = 0;
			while (num4 < scoreBonusCrossRenderers.Length)
			{
				if (scoreBonusCrossRenderers[(nint)num4] != null)
				{
					SpriteRenderer[] scoreBonusCrossRenderers2 = _scoreBonusCrossRenderers;
					if ((uint)num4 >= (uint)scoreBonusCrossRenderers2.Length)
					{
						throw new IndexOutOfRangeException();
					}
					if (rankNumberSpriteAsset is null)
					{
						throw new NullReferenceException();
					}
					scoreBonusCrossRenderers2[(nint)num4].sprite = rankNumberSpriteAsset.GetGroup(num5 + 1).CrossSprite;
				}
				scoreBonusCrossRenderers = _scoreBonusCrossRenderers;
				num4++;
				num5++;
			}
			SpriteRenderer[] scoreBonusPercentRenderers = _scoreBonusPercentRenderers;
			long num6 = 0L;
			int num7 = 0;
			while (true)
			{
				if (num6 >= scoreBonusPercentRenderers.Length)
				{
					return;
				}
				if (scoreBonusPercentRenderers[(nint)num6] != null)
				{
					SpriteRenderer[] scoreBonusPercentRenderers2 = _scoreBonusPercentRenderers;
					if ((uint)num6 >= (uint)scoreBonusPercentRenderers2.Length)
					{
						throw new IndexOutOfRangeException();
					}
					if (rankNumberSpriteAsset is null)
					{
						break;
					}
					scoreBonusPercentRenderers2[(nint)num6].sprite = rankNumberSpriteAsset.GetGroup(num7 + 1).PercentSprite;
				}
				scoreBonusPercentRenderers = _scoreBonusPercentRenderers;
				num6++;
				num7++;
			}
			throw new NullReferenceException();
		}

		protected override void SetMissionTitleSprite(Sprite sprite)
		{
			_missionTitleImageRenderer.sprite = sprite;
		}

		protected override void SetRankSprite(Sprite sprite)
		{
			_rankImageRenderer.sprite = sprite;
		}

		protected override void SetRankGlowColor(Color color)
		{
			_rankImageGlowRenderer.color = color;
		}

		protected override void SetRankImageActive(bool isActive)
		{
			_rankImageRenderer.gameObject.SetActiveFast(isActive);
		}

		protected override void SetRankGlowActive(bool isActive)
		{
			_rankImageGlowRenderer.gameObject.SetActiveFast(isActive);
		}

		protected override void SetMissionTitleActive(bool isActive)
		{
			_missionTitleImageRenderer.gameObject.SetActiveFast(isActive);
		}

		protected override void UpdateLuckPoint(int point)
		{
			_totalLuckPoint.UpdateView(point);
		}

		protected override void InitializeScoreBonusViews()
		{
			WorldSpriteNumberView[] scoreBonusViews = _scoreBonusViews;
			if (scoreBonusViews.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				scoreBonusViews[(nint)num].Initialize();
				if (num2 + 1 >= scoreBonusViews.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		public override void UpdateScoreBonusView(int index, bool isActive, int scoreFactor)
		{
			_scoreBonusViews[index].gameObject.SetActiveFast(isActive);
			if (isActive)
			{
				_scoreBonusViews[index].UpdateView(scoreFactor);
			}
		}

		protected override void InitializeParticles()
		{
			ParticleSystem[] rankParticleSystems = _rankParticleSystems;
			if (rankParticleSystems.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					rankParticleSystems[(nint)num].gameObject.SetActive(value: false);
					if (num2 + 1 >= rankParticleSystems.Length)
					{
						break;
					}
					num++;
					num2++;
				}
			}
			LiveGameParticleCallback[] rankParticleCallbacks = _rankParticleCallbacks;
			if (rankParticleCallbacks.Length < 1)
			{
				return;
			}
			long num3 = 0L;
			int num4 = 0;
			while (true)
			{
				rankParticleCallbacks[(nint)num3].RegisterStopCallback(OnFinishParticle);
				if (num4 + 1 >= rankParticleCallbacks.Length)
				{
					break;
				}
				num3++;
				num4++;
			}
		}

		protected override void PlayRankParticle(int rankIndex)
		{
			if ((uint)rankIndex >> 31 << 31 == 0)
			{
				ParticleSystem[] rankParticleSystems = _rankParticleSystems;
				if (rankParticleSystems.Length > rankIndex)
				{
					ParticleSystem particleSystem = rankParticleSystems[rankIndex];
					particleSystem.gameObject.SetActive(value: true);
					particleSystem.Play();
				}
			}
		}

		private void OnFinishParticle(ParticleSystem ps)
		{
			ps.gameObject.SetActive(value: false);
		}
	}
}
