using System.Threading;
using Cysharp.Threading.Tasks;
using Fwk.Tween;
using UnityEngine;

namespace Fwk.UI
{
	public class DialogAnimation : MonoBehaviour
	{
		[SerializeField]
		private DOTweenSequence _inAnimation;

		[SerializeField]
		private DOTweenSequence _outAnimation;

		public async UniTask PlayInAnimation(CancellationToken token)
		{
			await _inAnimation.DOPlayAsync(token);
		}

		public async UniTask PlayOutAnimation(CancellationToken token)
		{
			await _outAnimation.DOPlayAsync(token);
		}
	}
}
