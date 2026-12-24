using System;
using App.Generic;
using Cysharp.Threading.Tasks;
using Fwk;
using Fwk.Generic;
using Fwk.Localization;

namespace App.Live
{
	public class SoloLiveResourceLoadStateNode : LiveResourceLoadStateNodeBase
	{
		protected override Type NextStateType => typeof(SoloLiveInitializeStateNode);

		protected override float LoadTimeoutSec => 0f;

		public SoloLiveResourceLoadStateNode(LiveStateProperty property)
			: base(property)
		{
		}

		protected override ILiveResourceLoadParameter CreateLoadParameter()
		{
			IReadOnlyLiveBootData bootData = _property.BootData;
			long masterId = bootData.Music.UseMusic.MasterId;
			bool isGekisouEnabled = bootData.Gameplay.LivePlaySettings.IsGekisouEnabled;
			ILiveDataContainer liveDataContainer = _property.LiveDataContainer;
			LiveResourceLoadParameter liveResourceLoadParameter = LiveResourceLoadStateNodeBase.CreateCommonLoadParameter(skillDataContainer: liveDataContainer.SkillDataContainer, memberDataContainer: liveDataContainer.MemberDataContainer, musicId: masterId, musicScoreData: liveDataContainer.MusicScoreData, liveCharacterDictionary: liveDataContainer.LiveCharacterDictionary, isGekisouEnable: isGekisouEnabled, gekisouEffectMode: bootData.View.LiveGekisouViewSettings.GekisouEffectMode, isShowLiveSkillEffect: bootData.View.LiveViewSettings.IsShowLiveSkillEffect, liveMode: bootData.Gameplay.LivePlaySettings.LiveMode, noteSkinId: bootData.View.LiveViewSettings.NoteSkinId, noteSkinEffectId: bootData.View.LiveViewSettings.NoteEffectSkinId, liveSkinId: bootData.View.LiveViewSettings.LiveSkinId, screenMode: bootData.View.LiveViewSettings.ScreenMode, mvQuality: bootData.View.LiveViewSettings.MvQuality);
			liveResourceLoadParameter.CurrentQuality = bootData.View.CurrentLiveQuality;
			return liveResourceLoadParameter;
		}

		protected override void OnUpdateProgress(float progress)
		{
			if (SingletonBase<LoadingContentManager>.ExistsInstance())
			{
				SingletonBase<LoadingContentManager>.Instance.SetProgress(progress);
			}
		}

		protected override void OnLoadFailed(IFiniteStateMachine finiteStateMachine)
		{
			ShowLoadFailedDialogAsync(finiteStateMachine).Forget();
		}

		private async UniTaskVoid ShowLoadFailedDialogAsync(IFiniteStateMachine finiteStateMachine)
		{
			if (SingletonBase<LoadingContentManager>.ExistsInstance())
			{
				await SingletonBase<LoadingContentManager>.Instance.StopAsync();
			}
			LiveStateProperty property = _property;
			LocalizeManager instance = SingletonBehaviour<LocalizeManager>.Instance;
			await property.ConfirmDialog.ShowAndWait(instance.GetLocalizedText("ui_network_error"), instance.GetLocalizedText("ui_return_music_select"));
			finiteStateMachine.ChangeStateImmediate<SoloLiveForceFinishStateNode>();
		}
	}
}
