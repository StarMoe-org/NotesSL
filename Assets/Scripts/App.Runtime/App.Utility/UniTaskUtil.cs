using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine;
using ZLinq;

namespace App.Utility
{
	public static class UniTaskUtil
	{
		public static async UniTask UniTaskWaitForPlayUntil(this Animator? animator, int layerIndex = 0, float reachedNormalizedTime = 1f, CancellationToken cancellationToken = default(CancellationToken), int? waitForEnterStateShortNameHash = null)
		{
			Animator animator2 = animator;
			float reachedNormalizedTime2 = reachedNormalizedTime;
			if (animator2 is null)
			{
				return;
			}
			if (!(animator2 == null))
			{
				if (!animator.enabled)
				{
					return;
				}
				await UniTask.NextFrame(cancellationToken);
				if (cancellationToken.IsCancellationRequested)
				{
					return;
				}
				if (!(animator == null))
				{
					if (((int?)waitForEnterStateShortNameHash).HasValue)
					{
						await UniTask.WaitUntil(() => animator == null || animator.GetCurrentAnimatorStateInfo(layerIndex).shortNameHash == waitForEnterStateShortNameHash.Value, PlayerLoopTiming.Update, cancellationToken);
						if (cancellationToken.IsCancellationRequested)
						{
							return;
						}
						if (animator == null)
						{
							throw new OperationCanceledException(cancellationToken);
						}
					}
					int initialStateHash = animator.GetCurrentAnimatorStateInfo(layerIndex).fullPathHash;
					await UniTask.WaitUntil(() =>
					{
						if (!(animator == null))
						{
							AnimatorStateInfo currentAnimatorStateInfo = animator.GetCurrentAnimatorStateInfo(layerIndex);
							if (currentAnimatorStateInfo.normalizedTime >= reachedNormalizedTime2)
							{
								return true;
							}
							return currentAnimatorStateInfo.fullPathHash != initialStateHash;
						}
						return true;
					}, PlayerLoopTiming.Update, cancellationToken);
					if (!(animator == null))
					{
						return;
					}
					throw new OperationCanceledException(cancellationToken);
				}
				throw new OperationCanceledException(cancellationToken);
			}
			throw new OperationCanceledException(cancellationToken);
		}
	}
}
