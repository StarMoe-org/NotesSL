using System.Threading;
using Cysharp.Threading.Tasks;
using Fwk;

namespace App.Live
{
	public sealed class SoloLiveInitializeStateNode : LiveInitializeStateNodeBase
	{
		public SoloLiveInitializeStateNode(LiveStateProperty property)
			: base(property)
		{
		}

		protected override void OnInitialize(IStateTransitionParam param)
		{
		}

		protected override UniTask RenderOneFrameDerivation(CancellationToken ct)
		{
			return UniTask.CompletedTask;
		}
	}
}
