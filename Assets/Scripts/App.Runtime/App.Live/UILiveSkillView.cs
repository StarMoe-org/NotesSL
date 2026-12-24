using System.Threading;
using App.LiveLogic.Skill;
using Cysharp.Threading.Tasks;
using Fwk.UI;
using UnityEngine;

namespace App.Live
{
	public class UILiveSkillView : UIPart
	{
		[SerializeField]
		private UISkillEffectView _skillEffectView;

		public void Initialize(IReadOnlyLiveBootViewData bootViewData, ILiveDataContainer liveDataContainer, ILiveResourceContainer resourceContainer)
		{
			_skillEffectView.Initialize(liveDataContainer, resourceContainer, bootViewData.SkillEffectTypeNameDictionary, bootViewData.LiveViewSettings.IsShowSkillEffect);
		}

		public void UpdateView(IReadOnlySkillFrameResult frameResult)
		{
			_skillEffectView.UpdateView(frameResult);
		}

		public UniTask RenderOneFrame(CancellationToken ct)
		{
			return _skillEffectView.RenderOneFrame(ct);
		}

		public void StateInitialize()
		{
			_skillEffectView.StateInitialize();
		}

		public void Pause()
		{
			_skillEffectView.Pause();
		}

		public void Resume()
		{
			_skillEffectView.Resume();
		}
	}
}
