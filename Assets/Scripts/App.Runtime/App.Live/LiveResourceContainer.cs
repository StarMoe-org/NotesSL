using System.Collections.Generic;
using CriWare.Assets;
using Fwk.Video;
using SiriusAsset;
using SiriusAsset.Live;
using UnityEngine;
using UnityEngine.Timeline;

namespace App.Live
{
	public class LiveResourceContainer : ILiveResourceContainer
	{
		public byte[] MusicScoreBytes { get; set; }

		public IReadOnlyDictionary<long, Sprite> MemberResultSpriteAssetDictionary { get; set; }

		public IReadOnlyDictionary<long, Texture> MemberBackgroundSpriteCenterFaceAssetDictionary { get; set; }

		public IReadOnlyDictionary<long, Sprite> MemberThumbnailAssetDictionary { get; set; }

		public IReadOnlyDictionary<long, Sprite> PlayerMemberSkillSpriteAssetDictionary { get; set; }

		public IReadOnlyDictionary<long, Sprite> PlayerSupportSkillSpriteAssetDictionary { get; set; }

		public IReadOnlyList<Sprite> PlayerLeaderMemberThumbnailSpriteAssetArray { get; set; }

		public IReadOnlyList<CriManaUsmAsset> GekisouVideoAssetList { get; set; }

		public VideoInfo GekisouVideoInfo { get; set; }

		public VideoInfo LiveBackgroundMovieVideoInfo { get; set; }

		public IReadOnlyList<long> SkillCutInMovieAssetIds { get; set; }

		public IReadOnlyDictionary<long, Vector2> SkillCutInFaceCenterPivotDictionary { get; set; }

		public GameObject LiveStage { get; set; }

		public GameObject StageBlinkLight { get; set; }

		public GameObject GekisouEffectInstance { get; set; }

		public IReadOnlyList<GameObject> RankingNumberInstances { get; set; }

		public GameObject RankIconInstance { get; set; }

		public IReadOnlyDictionary<long, LiveBackgroundCharacterResourceInfo> LiveBackgroundCharacterDictionary { get; set; }

		public Sprite MusicJacket { get; set; }

		public Sprite MusicBlurJacket { get; set; }

		public Sprite LogoSprite { get; set; }

		public LiveNoteSkinAsset LiveNoteSkinAsset { get; set; }

		public LiveNoteEffectAssetSettings LiveNoteEffectAssetSettings { get; set; }

		public LiveLaneEffectAssetSettings LiveLaneEffectAssetSettings { get; set; }

		public LiveJudgementSpriteAsset LiveJudgementSpriteAsset { get; set; }

		public LiveComboSpriteAsset LiveComboSpriteAsset { get; set; }

		public LiveRankSpriteAsset LiveRankSpriteAsset { get; set; }

		public GekisouJudgeSpriteAsset GekisouJudgeSpriteAsset { get; set; }

		public GekisouNumberSpriteAsset GekisouNumberSpriteAsset { get; set; }

		public GekisouRankNumberSpriteAsset GekisouRankNumberSpriteAsset { get; set; }

		public Sprite LightWeightBackgroundStageSprite { get; set; }

		public Sprite LightWeightBackgroundSnapSprite { get; set; }

		public Sprite LiveLaneBGSprite { get; set; }

		public Sprite LiveTapAreaSprite { get; set; }

		public Texture OutSideLineTexture { get; set; }

		public GameObject LiveStartTimelineAsset { get; set; }

		public TimelineAsset LiveFinishTimelineAsset { get; set; }

		public string LiveFinishTimelineAssetKey { get; set; }
	}
}
