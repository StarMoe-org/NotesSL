using System;
using FTLiveSimulator;
using SiriusAsset;
using UnityEngine;

namespace App.Live.GameView
{
	public class LiveAllNoteLineViewContainer : MonoBehaviour
	{
		[SerializeField]
		private LiveSlideLineViewContainer _slideContainer;

		[SerializeField]
		private LiveGuideLineViewContainer _guideContainer;

		public float SlideNormalMaxAlpha => _slideContainer.NormalMaxAlpha;

		public float SlideMinGradientMaxAlpha => _slideContainer.MinGradientMaxAlpha;

		public float GuideNormalMaxAlpha => _guideContainer.NormalMaxAlpha;

		public void Initialize(Vector3 spawnPosition, IReadOnlyLiveNoteJudgementRoot judgmentRoot, IReadOnlyJudgementAreaOffsetSettings judgementAreaOffsetSettings, float noteDisplayTimeOffset, float laneTopPositionY, float noteSpeed, LiveNoteSkinAsset noteSkinAsset = null)
		{
			_slideContainer.BeforeInitializeSetup(spawnPosition, judgmentRoot, judgementAreaOffsetSettings, noteDisplayTimeOffset, laneTopPositionY, noteSpeed, noteSkinAsset);
			_slideContainer.Initialize();
			_guideContainer.BeforeInitializeSetup(spawnPosition, judgmentRoot, judgementAreaOffsetSettings, noteDisplayTimeOffset, laneTopPositionY, noteSpeed, noteSkinAsset);
			_guideContainer.Initialize();
		}

		public void ReturnAll()
		{
			_slideContainer.ReturnAll();
			_guideContainer.ReturnAll();
		}

		public LiveNoteLineViewBase Rent(INote beginNote)
		{
			return Rent(LiveNoteLineViewUtility.ConvertToLiveNoteLineViewType(beginNote));
		}

		public LiveNoteLineViewBase Rent(LiveNoteLineViewType type)
		{
			return GetContainer(type).Rent();
		}

		public void Return(LiveNoteLineViewType type, LiveNoteLineViewBase view)
		{
			GetContainer(type).Return(view);
		}

		private ILiveNoteLineViewContainer GetContainer(LiveNoteLineViewType type)
		{
			return type switch
			{
				LiveNoteLineViewType.Slide => (ILiveNoteLineViewContainer)_slideContainer, 
				LiveNoteLineViewType.Guide => _guideContainer, 
				_ => throw new ArgumentOutOfRangeException("type", type, null), 
			};
		}
	}
}
