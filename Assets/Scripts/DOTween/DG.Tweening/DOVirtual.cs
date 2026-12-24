using DG.Tweening.Core.Easing;
using UnityEngine;

namespace DG.Tweening
{
	public static class DOVirtual
	{
		public static Tweener Float(float from, float to, float duration, TweenCallback<float> onVirtualUpdate)
		{
			return DOTween.To(() => from, (float x) =>
			{
				from = x;
			}, to, duration).OnUpdate(() =>
			{
				onVirtualUpdate(from);
			});
		}
	}
}
