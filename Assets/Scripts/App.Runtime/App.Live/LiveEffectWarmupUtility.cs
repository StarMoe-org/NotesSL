using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine;

namespace App.Live
{
	public static class LiveEffectWarmupUtility
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CRenderOneFrameAsync_003Ed__1 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public GameObject root;

			public CancellationToken ct;

			internal List<Animator> _003CenabledAnimatorList_003E5__2;

			internal ParticleSystem[] _003CparticleSystems_003E5__3;

			internal bool[] _003CisPlayingArray_003E5__4;

			internal List<GameObject> _003CinactiveGameObjectList_003E5__5;

			internal CanvasGroup[] _003CcanvasGroups_003E5__6;

			internal float[] _003CalphaArray_003E5__7;

			internal UniTask.Awaiter _003C_003Eu__1;

			public void MoveNext()
			{
				int num15;
				try
				{
					int num = _003C_003E1__state;
					if (num != 0)
					{
						Animator[] componentsInChildren = root.GetComponentsInChildren<Animator>(includeInactive: true);
						_003CenabledAnimatorList_003E5__2 = new List<Animator>(componentsInChildren.Length);
						if (componentsInChildren.Length >= 1)
						{
							long num2 = 0L;
							int num3 = 0;
							while (true)
							{
								Animator animator = componentsInChildren[(nint)num2];
								if (animator.enabled)
								{
									animator.enabled = false;
									_003CenabledAnimatorList_003E5__2.Add(animator);
								}
								if (num3 + 1 >= componentsInChildren.Length)
								{
									break;
								}
								num2++;
								num3++;
							}
						}
						_003CparticleSystems_003E5__3 = root.GetComponentsInChildren<ParticleSystem>(includeInactive: true);
						_003CisPlayingArray_003E5__4 = new bool[_003CparticleSystems_003E5__3.Length];
						ParticleSystem[] array = _003CparticleSystems_003E5__3;
						int num4 = array.Length;
						if (0 < num4)
						{
							int num5 = 0;
							long num6 = 0L;
							int num7 = 0;
							while (true)
							{
								if ((uint)num5 >= (uint)num4)
								{
									throw new IndexOutOfRangeException();
								}
								ParticleSystem particleSystem = array[(nint)num6];
								bool[] array2 = _003CisPlayingArray_003E5__4;
								bool isPlaying = particleSystem.isPlaying;
								if ((uint)num5 >= (uint)array2.Length)
								{
									throw new IndexOutOfRangeException();
								}
								array2[num7] = isPlaying;
								array = _003CparticleSystems_003E5__3;
								num4 = array.Length;
								if (num5 + 1 < num4)
								{
									num5++;
									num6++;
									num7++;
									continue;
								}
								break;
							}
						}
						Transform[] componentsInChildren2 = root.GetComponentsInChildren<Transform>(includeInactive: true);
						_003CinactiveGameObjectList_003E5__5 = new List<GameObject>();
						if (componentsInChildren2.Length >= 1)
						{
							long num8 = 0L;
							int num9 = 0;
							while (true)
							{
								Transform transform = componentsInChildren2[(nint)num8];
								if (!transform.gameObject.activeSelf)
								{
									_003CinactiveGameObjectList_003E5__5.Add(transform.gameObject);
								}
								if (num9 + 1 >= componentsInChildren2.Length)
								{
									break;
								}
								num8 = (uint)(num9 + 1);
								num9++;
							}
						}
						List<GameObject>.Enumerator enumerator = _003CinactiveGameObjectList_003E5__5.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								enumerator.Current.SetActive(value: true);
							}
						}
						finally
						{
							if ((uint)num >> 31 << 31 != 0)
							{
								enumerator.Dispose();
							}
						}
						_003CcanvasGroups_003E5__6 = root.GetComponentsInChildren<CanvasGroup>(includeInactive: true);
						_003CalphaArray_003E5__7 = new float[_003CcanvasGroups_003E5__6.Length];
						CanvasGroup[] array3 = _003CcanvasGroups_003E5__6;
						int num10 = array3.Length;
						if (0 < num10)
						{
							int num11 = 0;
							long num12 = 0L;
							while (true)
							{
								if ((uint)num11 >= (uint)num10)
								{
									throw new IndexOutOfRangeException();
								}
								CanvasGroup canvasGroup = array3[(nint)num12];
								_003CalphaArray_003E5__7[(nint)num12] = canvasGroup.alpha;
								_003CcanvasGroups_003E5__6[(nint)num12].alpha = 1f;
								array3 = _003CcanvasGroups_003E5__6;
								num10 = array3.Length;
								if (num11 + 1 < num10)
								{
									num11++;
									num12++;
									continue;
								}
								break;
							}
						}
						ParticleSystem[] array4 = _003CparticleSystems_003E5__3;
						if (array4.Length >= 1)
						{
							long num13 = 0L;
							int num14 = 0;
							while (true)
							{
								array4[(nint)num13].Simulate(0.5f, withChildren: false, restart: true);
								if (num14 + 1 >= array4.Length)
								{
									break;
								}
								num13++;
								num14++;
							}
						}
					}
					bool flag = default;
					Exception ex;
					try
					{
						UniTask.Awaiter awaiter;
						if (num == 0)
						{
							awaiter = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							_003C_003E1__state = -1;
							flag = true;
						}
						else
						{
							CancellationToken cancellationToken = ct;
							flag = (uint)num >> 31 != 0;
							UniTask task = UniTask.NextFrame(cancellationToken);
							flag = (uint)num >> 31 != 0;
							flag = (uint)num >> 31 != 0;
							if (task.Status != UniTaskStatus.Pending)
							{
								awaiter = new UniTask.Awaiter(in task);
								goto IL_0a83;
							}
							_003C_003E1__state = 0;
							_003C_003Eu__1 = new UniTask.Awaiter(in task);
							flag = false;
							UniTask.Awaiter awaiter2 = new UniTask.Awaiter(in task);
							flag = false;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
							goto end_IL_08ee;
						}
						IL_0a83:
						awaiter.GetResult();
						ex = null;
						num15 = 21;
						goto IL_0aee;
						end_IL_08ee:;
					}
					catch (Exception ex2)
					{
						ex = ex2;
						num15 = 0;
						goto IL_0aee;
					}
					flag = false;
					ex = null;
					num15 = 20;
					IL_0aee:
					if (flag)
					{
						ParticleSystem[] array5 = _003CparticleSystems_003E5__3;
						int num16 = array5.Length;
						if (num16 >= 1)
						{
							int num17 = 0;
							long num18 = 0L;
							int num19 = 0;
							while (true)
							{
								if ((uint)num17 >= (uint)num16)
								{
									throw new IndexOutOfRangeException();
								}
								array5[(nint)num18].Stop(withChildren: false, ParticleSystemStopBehavior.StopEmittingAndClear);
								if (_003CisPlayingArray_003E5__4[num19])
								{
									_003CparticleSystems_003E5__3[num19].Play(withChildren: false);
								}
								array5 = _003CparticleSystems_003E5__3;
								num16 = array5.Length;
								if (num19 + 1 >= num16)
								{
									break;
								}
								num17 = num19 + 1;
								num18 = (uint)(num19 + 1);
								num19++;
							}
						}
						CanvasGroup[] array6 = _003CcanvasGroups_003E5__6;
						int num20 = array6.Length;
						if (0 < num20)
						{
							int num21 = 0;
							long num22 = 0L;
							int num23 = 0;
							while (true)
							{
								if ((uint)num21 >= (uint)num20)
								{
									throw new IndexOutOfRangeException();
								}
								float[] array7 = _003CalphaArray_003E5__7;
								if ((uint)num21 >= (uint)array7.Length)
								{
									throw new IndexOutOfRangeException();
								}
								CanvasGroup canvasGroup2 = array6[(nint)num22];
								if (canvasGroup2 is null)
								{
									throw new NullReferenceException();
								}
								canvasGroup2.alpha = array7[(nint)num22];
								array6 = _003CcanvasGroups_003E5__6;
								num20 = array6.Length;
								if (num23 + 1 < num20)
								{
									num21 = num23 + 1;
									num22 = (uint)(num23 + 1);
									num23++;
									continue;
								}
								break;
							}
						}
						List<GameObject>.Enumerator enumerator2 = _003CinactiveGameObjectList_003E5__5.GetEnumerator();
						try
						{
							while (enumerator2.MoveNext())
							{
								enumerator2.Current.SetActive(value: false);
							}
						}
						finally
						{
							if (flag)
							{
								enumerator2.Dispose();
							}
						}
						List<Animator>.Enumerator enumerator3 = _003CenabledAnimatorList_003E5__2.GetEnumerator();
						try
						{
							while (enumerator3.MoveNext())
							{
								enumerator3.Current.enabled = true;
							}
						}
						finally
						{
							if (flag)
							{
								enumerator3.Dispose();
							}
						}
					}
					if (ex != null)
					{
						throw ex;
					}
				}
				catch (Exception exception)
				{
					_003C_003E1__state = -2;
					_003CenabledAnimatorList_003E5__2 = null;
					_003CparticleSystems_003E5__3 = null;
					_003CisPlayingArray_003E5__4 = null;
					_003CinactiveGameObjectList_003E5__5 = null;
					_003CcanvasGroups_003E5__6 = null;
					_003CalphaArray_003E5__7 = null;
					_003C_003Et__builder.SetException(exception);
					return;
				}
				if (num15 == 0 || num15 == 21)
				{
					_003C_003E1__state = -2;
					_003CenabledAnimatorList_003E5__2 = null;
					_003CparticleSystems_003E5__3 = null;
					_003CisPlayingArray_003E5__4 = null;
					_003CinactiveGameObjectList_003E5__5 = null;
					_003CcanvasGroups_003E5__6 = null;
					_003CalphaArray_003E5__7 = null;
					_003C_003Et__builder.SetResult();
				}
			}

			[DebuggerHidden]
			public void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				_003C_003Et__builder.SetStateMachine(stateMachine);
			}
		}

		[AsyncStateMachine(typeof(_003CRenderOneFrameAsync_003Ed__1))]
		public static UniTask RenderOneFrameAsync(GameObject root, CancellationToken ct)
		{
			_003CRenderOneFrameAsync_003Ed__1 obj = new _003CRenderOneFrameAsync_003Ed__1
			{
				_003C_003E1__state = -1,
				root = root,
				ct = ct
			};
			obj.MoveNext();
			return ((AsyncUniTaskMethodBuilder)obj._003C_003Et__builder).Task;
		}
	}
}
