using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2CS;
using DG.Tweening.Core.Enums;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace DG.Tweening.Core
{
	internal static class TweenManager
	{
		internal enum CapacityIncreaseMode
		{
			TweenersAndSequences,
			TweenersOnly,
			SequencesOnly
		}

		internal static bool isUnityEditor;

		internal static int maxActive;

		internal static int maxTweeners;

		internal static int maxSequences;

		internal static bool hasActiveTweens;

		internal static bool hasActiveDefaultTweens;

		internal static bool hasActiveLateTweens;

		internal static bool hasActiveFixedTweens;

		internal static bool hasActiveManualTweens;

		internal static int totActiveTweens;

		internal static int totActiveDefaultTweens;

		internal static int totActiveLateTweens;

		internal static int totActiveFixedTweens;

		internal static int totActiveManualTweens;

		internal static int totActiveTweeners;

		internal static int totActiveSequences;

		internal static int totPooledTweeners;

		internal static int totPooledSequences;

		internal static int totTweeners;

		internal static int totSequences;

		internal static bool isUpdateLoop;

		internal static Tween[] _activeTweens;

		private static Tween[] _pooledTweeners;

		private static readonly Stack<Tween> _PooledSequences;

		private static readonly List<Tween> _KillList;

		private static readonly Dictionary<Tween, TweenLink> _TweenLinks;

		private static int _totTweenLinks;

		private static int _maxActiveLookupId;

		private static bool _requiresActiveReorganization;

		private static int _reorganizeFromId;

		private static int _minPooledTweenerId;

		private static int _maxPooledTweenerId;

		private static bool _despawnAllCalledFromUpdateLoopCallback;

		static TweenManager()
		{
			maxActive = 250;
			maxTweeners = 200;
			maxSequences = 50;
			_activeTweens = new Tween[250];
			_pooledTweeners = new Tween[200];
			_PooledSequences = new Stack<Tween>();
			_KillList = new List<Tween>(250);
			_TweenLinks = new Dictionary<Tween, TweenLink>(250);
			_reorganizeFromId = -1;
			_minPooledTweenerId = -1;
			_maxActiveLookupId = -1;
			_maxPooledTweenerId = -1;
			isUnityEditor = Application.isEditor;
		}

		internal static TweenerCore<T1, T2, TPlugOptions> GetTweener<T1, T2, TPlugOptions>() where TPlugOptions : struct, IPlugOptions
		{
			TweenerCore<T1, T2, TPlugOptions> tweenerCore;
			if (totPooledTweeners >= 1)
			{
				Type typeFromHandle = typeof(T1);
				Type typeFromHandle2 = typeof(T2);
				Type typeFromHandle3 = typeof(TPlugOptions);
				int num = _maxPooledTweenerId;
				long num2 = (uint)num;
				while (num > _minPooledTweenerId + -1)
				{
					Tween tween = _pooledTweeners[(nint)num2];
					if (tween != null && (object)tween.typeofT1 == typeFromHandle && (object)tween.typeofT2 == typeFromHandle2 && (object)tween.typeofTPlugOptions == typeFromHandle3)
					{
						if (!(tween is TweenerCore<T1, T2, TPlugOptions>))
						{
							throw new InvalidCastException();
						}
						tweenerCore = tween as TweenerCore<T1, T2, TPlugOptions>;
						AddActiveTween(tweenerCore);
						_pooledTweeners[(nint)num2] = null;
						int minPooledTweenerId = _minPooledTweenerId;
						if (_maxPooledTweenerId != minPooledTweenerId)
						{
							if (_maxPooledTweenerId == num)
							{
								_maxPooledTweenerId += -1;
								totPooledTweeners += -1;
							}
							else if (_minPooledTweenerId != num)
							{
								totPooledTweeners += -1;
							}
							else
							{
								_minPooledTweenerId++;
								totPooledTweeners += -1;
							}
						}
						else
						{
							totPooledTweeners += -1;
						}
						return tweenerCore;
					}
					num2 = (uint)(num + -1);
					num += -1;
				}
				if (totTweeners >= maxTweeners)
				{
					Tween[] pooledTweeners = _pooledTweeners;
					if (pooledTweeners == null)
					{
						throw new NullReferenceException();
					}
					pooledTweeners[_maxPooledTweenerId] = null;
					int maxPooledTweenerId = _maxPooledTweenerId;
					int num3 = totPooledTweeners;
					int num4 = totTweeners;
					_maxPooledTweenerId = maxPooledTweenerId + -1;
					totPooledTweeners = num3 + -1;
					totTweeners = num4 + -1;
				}
			}
			else
			{
				int num5 = maxTweeners;
				if (totTweeners >= num5 + -1)
				{
					int num6 = maxTweeners;
					int num7 = maxSequences;
					IncreaseCapacities(CapacityIncreaseMode.TweenersOnly);
					if (Debugger.logPriority >= 1)
					{
						string newValue = num6 + "/" + num7;
						if (false)
						{
							throw new NullReferenceException();
						}
						string text = "Max Tweens reached: capacity has automatically been increased from #0 to #1. Use DOTween.SetTweensCapacity to set it manually at startup".Replace("#0", newValue);
						RuntimeHelpers.RunClassConstructor(typeof(TweenManager).TypeHandle);
						Debugger.LogWarning(text.Replace("#1", maxTweeners + "/" + maxSequences));
					}
				}
			}
			tweenerCore = new TweenerCore<T1, T2, TPlugOptions>();
			totTweeners++;
			AddActiveTween(tweenerCore);
			return tweenerCore;
		}

		internal static Sequence GetSequence()
		{
			Sequence sequence;
			if (totPooledSequences >= 1)
			{
				Tween tween = _PooledSequences.Pop();
				if (tween != null && !(tween is Sequence))
				{
					throw new InvalidCastException();
				}
				sequence = tween as Sequence;
				AddActiveTween(sequence);
				totPooledSequences += -1;
			}
			else
			{
				int num = maxSequences;
				if (totSequences >= num + -1)
				{
					int num2 = maxSequences;
					int num3 = maxTweeners;
					IncreaseCapacities(CapacityIncreaseMode.SequencesOnly);
					if (Debugger.logPriority >= 1)
					{
						string newValue = num3 + "/" + num2;
						if (false)
						{
							throw new NullReferenceException();
						}
						string text = "Max Tweens reached: capacity has automatically been increased from #0 to #1. Use DOTween.SetTweensCapacity to set it manually at startup".Replace("#0", newValue);
						RuntimeHelpers.RunClassConstructor(typeof(TweenManager).TypeHandle);
						Debugger.LogWarning(text.Replace("#1", maxTweeners + "/" + maxSequences));
					}
				}
				sequence = new Sequence();
				totSequences++;
				AddActiveTween(sequence);
			}
			return sequence;
		}

		internal static void SetUpdateType(Tween t, UpdateType updateType, bool isIndependentUpdate)
		{
			if (t.active)
			{
				UpdateType updateType2 = t.updateType;
				if (updateType2 == updateType)
				{
					t.updateType = updateType;
					t.isIndependentUpdate = isIndependentUpdate;
					return;
				}
				switch (updateType2)
				{
				case UpdateType.Normal:
				{
					int num4 = totActiveDefaultTweens;
					totActiveDefaultTweens = num4 + -1;
					hasActiveDefaultTweens = num4 + -1 > 0;
					break;
				}
				default:
				{
					int num3 = totActiveManualTweens;
					totActiveManualTweens = num3 + -1;
					hasActiveManualTweens = num3 + -1 > 0;
					break;
				}
				case UpdateType.Late:
				{
					int num2 = totActiveLateTweens;
					totActiveLateTweens = num2 + -1;
					hasActiveLateTweens = num2 + -1 > 0;
					break;
				}
				case UpdateType.Fixed:
				{
					int num = totActiveFixedTweens;
					totActiveFixedTweens = num + -1;
					hasActiveFixedTweens = num + -1 > 0;
					break;
				}
				}
				t.updateType = updateType;
				t.isIndependentUpdate = isIndependentUpdate;
				switch (updateType)
				{
				case UpdateType.Normal:
				{
					int num8 = totActiveDefaultTweens;
					hasActiveDefaultTweens = true;
					totActiveDefaultTweens = num8 + 1;
					break;
				}
				default:
				{
					int num7 = totActiveManualTweens;
					hasActiveManualTweens = true;
					totActiveManualTweens = num7 + 1;
					break;
				}
				case UpdateType.Late:
				{
					int num6 = totActiveLateTweens;
					hasActiveLateTweens = true;
					totActiveLateTweens = num6 + 1;
					break;
				}
				case UpdateType.Fixed:
				{
					int num5 = totActiveFixedTweens;
					hasActiveFixedTweens = true;
					totActiveFixedTweens = num5 + 1;
					break;
				}
				}
			}
			else
			{
				t.updateType = updateType;
				t.isIndependentUpdate = isIndependentUpdate;
			}
		}

		internal static void AddActiveTweenToSequence(Tween t)
		{
			RemoveActiveTween(t);
		}

		internal static int DespawnAll()
		{
			int result = totActiveTweens;
			for (long num = 0L; num < _maxActiveLookupId + 1; num++)
			{
				Tween tween = _activeTweens[(nint)num];
				if (tween != null)
				{
					Despawn(tween, modifyActiveLists: false);
				}
			}
			ClearTweenArray(_activeTweens);
			Dictionary<Tween, TweenLink> tweenLinks = _TweenLinks;
			hasActiveTweens = false;
			hasActiveDefaultTweens = false;
			hasActiveLateTweens = false;
			hasActiveFixedTweens = false;
			hasActiveManualTweens = false;
			totActiveLateTweens = 0;
			totActiveFixedTweens = 0;
			totActiveManualTweens = 0;
			totActiveTweeners = 0;
			totActiveTweens = 0;
			totActiveDefaultTweens = 0;
			totActiveSequences = 0;
			_reorganizeFromId = -1;
			_maxActiveLookupId = -1;
			_requiresActiveReorganization = false;
			tweenLinks.Clear();
			bool flag = isUpdateLoop;
			_totTweenLinks = 0;
			if (flag)
			{
				_despawnAllCalledFromUpdateLoopCallback = true;
			}
			return result;
		}

		internal static void Despawn(Tween t, bool modifyActiveLists = true)
		{
			TweenCallback onKill = t.onKill;
			if (onKill != null)
			{
				bool flag = Tween.OnTweenCallback(onKill, t);
			}
			if (modifyActiveLists)
			{
				RemoveActiveTween(t);
			}
			bool isRecyclable = t.isRecyclable;
			TweenType tweenType = t.tweenType;
			if (isRecyclable)
			{
				switch (tweenType)
				{
				case TweenType.Sequence:
				{
					_PooledSequences.Push(t);
					totPooledSequences++;
					if (!(t is Sequence))
					{
						throw new InvalidCastException();
					}
					Sequence sequence = t as Sequence;
					int count = sequence.sequencedTweens.Count;
					if (count < 1)
					{
						break;
					}
					int num5 = 0;
					while (true)
					{
						Despawn(sequence.sequencedTweens[num5], modifyActiveLists: false);
						if (count == num5 + 1)
						{
							break;
						}
						num5++;
					}
					break;
				}
				case TweenType.Tweener:
					{
						if (_maxPooledTweenerId == -1)
						{
							int num = maxTweeners;
							_minPooledTweenerId = num + -1;
							_maxPooledTweenerId = num + -1;
						}
						int num2 = maxTweeners;
						if (_maxPooledTweenerId < num2 + -1)
						{
							int maxPooledTweenerId = _maxPooledTweenerId;
							Tween[] pooledTweeners = _pooledTweeners;
							if (((!pooledTweeners.GetType().GetElementType().IsInstanceOfType(t)) ? null : t) != null)
							{
								pooledTweeners[maxPooledTweenerId + 1] = t;
								int minPooledTweenerId = _minPooledTweenerId;
								int maxPooledTweenerId2 = _maxPooledTweenerId;
								_maxPooledTweenerId = maxPooledTweenerId2 + 1;
								if (minPooledTweenerId > maxPooledTweenerId2 + 1)
								{
									_minPooledTweenerId = _maxPooledTweenerId;
									totPooledTweeners++;
								}
								else
								{
									totPooledTweeners++;
								}
								break;
							}
						}
						else
						{
							int num3 = _maxPooledTweenerId;
							if ((uint)num3 >> 31 << 31 != 0)
							{
								totPooledTweeners++;
								break;
							}
							long num4 = (uint)num3;
							while (_pooledTweeners[(nint)num4] != null)
							{
								if (num3 <= 0)
								{
									goto IL_0482;
								}
								num4 = (uint)(num3 + -1);
								num3 += -1;
							}
							Tween[] pooledTweeners2 = _pooledTweeners;
							if (((!pooledTweeners2.GetType().GetElementType().IsInstanceOfType(t)) ? null : t) != null)
							{
								pooledTweeners2[(nint)num4] = t;
								if (num3 < _minPooledTweenerId)
								{
									_minPooledTweenerId = num3;
								}
								int minPooledTweenerId2 = _minPooledTweenerId;
								if (_maxPooledTweenerId >= minPooledTweenerId2)
								{
									totPooledTweeners++;
									break;
								}
								_maxPooledTweenerId = _minPooledTweenerId;
								totPooledTweeners++;
								break;
							}
						}
						throw new ArrayTypeMismatchException();
					}
					IL_0482:
					totPooledTweeners++;
					break;
				}
			}
			else
			{
				switch (tweenType)
				{
				case TweenType.Sequence:
				{
					totSequences += -1;
					if (!(t is Sequence))
					{
						throw new InvalidCastException();
					}
					Sequence sequence2 = t as Sequence;
					int count2 = sequence2.sequencedTweens.Count;
					if (count2 < 1)
					{
						break;
					}
					int num6 = 0;
					while (true)
					{
						Despawn(sequence2.sequencedTweens[num6], modifyActiveLists: false);
						if (count2 == num6 + 1)
						{
							break;
						}
						num6++;
					}
					break;
				}
				case TweenType.Tweener:
					totTweeners += -1;
					break;
				}
			}
			t.active = false;
			t.Reset();
		}

		internal static void PurgeAll(bool isApplicationQuitting)
		{
			if (!isApplicationQuitting)
			{
				for (long num = 0L; num < maxActive; num++)
				{
					Tween tween = _activeTweens[(nint)num];
					if (tween != null && tween.active)
					{
						TweenCallback onKill = tween.onKill;
						tween.active = false;
						if (onKill != null)
						{
							bool flag = Tween.OnTweenCallback(onKill, tween);
						}
					}
				}
			}
			ClearTweenArray(_activeTweens);
			hasActiveTweens = false;
			hasActiveDefaultTweens = false;
			hasActiveLateTweens = false;
			hasActiveFixedTweens = false;
			hasActiveManualTweens = false;
			totActiveLateTweens = 0;
			totActiveFixedTweens = 0;
			totActiveManualTweens = 0;
			totActiveTweeners = 0;
			totActiveTweens = 0;
			totActiveDefaultTweens = 0;
			totActiveSequences = 0;
			_reorganizeFromId = -1;
			_maxActiveLookupId = -1;
			_requiresActiveReorganization = false;
			PurgePools();
			ResetCapacities();
			totTweeners = 0;
			totSequences = 0;
		}

		internal static void PurgePools()
		{
			RuntimeHelpers.RunClassConstructor(typeof(TweenManager).TypeHandle);
			int num = totTweeners;
			int num2 = totSequences;
			int num3 = totPooledTweeners;
			int num4 = totPooledSequences;
			Tween[] pooledTweeners = _pooledTweeners;
			totTweeners = num - num3;
			totSequences = num2 - num4;
			ClearTweenArray(pooledTweeners);
			_PooledSequences.Clear();
			totPooledTweeners = 0;
			totPooledSequences = 0;
			_minPooledTweenerId = -1;
			_maxPooledTweenerId = -1;
		}

		internal static void AddTweenLink(Tween t, TweenLink tweenLink)
		{
			int totTweenLinks = _totTweenLinks;
			Dictionary<Tween, TweenLink> tweenLinks = _TweenLinks;
			_totTweenLinks = totTweenLinks + 1;
			if (tweenLinks.ContainsKey(t))
			{
				_TweenLinks[t] = tweenLink;
			}
			else
			{
				_TweenLinks.Add(t, tweenLink);
			}
			bool lastSeenActive = tweenLink.lastSeenActive;
			LinkBehaviour behaviour = tweenLink.behaviour;
			if (lastSeenActive)
			{
				if ((uint)(behaviour + -1) <= 3u)
				{
					Play(t);
				}
			}
			else if ((uint)behaviour <= 2u)
			{
				Pause(t);
			}
		}

		private static void RemoveTweenLink(Tween t)
		{
			if (_TweenLinks.ContainsKey(t))
			{
				bool flag = _TweenLinks.Remove(t);
				_totTweenLinks += -1;
			}
		}

		internal static void ResetCapacities()
		{
			SetCapacities(200, 50);
		}

		internal static void SetCapacities(int tweenersCapacity, int sequencesCapacity)
		{
			maxActive = ((tweenersCapacity <= sequencesCapacity) ? sequencesCapacity : tweenersCapacity) + sequencesCapacity;
			maxTweeners = ((tweenersCapacity <= sequencesCapacity) ? sequencesCapacity : tweenersCapacity);
			maxSequences = sequencesCapacity;
			Array.Resize(ref _activeTweens, ((tweenersCapacity <= sequencesCapacity) ? sequencesCapacity : tweenersCapacity) + sequencesCapacity);
			Array.Resize(ref _pooledTweeners, (tweenersCapacity <= sequencesCapacity) ? sequencesCapacity : tweenersCapacity);
			List<Tween> killList = _KillList;
			if (killList == null)
			{
				throw new NullReferenceException();
			}
			killList.Capacity = maxActive;
		}

		internal static void Update(UpdateType updateType, float deltaTime, float independentTime)
		{
			if (_requiresActiveReorganization)
			{
				ReorganizeActiveTweens();
			}
			int maxActiveLookupId = _maxActiveLookupId;
			isUpdateLoop = true;
			if ((uint)maxActiveLookupId <= 2147483646u)
			{
				long num = 0L;
				bool flag = false;
				while (true)
				{
					Tween tween = _activeTweens[(nint)num];
					if (tween != null && tween.updateType == updateType)
					{
						flag = Update(tween, deltaTime, independentTime, isSingleTweenManualUpdate: false) || flag;
					}
					if ((long)(uint)maxActiveLookupId + 1L == num + 1L)
					{
						break;
					}
					num++;
				}
				if (flag)
				{
					if (_despawnAllCalledFromUpdateLoopCallback)
					{
						_despawnAllCalledFromUpdateLoopCallback = false;
					}
					else
					{
						DespawnActiveTweens(_KillList);
					}
					_KillList.Clear();
				}
			}
			isUpdateLoop = false;
		}

		internal static bool Update(Tween t, float deltaTime, float independentTime, bool isSingleTweenManualUpdate)
		{
			if (_totTweenLinks >= 1)
			{
				EvaluateTweenLink(t);
			}
			float duration;
			float position;
			float num3;
			int num7;
			float toPosition;
			int num2;
			if (t.active)
			{
				if (t.isPlaying)
				{
					bool isIndependentUpdate = t.isIndependentUpdate;
					float timeScale = t.timeScale;
					t.creationLocked = true;
					if (timeScale * (isIndependentUpdate ? independentTime : deltaTime) < 1E-06f && timeScale * (isIndependentUpdate ? independentTime : deltaTime) > -1E-06f)
					{
						return false;
					}
					float num;
					if (t.delayComplete)
					{
						num = timeScale * (isIndependentUpdate ? independentTime : deltaTime);
					}
					else
					{
						float elapsedDelay = t.elapsedDelay;
						num = t.UpdateDelay(timeScale * (isIndependentUpdate ? independentTime : deltaTime) + elapsedDelay);
						if (num <= -1f)
						{
							MarkForKilling(t, isSingleTweenManualUpdate);
							return true;
						}
						if (num <= 0f)
						{
							return false;
						}
						if (t.playedOnce)
						{
							TweenCallback onPlay = t.onPlay;
							if (onPlay != null)
							{
								bool flag = Tween.OnTweenCallback(onPlay, t);
							}
						}
					}
					if (!t.startupDone && !t.Startup())
					{
						MarkForKilling(t, isSingleTweenManualUpdate);
						return true;
					}
					duration = t.duration;
					num2 = t.completedLoops;
					if (!(duration <= 0f))
					{
						bool isBackwards = t.isBackwards;
						position = t.position;
						if (isBackwards)
						{
							bool flag3;
							if (!(position - num < 0f))
							{
								bool flag2 = (uint)num2 >> 31 != 0;
								num3 = position - num;
								flag3 = flag2;
							}
							else if ((uint)num2 >> 31 << 31 == 0)
							{
								float num4 = position - num;
								while (true)
								{
									if (!(duration + num4 < 0f))
									{
										bool flag4 = (uint)(num2 + -1) >> 31 != 0;
										int num5 = num2 + -1;
										num3 = duration + num4;
										num2 = num5;
										flag3 = flag4;
										break;
									}
									if ((uint)num2 < 1u)
									{
										bool flag5 = (uint)(num2 + -1) >> 31 != 0;
										int num6 = num2 + -1;
										num3 = duration + num4;
										num2 = num6;
										flag3 = flag5;
										break;
									}
									num4 = duration + num4;
									num2 += -1;
								}
							}
							else
							{
								bool flag6 = (uint)num2 >> 31 != 0;
								num3 = position - num;
								flag3 = flag6;
							}
							if (!flag3)
							{
								if (position >= duration)
								{
									if (num2 == 0)
									{
										goto IL_0632;
									}
									num7 = ((position >= duration) ? (num2 + -1) : num2);
								}
								else
								{
									num7 = ((position >= duration) ? (num2 + -1) : num2);
								}
							}
							else
							{
								if (position >= duration)
								{
									goto IL_0632;
								}
								num7 = 0;
								num3 = 0f;
							}
						}
						else if (!(num + position >= duration))
						{
							num3 = num + position;
							num7 = ((position >= duration) ? (num2 + -1) : num2);
						}
						else
						{
							int loops = t.loops;
							num3 = num + position;
							while (true)
							{
								if (loops != -1 && num2 >= loops)
								{
									num7 = ((position >= duration) ? (num2 + -1) : num2);
									break;
								}
								if (num3 - duration >= duration)
								{
									num2++;
									num3 -= duration;
									continue;
								}
								num2++;
								num3 -= duration;
								num7 = ((position >= duration) ? (num2 + -1) : num2);
								break;
							}
						}
						goto IL_0831;
					}
					int loops2 = t.loops;
					num7 = ((loops2 == -1) ? (num2 + 1) : loops2);
					toPosition = 0f;
					goto IL_08cd;
				}
				return false;
			}
			MarkForKilling(t, isSingleTweenManualUpdate);
			return true;
			IL_08cd:
			if (!Tween.DoGoto(t, toPosition, num7, UpdateMode.Update))
			{
				return false;
			}
			MarkForKilling(t, isSingleTweenManualUpdate);
			return true;
			IL_0632:
			num2 = 1;
			num3 = 0f;
			num7 = ((position >= duration) ? (num2 + -1) : num2);
			IL_0831:
			int loops3 = t.loops;
			toPosition = ((num7 >= loops3 && loops3 != -1) ? duration : num3);
			goto IL_08cd;
		}

		internal static int FilteredOperation(OperationType operationType, FilterType filterType, object id, bool optionalBool, float optionalFloat, object optionalObj = null, object[] optionalArray = null)
		{
			int num = optionalArray?.Length ?? 0;
			bool flag;
			string text;
			bool flag2;
			int num2;
			if ((uint)(filterType + -3) < 4294967294u)
			{
				flag = false;
				text = null;
				flag2 = false;
				num2 = 0;
			}
			else if (id == null)
			{
				flag = false;
				text = null;
				flag2 = false;
				num2 = 0;
			}
			else if (!(id is string))
			{
				if (!(id is int))
				{
					flag = false;
					text = null;
					flag2 = false;
					num2 = 0;
				}
				else
				{
					num2 = (int)id;
					flag = false;
					text = null;
					flag2 = true;
				}
			}
			else
			{
				text = id as string;
				flag = true;
				flag2 = false;
				num2 = 0;
			}
			int maxActiveLookupId = _maxActiveLookupId;
			int num4;
			if ((uint)maxActiveLookupId >> 31 << 31 == 0)
			{
				long num3 = (uint)maxActiveLookupId;
				bool flag3 = false;
				num4 = 0;
				while (true)
				{
					Tween tween = _activeTweens[(nint)num3];
					bool flag4;
					object target;
					if (tween != null && tween.active)
					{
						if (filterType <= FilterType.TargetOrId)
						{
							if (filterType == FilterType.All)
							{
								goto IL_0a65;
							}
							if (filterType == FilterType.TargetOrId)
							{
								if (flag)
								{
									string stringId = tween.stringId;
									if (stringId == null)
									{
										flag = true;
										goto IL_0f6a;
									}
									flag4 = stringId == text;
									goto IL_084a;
								}
								if (!flag2)
								{
									object id2 = tween.id;
									if (id2 != null)
									{
										if (id.Equals(id2))
										{
											flag = false;
											flag2 = false;
											goto IL_0a65;
										}
										target = tween.target;
										if (target != null)
										{
											goto IL_0430;
										}
									}
									else
									{
										target = tween.target;
										if (target != null)
										{
											goto IL_0430;
										}
									}
									flag = false;
									flag2 = false;
									goto IL_0f6a;
								}
								if (tween.intId == num2)
								{
									flag = false;
									flag2 = true;
									goto IL_0a65;
								}
								flag = false;
								flag2 = true;
							}
						}
						else if (filterType != FilterType.TargetAndId)
						{
							if (filterType == FilterType.AllExceptTargetsOrIds)
							{
								if (num < 1)
								{
									goto IL_0a65;
								}
								long num5 = 0L;
								while (true)
								{
									object obj = optionalArray[(nint)num5];
									if (obj == null)
									{
										goto IL_05a2;
									}
									if (!(obj is string))
									{
										if (!(obj is int))
										{
											goto IL_05a2;
										}
										num2 = (int)obj;
										if (!flag)
										{
											flag = false;
											goto IL_0623;
										}
										flag2 = true;
									}
									else
									{
										text = obj as string;
									}
									goto IL_05c6;
									IL_073f:
									if ((uint)num == num5 + 1L)
									{
										goto IL_0a65;
									}
									num5++;
									continue;
									IL_05c6:
									if (!(tween.stringId == text))
									{
										flag = true;
									}
									else
									{
										flag = true;
										break;
									}
									IL_060b:
									if (!flag2)
									{
										flag2 = false;
										goto IL_0675;
									}
									IL_0623:
									if (tween.intId != num2)
									{
										flag2 = true;
									}
									else
									{
										flag2 = true;
										break;
									}
									IL_0675:
									object id3 = tween.id;
									object target2;
									if (id3 != null)
									{
										if (obj.Equals(id3))
										{
											break;
										}
										target2 = tween.target;
										if (target2 != null)
										{
											goto IL_0719;
										}
									}
									else
									{
										target2 = tween.target;
										if (target2 != null)
										{
											goto IL_0719;
										}
									}
									goto IL_073f;
									IL_0719:
									if (!obj.Equals(target2))
									{
										goto IL_073f;
									}
									break;
									IL_05a2:
									if (flag)
									{
										goto IL_05c6;
									}
									flag = false;
									goto IL_060b;
								}
							}
						}
						else if (flag)
						{
							if (tween.target == null)
							{
								flag = true;
								goto IL_0f6a;
							}
							bool flag5 = tween.stringId == text;
							if (optionalObj == null)
							{
								flag = true;
							}
							else
							{
								if (flag5)
								{
									flag4 = optionalObj.Equals(tween.target);
									goto IL_084a;
								}
								flag = true;
							}
						}
						else
						{
							if (!flag2)
							{
								object id4 = tween.id;
								if (id4 != null)
								{
									if (optionalObj == null || tween.target == null)
									{
										flag = false;
										flag2 = false;
										goto IL_0f6a;
									}
									if (id.Equals(id4))
									{
										if (optionalObj.Equals(tween.target))
										{
											flag = false;
											flag2 = false;
											goto IL_0a65;
										}
										flag = false;
										flag2 = false;
										goto IL_0f6a;
									}
								}
								flag = false;
								flag2 = false;
								goto IL_0f6a;
							}
							object target3 = tween.target;
							if (target3 != null)
							{
								if (optionalObj == null)
								{
									flag = false;
									flag2 = true;
								}
								else if (tween.intId != num2)
								{
									flag = false;
									flag2 = true;
								}
								else
								{
									if (optionalObj.Equals(target3))
									{
										flag = false;
										flag2 = true;
										goto IL_0a65;
									}
									flag = false;
									flag2 = true;
								}
							}
							else
							{
								flag = false;
								flag2 = true;
							}
						}
					}
					goto IL_0f6a;
					IL_0430:
					if (id.Equals(target))
					{
						flag = false;
						flag2 = false;
					}
					else
					{
						flag = false;
						flag2 = false;
						goto IL_0f6a;
					}
					IL_0a65:
					if ((uint)operationType <= 12u)
					{
						bool flag6;
						switch (operationType)
						{
						case OperationType.IsTweening:
							if ((tween.isComplete && tween.autoKill) || (optionalBool && !tween.isPlaying))
							{
								break;
							}
							goto IL_0d0a;
						case OperationType.TogglePause:
							flag6 = TogglePause(tween);
							goto IL_0c5d;
						case OperationType.Restart:
						{
							bool flag8 = Restart(tween, optionalBool, optionalFloat);
							goto IL_0d0a;
						}
						case OperationType.SmoothRewind:
							flag6 = SmoothRewind(tween);
							goto IL_0c5d;
						case OperationType.Rewind:
							flag6 = Rewind(tween, optionalBool);
							goto IL_0c5d;
						case OperationType.PlayBackwards:
							flag6 = PlayBackwards(tween);
							goto IL_0c5d;
						case OperationType.PlayForward:
							flag6 = PlayForward(tween);
							goto IL_0c5d;
						case OperationType.Play:
							flag6 = Play(tween);
							goto IL_0c5d;
						case OperationType.Pause:
							flag6 = Pause(tween);
							goto IL_0c5d;
						case OperationType.Goto:
						{
							if (!tween.startupDone)
							{
								ForceInit(tween);
							}
							bool flag7 = Goto(tween, optionalFloat, optionalBool);
							goto IL_0d0a;
						}
						case OperationType.Flip:
							RuntimeHelpers.RunClassConstructor(typeof(TweenManager).TypeHandle);
							tween.isBackwards = (byte)(sbyte)((tween.isBackwards ? 1u : 0u) ^ 1u) != 0;
							goto IL_0d0a;
						case OperationType.Despawn:
							tween.active = false;
							if (isUpdateLoop)
							{
								num4++;
								break;
							}
							Despawn(tween, modifyActiveLists: false);
							num4++;
							goto IL_0eee;
						default:
							{
								bool startupDone = tween.startupDone;
								bool autoKill = tween.autoKill;
								if (!startupDone)
								{
									ForceInit(tween);
								}
								if (!Complete(tween, modifyActiveLists: false, (UpdateMode)(((!(optionalFloat > 0f)) ? 1 : 0) & 1)))
								{
									break;
								}
								if (!autoKill)
								{
									num4 = ((!optionalBool || autoKill) ? 1 : 0) + num4;
									break;
								}
								if (isUpdateLoop)
								{
									tween.active = false;
									num4 = ((!optionalBool || autoKill) ? 1 : 0) + num4;
									break;
								}
								num4 = ((!optionalBool || autoKill) ? 1 : 0) + num4;
								goto IL_0eee;
							}
							IL_0eee:
							_KillList.Add(tween);
							flag3 = true;
							break;
							IL_0d0a:
							num4++;
							break;
							IL_0c5d:
							num4 += (flag6 ? 1 : 0);
							break;
						}
					}
					IL_0f6a:
					if (num3 <= 0L)
					{
						break;
					}
					num3 += -1L;
					continue;
					IL_084a:
					if (flag4)
					{
						flag = true;
						goto IL_0a65;
					}
					flag = true;
					goto IL_0f6a;
				}
				if (flag3)
				{
					int num6 = _KillList.Count;
					if (num6 + -1 >= 0)
					{
						while (true)
						{
							Tween tween2 = _KillList[num6 + -1];
							if (tween2.activeId != -1)
							{
								RemoveActiveTween(tween2);
							}
							if (num6 + -1 <= 0)
							{
								break;
							}
							num6 += -1;
						}
					}
					_KillList.Clear();
				}
			}
			else
			{
				num4 = 0;
			}
			return num4;
		}

		internal static bool Complete(Tween t, bool modifyActiveLists = true, UpdateMode updateMode = UpdateMode.Goto)
		{
			int loops = t.loops;
			if (loops != -1)
			{
				if (t.isComplete)
				{
					return false;
				}
				bool flag = Tween.DoGoto(t, t.duration, loops, updateMode);
				bool autoKill = t.autoKill;
				t.isPlaying = false;
				if (autoKill)
				{
					if (!t.active)
					{
						return true;
					}
					if (isUpdateLoop)
					{
						t.active = false;
						return true;
					}
					Despawn(t, modifyActiveLists);
					return true;
				}
				return true;
			}
			return false;
		}

		internal static void ForceInit(Tween t, bool isSequenced = false)
		{
			if (!t.startupDone && !t.Startup() && !isSequenced)
			{
				if (isUpdateLoop)
				{
					t.active = false;
				}
				else
				{
					RemoveActiveTween(t);
				}
			}
		}

		internal static bool Goto(Tween t, float to, bool andPlay = false, UpdateMode updateMode = UpdateMode.Goto)
		{
			float num = t.duration;
			bool isPlaying = t.isPlaying;
			float delay = t.delay;
			t.isPlaying = andPlay;
			t.delayComplete = true;
			t.elapsedDelay = delay;
			int num2;
			if (num <= 0f)
			{
				num2 = 1;
			}
			else
			{
				float duration = t.duration;
				int num3;
				if ((float)Math.Floor(to / num) == float.PositiveInfinity)
				{
					num3 = int.MinValue;
				}
				else
				{
					float num4 = (float)Math.Floor(to / num);
					num3 = ((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? int.MaxValue : ((num4 > -2.1474836E+09f) ? ((int)num4) : int.MinValue)) : 0);
				}
				num = duration;
				num2 = num3;
			}
			int num5 = t.loops;
			if (num5 == -1 || num2 < num5)
			{
				float num6 = NativeImports.fmodf(to, num);
				if (!(num6 >= num))
				{
					num = num6;
					num5 = num2;
				}
				else
				{
					num = 0f;
					num5 = num2;
				}
			}
			bool flag = Tween.DoGoto(t, num, num5, updateMode);
			if (isPlaying)
			{
				if (andPlay)
				{
					return flag;
				}
				if (flag)
				{
					return flag;
				}
				TweenCallback onPause = t.onPause;
				if (onPause == null)
				{
					return flag;
				}
				bool flag2 = Tween.OnTweenCallback(onPause, t);
			}
			return flag;
		}

		internal static bool Pause(Tween t)
		{
			bool isPlaying = t.isPlaying;
			if (isPlaying)
			{
				TweenCallback onPause = t.onPause;
				t.isPlaying = false;
				if (onPause == null)
				{
					return isPlaying;
				}
				bool flag = Tween.OnTweenCallback(onPause, t);
			}
			return isPlaying;
		}

		internal static bool Play(Tween t)
		{
			if (!t.isPlaying)
			{
				if (t.isBackwards)
				{
					if (t.completedLoops <= 0 && !(t.position > 0f))
					{
						return false;
					}
				}
				else if (t.isComplete)
				{
					return false;
				}
				bool playedOnce = t.playedOnce;
				t.isPlaying = true;
				if (!playedOnce)
				{
					return true;
				}
				if (!t.delayComplete)
				{
					return true;
				}
				TweenCallback onPlay = t.onPlay;
				if (onPlay != null)
				{
					bool flag = Tween.OnTweenCallback(onPlay, t);
				}
				return true;
			}
			return false;
		}

		internal static bool PlayBackwards(Tween t)
		{
			if (t.completedLoops == 0 && t.position <= 0f)
			{
				ManageOnRewindCallbackWhenAlreadyRewinded(t, isPlayBackwardsOrSmoothRewind: true);
				t.isBackwards = true;
				t.isPlaying = false;
				return false;
			}
			if (t.isBackwards)
			{
				return Play(t);
			}
			t.isBackwards = true;
			bool flag = Play(t);
			return true;
		}

		internal static bool PlayForward(Tween t)
		{
			if (t.isComplete)
			{
				t.isBackwards = false;
				t.isPlaying = false;
				return false;
			}
			if (t.isBackwards)
			{
				t.isBackwards = false;
				bool flag = Play(t);
				return true;
			}
			return Play(t);
		}

		internal static bool Restart(Tween t, bool includeDelay = true, float changeDelayTo = -1f)
		{
			bool isPlaying = t.isPlaying;
			t.isBackwards = false;
			if (changeDelayTo >= 0f && t.tweenType == TweenType.Tweener)
			{
				t.delay = changeDelayTo;
			}
			bool flag = Rewind(t, includeDelay);
			t.isPlaying = true;
			if (!isPlaying)
			{
				if (!t.playedOnce)
				{
					return true;
				}
				if (!t.delayComplete)
				{
					return true;
				}
				TweenCallback onPlay = t.onPlay;
				if (onPlay == null)
				{
					return true;
				}
				bool flag2 = Tween.OnTweenCallback(onPlay, t);
			}
			return true;
		}

		internal static bool Rewind(Tween t, bool includeDelay = true)
		{
			float delay = t.delay;
			bool isPlaying = t.isPlaying;
			t.isPlaying = false;
			byte result;
			if (!(delay > 0f))
			{
				result = 0;
			}
			else
			{
				float elapsedDelay = t.elapsedDelay;
				t.delayComplete = !includeDelay;
				t.elapsedDelay = ((!includeDelay) ? delay : 0f);
				result = (byte)(((!includeDelay) ? (((elapsedDelay < delay) ? 1 : 0) & 1) : (((elapsedDelay > 0f) ? 1 : 0) & 1)) & 0xFF);
			}
			if (!(t.position > 0f) && t.completedLoops <= 0 && t.startupDone)
			{
				ManageOnRewindCallbackWhenAlreadyRewinded(t, isPlayBackwardsOrSmoothRewind: false);
			}
			else
			{
				bool flag = Tween.DoGoto(t, 0f, 0, UpdateMode.Goto);
				if (!isPlaying)
				{
					result = 1;
				}
				else if (flag)
				{
					result = 1;
				}
				else
				{
					TweenCallback onPause = t.onPause;
					if (onPause != null)
					{
						bool flag2 = Tween.OnTweenCallback(onPause, t);
					}
					result = 1;
				}
			}
			return result != 0;
		}

		internal static bool SmoothRewind(Tween t)
		{
			float delay = t.delay;
			bool result;
			if (delay > 0f)
			{
				float elapsedDelay = t.elapsedDelay;
				t.elapsedDelay = delay;
				t.delayComplete = true;
				result = elapsedDelay < delay;
			}
			else
			{
				result = false;
			}
			if (!(t.position > 0f) && t.completedLoops <= 0 && t.startupDone)
			{
				t.isPlaying = false;
				ManageOnRewindCallbackWhenAlreadyRewinded(t, isPlayBackwardsOrSmoothRewind: true);
			}
			else
			{
				if (t.loopType != LoopType.Incremental)
				{
					t.Goto(t.ElapsedDirectionalPercentage() * t.duration);
				}
				t.PlayBackwards();
				result = true;
			}
			return result;
		}

		internal static bool TogglePause(Tween t)
		{
			if (t.isPlaying)
			{
				return Pause(t);
			}
			return Play(t);
		}

		private static void MarkForKilling(Tween t, bool isSingleTweenManualUpdate = false)
		{
			if (isSingleTweenManualUpdate)
			{
				if (isUpdateLoop)
				{
					t.active = false;
					_KillList.Add(t);
				}
				else
				{
					Despawn(t);
				}
			}
			else
			{
				t.active = false;
				_KillList.Add(t);
			}
		}

		private static void EvaluateTweenLink(Tween t)
		{
			if (!_TweenLinks.TryGetValue(t, out var value))
			{
				return;
			}
			bool activeInHierarchy;
			bool lastSeenActive;
			if (!(value.target == null))
			{
				activeInHierarchy = value.target.activeInHierarchy;
				lastSeenActive = value.lastSeenActive;
				LinkBehaviour behaviour = value.behaviour;
				value.lastSeenActive = activeInHierarchy;
				if (behaviour <= LinkBehaviour.RestartOnEnable)
				{
					if (behaviour > LinkBehaviour.PauseOnDisablePlayOnEnable)
					{
						if (behaviour != LinkBehaviour.PauseOnDisableRestartOnEnable)
						{
							if (behaviour == LinkBehaviour.PlayOnEnable)
							{
								goto IL_0236;
							}
							if (behaviour != LinkBehaviour.RestartOnEnable)
							{
								return;
							}
						}
						else if (lastSeenActive && !activeInHierarchy)
						{
							goto IL_02e3;
						}
						if (activeInHierarchy & !lastSeenActive)
						{
							bool flag = Restart(t);
						}
						return;
					}
					if (behaviour != LinkBehaviour.PauseOnDisable)
					{
						if (behaviour != LinkBehaviour.PauseOnDisablePlayOnEnable)
						{
							return;
						}
						if (!lastSeenActive || activeInHierarchy)
						{
							goto IL_0236;
						}
					}
					else if (!lastSeenActive || activeInHierarchy || !t.isPlaying)
					{
						return;
					}
					goto IL_02e3;
				}
				switch (behaviour)
				{
				case LinkBehaviour.RewindAndKillOnDisable:
					if (!activeInHierarchy)
					{
						t.Rewind(includeDelay: false);
						t.active = false;
					}
					break;
				case LinkBehaviour.RewindOnDisable:
					if (lastSeenActive && !activeInHierarchy)
					{
						t.Rewind(includeDelay: false);
					}
					break;
				case LinkBehaviour.CompleteAndKillOnDisable:
					if (!activeInHierarchy)
					{
						if (t.isComplete)
						{
							t.active = false;
							break;
						}
						t.Complete();
						t.active = false;
					}
					break;
				case LinkBehaviour.CompleteOnDisable:
					if (lastSeenActive && !activeInHierarchy && !t.isComplete)
					{
						t.Complete();
					}
					break;
				case LinkBehaviour.KillOnDisable:
					if (!activeInHierarchy)
					{
						t.active = false;
					}
					break;
				}
				return;
			}
			t.active = false;
			return;
			IL_0236:
			if (activeInHierarchy & !lastSeenActive)
			{
				bool flag2 = Play(t);
			}
			return;
			IL_02e3:
			bool flag3 = Pause(t);
		}

		private static void AddActiveTween(Tween t)
		{
			if (_requiresActiveReorganization)
			{
				ReorganizeActiveTweens();
			}
			if ((uint)totActiveTweens >> 31 << 31 != 0)
			{
				Debugger.LogAddActiveTweenError("totActiveTweens < 0", t);
				totActiveTweens = 0;
			}
			t.active = true;
			UpdateType defaultUpdateType = DOTween.defaultUpdateType;
			bool defaultTimeScaleIndependent = DOTween.defaultTimeScaleIndependent;
			t.updateType = defaultUpdateType;
			t.isIndependentUpdate = defaultTimeScaleIndependent;
			int num = totActiveTweens;
			Tween[] activeTweens = _activeTweens;
			_maxActiveLookupId = num;
			t.activeId = num;
			if (((!activeTweens.GetType().GetElementType().IsInstanceOfType(t)) ? null : t) != null)
			{
				activeTweens[num] = t;
				switch (t.updateType)
				{
				case UpdateType.Normal:
				{
					int num5 = totActiveDefaultTweens;
					hasActiveDefaultTweens = true;
					totActiveDefaultTweens = num5 + 1;
					break;
				}
				default:
				{
					int num4 = totActiveManualTweens;
					hasActiveManualTweens = true;
					totActiveManualTweens = num4 + 1;
					break;
				}
				case UpdateType.Late:
				{
					int num3 = totActiveLateTweens;
					hasActiveLateTweens = true;
					totActiveLateTweens = num3 + 1;
					break;
				}
				case UpdateType.Fixed:
				{
					int num2 = totActiveFixedTweens;
					hasActiveFixedTweens = true;
					totActiveFixedTweens = num2 + 1;
					break;
				}
				}
				RuntimeHelpers.RunClassConstructor(typeof(TweenManager).TypeHandle);
				TweenType tweenType = t.tweenType;
				totActiveTweens++;
				if (tweenType != TweenType.Tweener)
				{
					totActiveSequences++;
				}
				else
				{
					totActiveTweeners++;
				}
				hasActiveTweens = true;
				return;
			}
			throw new ArrayTypeMismatchException();
		}

		private static void ReorganizeActiveTweens()
		{
			if (totActiveTweens > 0)
			{
				int reorganizeFromId = _reorganizeFromId;
				if (reorganizeFromId == _maxActiveLookupId)
				{
					_maxActiveLookupId = reorganizeFromId + -1;
				}
				else
				{
					int maxActiveLookupId = _maxActiveLookupId;
					int reorganizeFromId2 = _reorganizeFromId;
					_maxActiveLookupId = reorganizeFromId2 + -1;
					if (reorganizeFromId2 + 1 < maxActiveLookupId + 1)
					{
						int num = 0;
						long num2 = 0L;
						int num3 = 1;
						while (true)
						{
							Tween[] activeTweens = _activeTweens;
							if ((uint)(reorganizeFromId2 + num + 1) >= (uint)activeTweens.Length)
							{
								throw new IndexOutOfRangeException();
							}
							Tween tween = activeTweens[(nint)(reorganizeFromId2 + 1 + (num2 & 0x1FFFFFFFFFFFFFFFL))];
							if (tween != null)
							{
								int num4 = (tween.activeId = (_maxActiveLookupId = reorganizeFromId2 + num + (0 - num3) + 1));
								object obj = tween;
								if (((!activeTweens.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
								{
									throw new ArrayTypeMismatchException();
								}
								activeTweens[num4] = tween;
								Tween[] activeTweens2 = _activeTweens;
								if ((uint)(reorganizeFromId2 + num + 1) >= (uint)activeTweens2.Length)
								{
									throw new IndexOutOfRangeException();
								}
								activeTweens2[(nint)(reorganizeFromId2 + 1 + (num2 & 0x1FFFFFFFFFFFFFFFL))] = null;
							}
							else
							{
								num3++;
							}
							if (0 - maxActiveLookupId + reorganizeFromId2 + (num + 1) == 0)
							{
								break;
							}
							num++;
							num2++;
						}
					}
				}
			}
			else
			{
				_maxActiveLookupId = -1;
			}
			_requiresActiveReorganization = false;
			_reorganizeFromId = -1;
		}

		private static void DespawnActiveTweens(List<Tween> tweens)
		{
			int num = tweens.Count;
			if (num + -1 < 0)
			{
				return;
			}
			while (true)
			{
				Despawn(tweens[num + -1]);
				if (num + -1 <= 0)
				{
					break;
				}
				num += -1;
			}
		}

		private static void RemoveActiveTween(Tween t)
		{
			int activeId = t.activeId;
			if (_totTweenLinks >= 1)
			{
				RemoveTweenLink(t);
			}
			t.activeId = -1;
			int reorganizeFromId = _reorganizeFromId;
			_requiresActiveReorganization = true;
			if (reorganizeFromId != -1)
			{
				if (_reorganizeFromId > activeId)
				{
					_reorganizeFromId = activeId;
				}
			}
			else
			{
				_reorganizeFromId = activeId;
			}
			_activeTweens[activeId] = null;
			switch (t.updateType)
			{
			case UpdateType.Normal:
				if (totActiveDefaultTweens >= 1)
				{
					int num3 = totActiveDefaultTweens;
					totActiveDefaultTweens = num3 + -1;
					hasActiveDefaultTweens = num3 + -1 > 0;
				}
				else
				{
					Debugger.LogRemoveActiveTweenError("totActiveDefaultTweens < 0", t);
				}
				break;
			default:
				if (totActiveManualTweens >= 1)
				{
					int num2 = totActiveManualTweens;
					totActiveManualTweens = num2 + -1;
					hasActiveManualTweens = num2 + -1 > 0;
				}
				else
				{
					Debugger.LogRemoveActiveTweenError("totActiveManualTweens < 0", t);
				}
				break;
			case UpdateType.Late:
				if (totActiveLateTweens >= 1)
				{
					int num4 = totActiveLateTweens;
					totActiveLateTweens = num4 + -1;
					hasActiveLateTweens = num4 + -1 > 0;
				}
				else
				{
					Debugger.LogRemoveActiveTweenError("totActiveLateTweens < 0", t);
				}
				break;
			case UpdateType.Fixed:
				if (totActiveFixedTweens >= 1)
				{
					int num = totActiveFixedTweens;
					totActiveFixedTweens = num + -1;
					hasActiveFixedTweens = num + -1 > 0;
				}
				else
				{
					Debugger.LogRemoveActiveTweenError("totActiveFixedTweens < 0", t);
				}
				break;
			}
			RuntimeHelpers.RunClassConstructor(typeof(TweenManager).TypeHandle);
			TweenType tweenType = t.tweenType;
			int num5 = totActiveTweens;
			totActiveTweens = num5 + -1;
			hasActiveTweens = num5 + -1 > 0;
			if (tweenType != TweenType.Tweener)
			{
				totActiveSequences += -1;
			}
			else
			{
				totActiveTweeners += -1;
			}
			if ((uint)totActiveTweens >> 31 << 31 != 0)
			{
				totActiveTweens = 0;
				Debugger.LogRemoveActiveTweenError("totActiveTweens < 0", t);
			}
			if ((uint)totActiveTweeners >> 31 << 31 != 0)
			{
				totActiveTweeners = 0;
				Debugger.LogRemoveActiveTweenError("totActiveTweeners < 0", t);
			}
			if ((uint)totActiveSequences >> 31 << 31 != 0)
			{
				totActiveSequences = 0;
				Debugger.LogRemoveActiveTweenError("totActiveSequences < 0", t);
			}
		}

		private static void ClearTweenArray(Tween[] tweens)
		{
			int num = tweens.Length;
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			while (true)
			{
				tweens[(nint)num2] = null;
				if ((uint)num == num2 + 1L)
				{
					break;
				}
				num2++;
			}
		}

		private static void IncreaseCapacities(CapacityIncreaseMode increaseMode)
		{
			RuntimeHelpers.RunClassConstructor(typeof(TweenManager).TypeHandle);
			int num = maxTweeners;
			int num2 = maxSequences;
			int num8;
			if (increaseMode != CapacityIncreaseMode.SequencesOnly)
			{
				int newSize;
				if (increaseMode == CapacityIncreaseMode.TweenersOnly)
				{
					float num3 = (float)num * 1.5f;
					float num4 = num3;
					int num6;
					if (((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? int.MaxValue : ((num4 > -2.1474836E+09f) ? ((int)num4) : int.MinValue)) : 0) > 200)
					{
						float num5 = num3;
						num6 = ((num5 == num5) ? ((!(num5 < 2.1474836E+09f)) ? int.MaxValue : ((num5 > -2.1474836E+09f) ? ((int)num5) : int.MinValue)) : 0);
					}
					else
					{
						num6 = 200;
					}
					int num7 = num6;
					num7 ^= (num7 ^ 0xC8) & ((num3 == float.PositiveInfinity) ? (-1) : 0);
					newSize = (maxTweeners += num7);
					num8 = num7;
				}
				else
				{
					float num9 = (float)num2 * 1.5f;
					float num10 = num9;
					int num12;
					if (((num10 == num10) ? ((!(num10 < 2.1474836E+09f)) ? int.MaxValue : ((num10 > -2.1474836E+09f) ? ((int)num10) : int.MinValue)) : 0) > 50)
					{
						float num11 = num9;
						num12 = ((num11 == num11) ? ((!(num11 < 2.1474836E+09f)) ? int.MaxValue : ((num11 > -2.1474836E+09f) ? ((int)num11) : int.MinValue)) : 0);
					}
					else
					{
						num12 = 50;
					}
					int num13 = num12;
					num13 ^= (num13 ^ 0x32) & ((num9 == float.PositiveInfinity) ? (-1) : 0);
					float num14 = (float)num * 1.5f;
					float num15 = num14;
					int num17;
					if (((num15 == num15) ? ((!(num15 < 2.1474836E+09f)) ? int.MaxValue : ((num15 > -2.1474836E+09f) ? ((int)num15) : int.MinValue)) : 0) > 200)
					{
						float num16 = num14;
						num17 = ((num16 == num16) ? ((!(num16 < 2.1474836E+09f)) ? int.MaxValue : ((num16 > -2.1474836E+09f) ? ((int)num16) : int.MinValue)) : 0);
					}
					else
					{
						num17 = 200;
					}
					int num18 = num17;
					num18 ^= (num18 ^ 0xC8) & ((num14 == float.PositiveInfinity) ? (-1) : 0);
					RuntimeHelpers.RunClassConstructor(typeof(TweenManager).TypeHandle);
					int num19 = maxTweeners + num18;
					int num20 = maxSequences;
					maxTweeners = num19;
					maxSequences = num20 + num13;
					newSize = num19;
					num8 = num13 + num18;
				}
				Array.Resize(ref _pooledTweeners, newSize);
			}
			else
			{
				float num21 = (float)num2 * 1.5f;
				float num22 = num21;
				int num24;
				if (((num22 == num22) ? ((!(num22 < 2.1474836E+09f)) ? int.MaxValue : ((num22 > -2.1474836E+09f) ? ((int)num22) : int.MinValue)) : 0) > 50)
				{
					float num23 = num21;
					num24 = ((num23 == num23) ? ((!(num23 < 2.1474836E+09f)) ? int.MaxValue : ((num23 > -2.1474836E+09f) ? ((int)num23) : int.MinValue)) : 0);
				}
				else
				{
					num24 = 50;
				}
				int num25 = num24;
				num25 ^= (num25 ^ 0x32) & ((num21 == float.PositiveInfinity) ? (-1) : 0);
				maxSequences = num2 + num25;
				num8 = num25;
			}
			int num26 = maxTweeners;
			int num27 = maxSequences;
			maxActive = num27 + num26;
			Array.Resize(ref _activeTweens, num27 + num26);
			if (num8 >= 1)
			{
				List<Tween> killList = _KillList;
				killList.Capacity += num8;
			}
		}

		private static void ManageOnRewindCallbackWhenAlreadyRewinded(Tween t, bool isPlayBackwardsOrSmoothRewind)
		{
			if (t.onRewind == null)
			{
				return;
			}
			if (isPlayBackwardsOrSmoothRewind)
			{
				if (DOTween.rewindCallbackMode != RewindCallbackMode.FireAlways)
				{
					return;
				}
			}
			else if (DOTween.rewindCallbackMode == RewindCallbackMode.FireIfPositionChanged)
			{
				return;
			}
			t.onRewind();
		}
	}
}
