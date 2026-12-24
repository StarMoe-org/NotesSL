using System;
using System.Collections.Generic;
using App.LiveBase;
using Fwk.UI;
using UnityEngine;

namespace App
{
	public class UIBattleLiveRankAnim : UIPart
	{
		[SerializeField]
		private CanvasGroup _canvasGroup;

		private Animator[] _rankAnimators;

		public void Initialize(LiveMode livMode, IReadOnlyList<GameObject> rankInstances)
		{
			if (livMode != LiveMode.Solo)
			{
				if (!TrySetUpRankInstances(rankInstances))
				{
					gameObject.SetActiveFast(active: false);
				}
				else
				{
					SetActiveRank(1);
				}
			}
			else
			{
				gameObject.SetActiveFast(active: false);
			}
		}

		public void SetActive(bool isActive)
		{
			_canvasGroup.alpha = ((!isActive) ? 0f : 1f);
		}

		private bool TrySetUpRankInstances(IReadOnlyList<GameObject> rankInstances)
		{
			if (rankInstances != null)
			{
				if (rankInstances.Count != 0)
				{
					Animator[] array = new Animator[rankInstances.Count];
					long num = 0L;
					int num2 = 0;
					while (num < rankInstances.Count)
					{
						GameObject gameObject = rankInstances[num2];
						object arg;
						string format;
						if (!(gameObject == null))
						{
							Animator componentInChildren = gameObject.GetComponentInChildren<Animator>(includeInactive: true);
							if (!(componentInChildren == null))
							{
								gameObject.transform.SetParent(transform, worldPositionStays: false);
								gameObject.SetActiveFast(active: true);
								if (array == null)
								{
									throw new NullReferenceException();
								}
								if (componentInChildren is not null && !(componentInChildren is Animator))
								{
									throw new ArrayTypeMismatchException();
								}
								array[(nint)num] = componentInChildren;
								num++;
								num2++;
								continue;
							}
							arg = num2 + 1;
							format = "順位演出 prefab に Animator がありません: rank {0}";
						}
						else
						{
							arg = num2 + 1;
							format = "順位演出 prefab のインスタンスがありません: rank {0}";
						}
						Debug.LogError(string.Format(format, arg));
						return false;
					}
					_rankAnimators = array;
					return true;
				}
				Debug.LogError("順位演出 prefab がロードされていません");
				return false;
			}
			Debug.LogError("順位演出 prefab がロードされていません");
			return false;
		}

		private Animator SetActiveRank(int rank)
		{
			Animator animator;
			if (rank + -1 >= 0)
			{
				Animator[] rankAnimators = _rankAnimators;
				if (rank + -1 >= rankAnimators.Length)
				{
					Debug.LogError($"Invalid rank: {rank}");
					animator = null;
				}
				else
				{
					long num = 0L;
					animator = null;
					while (num < rankAnimators.Length)
					{
						GameObject gameObject;
						bool active;
						if ((uint)(rank + -1) == num)
						{
							animator = rankAnimators[rank + -1];
							gameObject = animator.gameObject;
							active = true;
						}
						else
						{
							gameObject = rankAnimators[(nint)num].gameObject;
							active = false;
						}
						gameObject.SetActive(active);
						rankAnimators = _rankAnimators;
						num++;
					}
				}
			}
			else
			{
				Debug.LogError($"Invalid rank: {rank}");
				animator = null;
			}
			return animator;
		}
	}
}
