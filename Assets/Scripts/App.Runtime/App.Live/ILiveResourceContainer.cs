using System.Collections.Generic;
using CriWare.Assets;
using Fwk.Video;
using SiriusAsset;
using SiriusAsset.Live;
using UnityEngine;
using UnityEngine.Timeline;

namespace App.Live
{
	public interface ILiveResourceContainer
	{
		byte[] MusicScoreBytes { get; }

		IReadOnlyDictionary<long, Sprite> MemberResultSpriteAssetDictionary { get; set; }

		IReadOnlyDictionary<long, Texture> MemberBackgroundSpriteCenterFaceAssetDictionary { get; set; }

		IReadOnlyDictionary<long, Sprite> PlayerMemberSkillSpriteAssetDictionary { get; set; }

		IReadOnlyDictionary<long, Sprite> PlayerSupportSkillSpriteAssetDictionary { get; set; }

		IReadOnlyList<Sprite> PlayerLeaderMemberThumbnailSpriteAssetArray { get; set; }

		IReadOnlyList<CriManaUsmAsset> GekisouVideoAssetList { get; }

		VideoInfo GekisouVideoInfo { get; }

		VideoInfo LiveBackgroundMovieVideoInfo { get; }

		IReadOnlyList<long> SkillCutInMovieAssetIds { get; }

		IReadOnlyDictionary<long, Vector2> SkillCutInFaceCenterPivotDictionary { get; }

		GameObject LiveStage { get; }

		GameObject StageBlinkLight { get; }

		GameObject GekisouEffectInstance { get; }

		IReadOnlyList<GameObject> RankingNumberInstances { get; }

		GameObject RankIconInstance { get; }

		IReadOnlyDictionary<long, LiveBackgroundCharacterResourceInfo> LiveBackgroundCharacterDictionary { get; }

		Sprite MusicJacket { get; }

		Sprite MusicBlurJacket { get; }

		Sprite LogoSprite { get; }

		LiveNoteSkinAsset LiveNoteSkinAsset { get; }

		LiveNoteEffectAssetSettings LiveNoteEffectAssetSettings { get; }

		LiveLaneEffectAssetSettings LiveLaneEffectAssetSettings { get; }

		LiveJudgementSpriteAsset LiveJudgementSpriteAsset { get; }

		LiveComboSpriteAsset LiveComboSpriteAsset { get; }

		LiveRankSpriteAsset LiveRankSpriteAsset { get; }

		GekisouJudgeSpriteAsset GekisouJudgeSpriteAsset { get; }

		GekisouNumberSpriteAsset GekisouNumberSpriteAsset { get; }

		GekisouRankNumberSpriteAsset GekisouRankNumberSpriteAsset { get; }

		Sprite LightWeightBackgroundStageSprite { get; }

		Sprite LightWeightBackgroundSnapSprite { get; }

		Sprite LiveLaneBGSprite { get; }

		Sprite LiveTapAreaSprite { get; }

		Texture OutSideLineTexture { get; }

		GameObject LiveStartTimelineAsset { get; }

		TimelineAsset LiveFinishTimelineAsset { get; }

		string LiveFinishTimelineAssetKey { get; }
	}
}
