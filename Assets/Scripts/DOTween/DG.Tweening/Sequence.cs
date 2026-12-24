using System;
using System.Collections.Generic;
using DG.Tweening.Core;
using DG.Tweening.Core.Easing;
using DG.Tweening.Core.Enums;

namespace DG.Tweening
{
	public sealed class Sequence : Tween
	{
		internal readonly List<Tween> sequencedTweens = new List<Tween>();

		private readonly List<ABSSequentiable> _sequencedObjs = new List<ABSSequentiable>();

		internal float lastTweenInsertTime;

		internal Sequence()
		{
			tweenType = TweenType.Sequence;
			Reset();
		}

		internal static Sequence DoInsert(Sequence inSequence, Tween t, float atPosition)
		{
			TweenManager.AddActiveTweenToSequence(t);
			if (inSequence == null)
			{
				throw new NullReferenceException();
			}
			float num = t.delay;
			t.sequenceParent = inSequence;
			t.creationLocked = true;
			t.isSequenced = true;
			inSequence.lastTweenInsertTime = num + atPosition;
			int num2 = t.loops;
			if (num2 == -1)
			{
				t.loops = int.MaxValue;
				Debugger.LogWarning("Infinite loops aren't allowed inside a Sequence (only on the Sequence itself) and will be changed to int.MaxValue", t);
				num2 = t.loops;
			}
			float num3 = t.duration;
			bool flag = t.isSpeedBased;
			t.autoKill = false;
			t.elapsedDelay = 0f;
			t.delay = 0f;
			t.delayComplete = true;
			if (flag)
			{
				t.isSpeedBased = false;
				Debugger.LogWarning("SpeedBased tweens are not allowed inside a Sequence: interpreting speed as duration", t);
			}
			float num4 = inSequence.duration;
			t.sequencedPosition = num + atPosition;
			t.sequencedEndPosition = num + atPosition + num3 * (float)num2;
			if (num + atPosition + num3 * (float)num2 > num4)
			{
				inSequence.duration = num + atPosition + num3 * (float)num2;
			}
			inSequence._sequencedObjs.Add(t);
			inSequence.sequencedTweens.Add(t);
			return inSequence;
		}

		internal static Sequence DoPrependInterval(Sequence inSequence, float interval)
		{
			float num = inSequence.duration;
			List<ABSSequentiable> sequencedObjs = inSequence._sequencedObjs;
			inSequence.lastTweenInsertTime = 0f;
			inSequence.duration = num + interval;
			int count = sequencedObjs.Count;
			if (count >= 1)
			{
				int num2 = 0;
				while (true)
				{
					ABSSequentiable aBSSequentiable = inSequence._sequencedObjs[num2];
					float num3 = aBSSequentiable.sequencedPosition;
					float num4 = aBSSequentiable.sequencedEndPosition;
					aBSSequentiable.sequencedPosition = num3 + interval;
					aBSSequentiable.sequencedEndPosition = num4 + interval;
					if (count == num2 + 1)
					{
						break;
					}
					num2++;
				}
				return inSequence;
			}
			return inSequence;
		}

		internal static Sequence DoInsertCallback(Sequence inSequence, TweenCallback callback, float atPosition)
		{
			inSequence.lastTweenInsertTime = atPosition;
			SequenceCallback sequenceCallback = new SequenceCallback(atPosition, callback);
			List<ABSSequentiable> sequencedObjs = inSequence._sequencedObjs;
			sequenceCallback.sequencedPosition = atPosition;
			sequenceCallback.sequencedEndPosition = atPosition;
			sequencedObjs.Add(sequenceCallback);
			if (inSequence.duration < atPosition)
			{
				inSequence.duration = atPosition;
			}
			return inSequence;
		}

		internal override float UpdateDelay(float elapsed)
		{
			float num = delay;
			float result;
			if (num < elapsed)
			{
				delayComplete = true;
				result = elapsed - num;
			}
			else
			{
				num = elapsed;
				result = 0f;
			}
			elapsedDelay = num;
			return result;
		}

		internal override void Reset()
		{
			base.Reset();
			sequencedTweens.Clear();
			_sequencedObjs.Clear();
			lastTweenInsertTime = 0f;
		}

		internal override bool Startup()
		{
			return DoStartup(this);
		}

		internal override bool ApplyTween(float prevPosition, int prevCompletedLoops, int newCompletedSteps, bool useInversePosition, UpdateMode updateMode, UpdateNotice updateNotice)
		{
			return DoApplyTween(this, prevPosition, prevCompletedLoops, newCompletedSteps, useInversePosition, updateMode);
		}

		internal static void Setup(Sequence s)
		{
			AutoPlay defaultAutoPlay = DOTween.defaultAutoPlay;
			bool defaultAutoKill = DOTween.defaultAutoKill;
			bool defaultRecyclable = DOTween.defaultRecyclable;
			s.autoKill = defaultAutoKill;
			s.isRecyclable = defaultRecyclable;
			s.isPlaying = defaultAutoPlay == AutoPlay.All || DOTween.defaultAutoPlay == AutoPlay.AutoPlaySequences;
			s.easeType = Ease.Linear;
			LoopType defaultLoopType = DOTween.defaultLoopType;
			float defaultEaseOvershootOrAmplitude = DOTween.defaultEaseOvershootOrAmplitude;
			float defaultEasePeriod = DOTween.defaultEasePeriod;
			s.loopType = defaultLoopType;
			s.easeOvershootOrAmplitude = defaultEaseOvershootOrAmplitude;
			s.easePeriod = defaultEasePeriod;
		}

		internal static bool DoStartup(Sequence s)
		{
			List<ABSSequentiable> sequencedObjs = s._sequencedObjs;
			List<Tween> list = s.sequencedTweens;
			int count = sequencedObjs.Count;
			if ((list.Count | count) == 0 && !IsAnyCallbackSet(s))
			{
				return false;
			}
			int num = s.loops;
			s.startupDone = true;
			float num2 = (((uint)num >> 31 << 31 != 0) ? float.PositiveInfinity : (s.duration * (float)num));
			List<ABSSequentiable> sequencedObjs2 = s._sequencedObjs;
			s.fullDuration = num2;
			StableSortSequencedObjs(sequencedObjs2);
			if (s.isRelative)
			{
				int count2 = s.sequencedTweens.Count;
				if (count2 >= 1)
				{
					int num3 = 0;
					while (true)
					{
						Tween tween = s.sequencedTweens[num3];
						if (!s.isBlendable)
						{
							s.sequencedTweens[num3].isRelative = true;
						}
						if (count2 == num3 + 1)
						{
							break;
						}
						num3++;
					}
				}
			}
			if (!s.isInverted)
			{
				return true;
			}
			if (count < 1)
			{
				return true;
			}
			int num4 = 0;
			while (true)
			{
				ABSSequentiable aBSSequentiable = s._sequencedObjs[num4];
				if (aBSSequentiable.tweenType == TweenType.Tweener)
				{
					if (!(aBSSequentiable is Tween))
					{
						throw new InvalidCastException();
					}
					Tween tween2 = aBSSequentiable as Tween;
					bool flag = TweenManager.Goto(tween2, tween2.duration * (float)tween2.loops, andPlay: false, UpdateMode.IgnoreOnComplete);
					tween2.isInverted = true;
				}
				if (count == num4 + 1)
				{
					break;
				}
				num4++;
			}
			return true;
		}

		internal static bool DoApplyTween(Sequence s, float prevPosition, int prevCompletedLoops, int newCompletedSteps, bool useInversePosition, UpdateMode updateMode)
		{
			bool flag = s.isInverted;
			Ease ease = s.easeType;
			float num = s.position;
			float num2;
			if (ease == Ease.Linear)
			{
				num2 = prevPosition;
			}
			else
			{
				float num3 = s.duration;
				float num4 = EaseManager.Evaluate(ease, s.customEase, prevPosition, num3, s.easeOvershootOrAmplitude, s.easePeriod);
				float num5 = s.duration;
				float num6 = EaseManager.Evaluate(s.easeType, s.customEase, num, num5, s.easeOvershootOrAmplitude, s.easePeriod);
				num2 = num3 * num4;
				num = num5 * num6;
			}
			int num7 = s.loops;
			int num8 = ((num7 == -1 == num7 < 2) ? ((s.loopType == LoopType.Yoyo) ? ((!(num2 < s.duration)) ? ((prevCompletedLoops & 1) ^ 1) : (prevCompletedLoops & 1)) : 0) : 0);
			bool flag2 = s.isBackwards;
			bool flag3 = s.isInverted;
			sbyte prevPosIsInverse;
			if (newCompletedSteps < 1)
			{
				prevPosIsInverse = (sbyte)((byte)(sbyte)((byte)(((num8 != 0) ? 1 : 0) & 1) ^ (byte)((flag2 ? 1 : 0) & 1)) ^ (byte)((flag3 ? 1 : 0) & 1));
			}
			else
			{
				if (updateMode == UpdateMode.Update)
				{
					int num9 = s.completedLoops;
					float num10 = s.position;
					sbyte b = (sbyte)((byte)(sbyte)((byte)(((num8 != 0) ? 1 : 0) & 1) ^ (byte)((flag2 ? 1 : 0) & 1)) ^ (byte)((flag3 ? 1 : 0) & 1));
					float num11 = num2;
					float num12 = 0f;
					sbyte b2 = b;
					int num13 = 0;
					while (true)
					{
						int num14 = num13;
						float num15;
						while (((num13 <= newCompletedSteps) ? newCompletedSteps : num13) != num14)
						{
							if (num14 > 0)
							{
								if ((byte)b2 != 0)
								{
									goto IL_05f2;
								}
							}
							else
							{
								if ((byte)b2 != 0)
								{
									num12 = ((!s.isBackwards) ? (s.duration - num11) : num11);
									goto IL_05f2;
								}
								num12 = num11;
							}
							num15 = s.duration;
							bool prevPosIsInverse2 = false;
							IL_0626:
							if (ApplyInternalCycle(s, num12, num15, UpdateMode.Update, flag != useInversePosition, prevPosIsInverse2, multiCycleStep: true))
							{
								return true;
							}
							int num16 = s.loops;
							if (num16 == -1 || num16 >= 2)
							{
								goto IL_06ea;
							}
							num14++;
							num11 = num12;
							num12 = num15;
							continue;
							IL_05f2:
							num15 = 0f;
							prevPosIsInverse2 = true;
							goto IL_0626;
						}
						break;
						IL_06ea:
						LoopType loopType = s.loopType;
						int num17 = num14 + 1;
						sbyte b3 = (sbyte)((byte)b2 ^ (byte)(((loopType == LoopType.Yoyo) ? 1 : 0) & 1));
						float num18 = num15;
						num11 = num12;
						num12 = num18;
						b2 = b3;
						num13 = num17;
					}
					if (num9 == s.completedLoops)
					{
						if (Math.Abs(num10 - s.position) > float.Epsilon)
						{
							return !s.active;
						}
						bool flag4 = s.isComplete;
						if (newCompletedSteps == 1)
						{
							if (flag4)
							{
								return false;
							}
						}
						else if (flag4)
						{
							prevPosIsInverse = (sbyte)(byte)((((byte)b2 != 0) ? 1 : 0) & 1);
							goto IL_09c4;
						}
						num2 = ((flag != useInversePosition) ? s.duration : 0f);
						if (num12 > 0f && s.loopType == LoopType.Restart)
						{
							bool flag5 = ApplyInternalCycle(s, s.duration, 0f, UpdateMode.Goto, useInverse: false, prevPosIsInverse: false);
						}
						if (flag == useInversePosition)
						{
							prevPosIsInverse = (sbyte)(byte)((((byte)b2 != 0) ? 1 : 0) & 1);
						}
						else
						{
							float num19 = s.duration;
							prevPosIsInverse = (sbyte)(byte)((((byte)b2 != 0) ? 1 : 0) & 1);
							num = num19 - num;
						}
						goto IL_0a3e;
					}
					return !s.active;
				}
				if (num7 != -1 && num7 < 2)
				{
					prevPosIsInverse = (sbyte)((byte)(sbyte)((byte)(((num8 != 0) ? 1 : 0) & 1) ^ (byte)((flag2 ? 1 : 0) & 1)) ^ (byte)((flag3 ? 1 : 0) & 1));
				}
				else if ((newCompletedSteps & 1) == 0)
				{
					prevPosIsInverse = (sbyte)((byte)(sbyte)((byte)(((num8 != 0) ? 1 : 0) & 1) ^ (byte)((flag2 ? 1 : 0) & 1)) ^ (byte)((flag3 ? 1 : 0) & 1));
				}
				else if (s.loopType != LoopType.Yoyo)
				{
					prevPosIsInverse = (sbyte)((byte)(sbyte)((byte)(((num8 != 0) ? 1 : 0) & 1) ^ (byte)((flag2 ? 1 : 0) & 1)) ^ (byte)((flag3 ? 1 : 0) & 1));
				}
				else
				{
					float num20 = s.duration - num2;
					prevPosIsInverse = (sbyte)((byte)(sbyte)((byte)(sbyte)((byte)(((num8 != 0) ? 1 : 0) & 1) ^ (byte)((flag2 ? 1 : 0) & 1)) ^ (byte)((flag3 ? 1 : 0) & 1)) ^ (byte)1);
					num2 = num20;
				}
			}
			IL_09c4:
			if (flag != useInversePosition)
			{
				float num19 = s.duration;
				num2 = num19 - num2;
				num = num19 - num;
			}
			IL_0a3e:
			return ApplyInternalCycle(s, num2, num, updateMode, flag != useInversePosition, (byte)prevPosIsInverse != 0);
		}

		private static bool ApplyInternalCycle(Sequence s, float fromPos, float toPos, UpdateMode updateMode, bool useInverse, bool prevPosIsInverse, bool multiCycleStep = false)
		{
			bool flag = s.isPlaying;
			List<ABSSequentiable> sequencedObjs = s._sequencedObjs;
			if (toPos < fromPos)
			{
				int count = sequencedObjs.Count;
				if (count + -1 >= 0)
				{
					int num = count + -1;
					while (s.active)
					{
						if (((flag ? 1 : 0) & ((s.isPlaying ? 1 : 0) ^ 0xFF)) != 0)
						{
							return false;
						}
						ABSSequentiable aBSSequentiable = s._sequencedObjs[num];
						Tween tween;
						int num5;
						bool flag6;
						float num8;
						if (!(aBSSequentiable.sequencedEndPosition < toPos))
						{
							float num2 = aBSSequentiable.sequencedPosition;
							if (!(num2 > fromPos))
							{
								if (aBSSequentiable.tweenType == TweenType.Callback)
								{
									if ((updateMode == UpdateMode.Update) & prevPosIsInverse)
									{
										bool flag2 = Tween.OnTweenCallback(aBSSequentiable.onStart, s);
									}
								}
								else
								{
									if (!(aBSSequentiable is Tween))
									{
										throw new InvalidCastException();
									}
									tween = aBSSequentiable as Tween;
									if (tween.startupDone)
									{
										bool flag3 = s.isInverted;
										tween.isBackwards = true;
										if (TweenManager.Goto(tween, flag3 ? (tween.fullDuration - ((!(toPos - num2 < 0f)) ? (toPos - num2) : 0f)) : ((!(toPos - num2 < 0f)) ? (toPos - num2) : 0f), andPlay: false, updateMode))
										{
											if (DOTween.nestedTweenFailureBehaviour == NestedTweenFailureBehaviour.KillWholeSequence)
											{
												return true;
											}
											if (s.sequencedTweens.Count == 1 && s._sequencedObjs.Count == 1 && !IsAnyCallbackSet(s))
											{
												return true;
											}
											TweenManager.Despawn(tween, modifyActiveLists: false);
											s._sequencedObjs.RemoveAt(num);
											bool flag4 = s.sequencedTweens.Remove(tween);
											num += -1;
										}
										else if (multiCycleStep && tween.tweenType == TweenType.Sequence)
										{
											float num3 = s.position;
											int num4 = s.completedLoops;
											int num6;
											if (!(num3 <= 0f))
											{
												bool flag5 = s.isBackwards;
												if (num4 == 0)
												{
													num5 = (flag5 ? 1 : 0);
													flag6 = true;
													goto IL_05dd;
												}
												num6 = (flag5 ? 1 : 0);
											}
											else
											{
												if (num4 == 0)
												{
													tween.position = 0f;
													goto IL_073d;
												}
												num6 = (s.isBackwards ? 1 : 0);
											}
											if (num6 != 0)
											{
												int num7 = s.loops;
												flag6 = num4 < num7 || num7 == -1;
												num5 = 1;
												goto IL_05dd;
											}
											if (tween.isBackwards == useInverse)
											{
												num8 = tween.duration;
												goto IL_0716;
											}
											num8 = 0f;
											goto IL_0716;
										}
									}
								}
							}
						}
						goto IL_073d;
						IL_0716:
						tween.position = num8;
						goto IL_073d;
						IL_05dd:
						bool flag7 = tween.isBackwards;
						if (num5 != 0 && !useInverse)
						{
							if (flag6 != useInverse != flag7 != prevPosIsInverse)
							{
								num8 = tween.duration;
								goto IL_0716;
							}
							num8 = 0f;
						}
						else
						{
							if (flag6 != useInverse == flag7)
							{
								num8 = tween.duration;
								goto IL_0716;
							}
							num8 = 0f;
						}
						goto IL_0716;
						IL_073d:
						if (num > 0)
						{
							num += -1;
							continue;
						}
						return false;
					}
					return true;
				}
				return false;
			}
			int num9 = sequencedObjs.Count;
			if (num9 < 1)
			{
				return false;
			}
			int num10 = 0;
			while (true)
			{
				if (!s.active)
				{
					return true;
				}
				if (((flag ? 1 : 0) & ((s.isPlaying ? 1 : 0) ^ 0xFF)) != 0)
				{
					return false;
				}
				ABSSequentiable aBSSequentiable2 = s._sequencedObjs[num10];
				float num11 = aBSSequentiable2.sequencedPosition;
				Tween tween2;
				int num15;
				bool flag13;
				float num18;
				if (!(num11 > toPos) && (!(num11 > 0f) || !(aBSSequentiable2.sequencedEndPosition <= fromPos)) && (!(num11 <= 0f) || !(aBSSequentiable2.sequencedEndPosition < fromPos)))
				{
					if (aBSSequentiable2.tweenType == TweenType.Callback)
					{
						if (updateMode == UpdateMode.Update)
						{
							bool flag8 = s.isBackwards;
							if ((!flag8 && !useInverse && !prevPosIsInverse) || (flag8 && useInverse && !prevPosIsInverse))
							{
								bool flag9 = Tween.OnTweenCallback(aBSSequentiable2.onStart, s);
							}
						}
					}
					else
					{
						if (!(aBSSequentiable2 is Tween))
						{
							throw new InvalidCastException();
						}
						tween2 = aBSSequentiable2 as Tween;
						float num12;
						if (!(tween2.sequencedEndPosition <= toPos))
						{
							num12 = ((!(toPos - num11 < 0f)) ? (toPos - num11) : 0f);
						}
						else
						{
							if (!tween2.startupDone)
							{
								TweenManager.ForceInit(tween2, isSequenced: true);
							}
							num12 = tween2.fullDuration;
							if (!(((!(toPos - num11 < 0f)) ? (toPos - num11) : 0f) < num12))
							{
								num12 = ((!(toPos - num11 < 0f)) ? (toPos - num11) : 0f);
							}
						}
						bool flag10 = s.isInverted;
						tween2.isBackwards = false;
						if (flag10)
						{
							num12 = tween2.fullDuration - num12;
						}
						if (TweenManager.Goto(tween2, num12, andPlay: false, updateMode))
						{
							if (DOTween.nestedTweenFailureBehaviour == NestedTweenFailureBehaviour.KillWholeSequence)
							{
								return true;
							}
							if (s.sequencedTweens.Count == 1 && s._sequencedObjs.Count == 1 && !IsAnyCallbackSet(s))
							{
								return true;
							}
							TweenManager.Despawn(tween2, modifyActiveLists: false);
							s._sequencedObjs.RemoveAt(num10);
							bool flag11 = s.sequencedTweens.Remove(tween2);
							num10 += -1;
							num9 += -1;
						}
						else if (multiCycleStep && tween2.tweenType == TweenType.Sequence)
						{
							float num13 = s.position;
							int num14 = s.completedLoops;
							int num16;
							if (!(num13 <= 0f))
							{
								bool flag12 = s.isBackwards;
								if (num14 == 0)
								{
									num15 = (flag12 ? 1 : 0);
									flag13 = true;
									goto IL_0eb8;
								}
								num16 = (flag12 ? 1 : 0);
							}
							else
							{
								if (num14 == 0)
								{
									tween2.position = 0f;
									goto IL_1058;
								}
								num16 = (s.isBackwards ? 1 : 0);
							}
							if (num16 != 0)
							{
								num15 = 1;
								flag13 = false;
								goto IL_0eb8;
							}
							int num17 = s.loops;
							bool flag14 = tween2.isBackwards;
							if (((num14 < num17 || num17 == -1) ^ flag14) == useInverse)
							{
								num18 = tween2.duration;
								goto IL_1031;
							}
							num18 = 0f;
							goto IL_1031;
						}
					}
				}
				goto IL_1058;
				IL_0eb8:
				bool flag15 = tween2.isBackwards;
				if (num15 != 0 && !useInverse)
				{
					if (flag13 != useInverse != flag15 != prevPosIsInverse)
					{
						num18 = tween2.duration;
						goto IL_1031;
					}
					num18 = 0f;
				}
				else
				{
					if (flag13 != useInverse == flag15)
					{
						num18 = tween2.duration;
						goto IL_1031;
					}
					num18 = 0f;
				}
				goto IL_1031;
				IL_1058:
				if (num10 + 1 >= num9)
				{
					break;
				}
				num10++;
				continue;
				IL_1031:
				tween2.position = num18;
				goto IL_1058;
			}
			return false;
		}

		private static void StableSortSequencedObjs(List<ABSSequentiable> list)
		{
			int count = list.Count;
			if (count < 2)
			{
				return;
			}
			int num = 1;
			while (true)
			{
				ABSSequentiable aBSSequentiable = list[num];
				int num2 = num;
				while (list[num2 + -1].sequencedPosition > aBSSequentiable.sequencedPosition)
				{
					list[num2] = list[num2 + -1];
					if (num2 >= 2)
					{
						num2 += -1;
						continue;
					}
					num2 = 0;
					break;
				}
				list[num2] = aBSSequentiable;
				if (num + 1 == count)
				{
					break;
				}
				num++;
			}
		}

		private static bool IsAnyCallbackSet(Sequence s)
		{
			if (s.onComplete == null && s.onKill == null && s.onPause == null && s.onPlay == null && s.onRewind == null && s.onStart == null && s.onStepComplete == null)
			{
				return s.onUpdate != null;
			}
			return true;
		}
	}
}
