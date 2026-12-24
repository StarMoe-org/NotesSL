using System;
using System.Collections.Generic;
using App.LiveBase;
using NaughtyAttributes;
using SiriusAsset;
using UnityEngine;
using ZLinq;

namespace App.Live
{
	public abstract class GekisouResultViewBase : MonoBehaviour, IGekisouResultView
	{
		[Serializable]
		internal class MissionSprite
		{
			public GekisouMissionType _gekisouMissionType;

			public Sprite _sprite;
		}

		[SerializeField]
		private MissionSprite[] _missionSprites;

		[SerializeField]
		private Sprite[] _rankSprites;

		[SerializeField]
		private Color[] _rankColors;

		[SerializeField]
		private Animator _animator;

		[SerializeField]
		private string _rankAnimClipName = "gekisou_result_rank";

		[SerializeField]
		private string _bonusupAnimClipName = "gekisou_result_bonusup";

		[SerializeField]
		private string _luckAnimClipName = "gekisou_result_luck";

		[SerializeField]
		private string _isSkipClipName = "is_skip";

		private Dictionary<GekisouMissionType, Sprite> _missionSpriteDictionary;

		private int _rankAnimClipHash;

		private int _bonusupAnimClipHash;

		private int _luckAnimClipHash;

		private int _isSkipRankParamHash;

		protected int RankCache { get; private set; }

		protected abstract int ScoreBonusViewCount { get; }

		public abstract void SetSpriteAssets(GekisouNumberSpriteAsset numberSpriteAsset, GekisouRankNumberSpriteAsset rankNumberSpriteAsset);

		protected abstract void InitializeScoreBonusViews();

		public abstract void UpdateScoreBonusView(int index, bool isActive, int scoreFactor);

		protected abstract void UpdateLuckPoint(int point);

		protected abstract void SetMissionTitleSprite(Sprite sprite);

		protected abstract void SetRankSprite(Sprite sprite);

		protected abstract void SetRankGlowColor(Color color);

		protected abstract void SetRankImageActive(bool isActive);

		protected abstract void SetRankGlowActive(bool isActive);

		protected abstract void SetMissionTitleActive(bool isActive);

		protected virtual void InitializeParticles()
		{
		}

		protected virtual void PlayRankParticle(int rankIndex)
		{
		}

		public void SetScale(float scale)
		{
			Transform transform = base.transform;
			float x = Vector3.one.x;
			float y = Vector3.one.y;
			float z = Vector3.one.z;
			transform.localScale = new Vector3
			{
				x = x * scale,
				y = y * scale,
				z = z * scale
			};
		}

		public void Initialize()
		{
			_missionSpriteDictionary = _missionSprites.AsValueEnumerable().ToDictionary((MissionSprite p) => p._gekisouMissionType, (MissionSprite p) => p._sprite);
			InitializeScoreBonusViews();
			int rankAnimClipHash = Animator.StringToHash(_rankAnimClipName);
			string bonusupAnimClipName = _bonusupAnimClipName;
			_rankAnimClipHash = rankAnimClipHash;
			int bonusupAnimClipHash = Animator.StringToHash(bonusupAnimClipName);
			string luckAnimClipName = _luckAnimClipName;
			_bonusupAnimClipHash = bonusupAnimClipHash;
			int luckAnimClipHash = Animator.StringToHash(luckAnimClipName);
			string isSkipClipName = _isSkipClipName;
			_luckAnimClipHash = luckAnimClipHash;
			_isSkipRankParamHash = Animator.StringToHash(isSkipClipName);
			InitializeParticles();
		}

		public void SetParam(GekisouMissionType missionType, int rank, int scoreFactor)
		{
			Dictionary<GekisouMissionType, Sprite> missionSpriteDictionary = _missionSpriteDictionary;
			RankCache = rank;
			if (missionSpriteDictionary.TryGetValue(missionType, out var value))
			{
				SetMissionTitleSprite(value);
			}
			else
			{
				Debug.LogError($"Mission type {missionType} does not have a corresponding sprite.");
			}
			bool flag = IsUpperRank(rank);
			if (flag)
			{
				SetRankSprite(_rankSprites[rank + -1]);
				SetRankGlowColor(_rankColors[rank + -1]);
			}
			SetRankImageActive(flag);
			SetRankGlowActive(flag);
			SetMissionTitleActive(flag);
			_animator.SetBool(_isSkipRankParamHash, !flag);
			int num;
			if (flag)
			{
				int scoreBonusViewCount = ScoreBonusViewCount;
				num = ((rank + -1 >= scoreBonusViewCount + -1) ? (scoreBonusViewCount + -1) : (rank + -1));
			}
			else
			{
				num = -1;
			}
			if (ScoreBonusViewCount < 1)
			{
				return;
			}
			int num2 = 0;
			while (true)
			{
				UpdateScoreBonusView(num2, num == num2, (num == num2) ? scoreFactor : 0);
				if (num2 + 1 >= ScoreBonusViewCount)
				{
					break;
				}
				num2++;
			}
		}

		public void SetLuckPoint(int point)
		{
			UpdateLuckPoint(point);
		}

		[Button(null, EButtonEnableMode.Always)]
		public void PlayRankAndBonusAnim()
		{
			if (IsUpperRank(RankCache))
			{
				PlayRankParticle(RankCache + -1);
			}
			_animator.Play(_rankAnimClipHash);
		}

		[Button(null, EButtonEnableMode.Always)]
		public void PlayBonusAnim()
		{
			_animator.Play(_bonusupAnimClipHash);
		}

		[Button(null, EButtonEnableMode.Always)]
		public void PlayLuckBonusAnim()
		{
			_animator.Play(_luckAnimClipHash);
			if (IsUpperRank(RankCache))
			{
				PlayRankParticle(RankCache + -1);
			}
		}

		private static bool IsUpperRank(int rank)
		{
			return (uint)(rank + -1) < 5u;
		}
	}
}
