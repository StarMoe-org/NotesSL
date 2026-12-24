using System;
using System.Collections.Generic;
using Cpp2CS;
using Live2D.Cubism.Framework.Motion;
using Live2D.Cubism.Framework.MotionFade;
using Live2DAnimation;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace App.Live.Background
{
	internal static class LiveBackgroundCharacterFrameInSnapper
	{
		public readonly struct SnapResult
		{
			public readonly bool Snapped;

			public readonly float Phase;

			public readonly string MotionName;

			public readonly bool Loop;

			public readonly bool IsDefault;

			public static SnapResult NoOp => default;

			public SnapResult(bool snapped, float phase, string motionName, bool loop, bool isDefault)
			{
				Snapped = snapped;
				Phase = phase;
				MotionName = motionName;
				Loop = loop;
				IsDefault = isDefault;
			}
		}

		public static SnapResult TrySnap(Live2DCharacterController controller, float pos, bool loop, string motionName, bool isDefault)
		{
			if (controller != null)
			{
				try
				{
					CubismMotionLayer cubismMotionLayer = ResolveMotionLayer(controller);
					if (cubismMotionLayer != null)
					{
						List<CubismFadePlayingMotion> playingMotions = cubismMotionLayer.GetPlayingMotions();
						if (playingMotions != null)
						{
							int count = playingMotions.Count;
							if (count != 0)
							{
								CubismFadePlayingMotion cubismFadePlayingMotion = playingMotions[count + -1];
								if (!(cubismFadePlayingMotion.EndTime < 0f))
								{
									if (Time.time <= cubismFadePlayingMotion.EndTime)
									{
										return SnapResult.NoOp;
									}
									if (loop)
									{
										return SnapLoop(controller, motionName, pos, isDefault);
									}
									return SnapResult.NoOp;
								}
								return SnapResult.NoOp;
							}
						}
						return SnapResult.NoOp;
					}
					return SnapResult.NoOp;
				}
				catch (Exception)
				{
					return SnapResult.NoOp;
				}
			}
			return SnapResult.NoOp;
		}

		private static SnapResult SnapLoop(Live2DCharacterController controller, string motionName, float pos, bool isDefault)
		{
			SnapResult snapResult;
			if (isDefault)
			{
				controller.PlayDefaultMotionWithoutFade();
				if (!ReissueAndApplyPhase(controller, pos, out var phase))
				{
					snapResult = SnapResult.NoOp;
					return snapResult;
				}
				string currentMotionName = controller.CurrentMotionName;
				float phase2 = phase;
				snapResult = default;
				snapResult = new SnapResult(snapped: true, phase2, currentMotionName, loop: true, isDefault);
			}
			else
			{
				controller.PlayMotionWithoutFade(motionName);
				if (!ReissueAndApplyPhase(controller, pos, out var phase3))
				{
					snapResult = SnapResult.NoOp;
					return snapResult;
				}
				float phase2 = phase3;
				string currentMotionName = motionName;
				snapResult = default;
				snapResult = new SnapResult(snapped: true, phase2, currentMotionName, loop: true, isDefault);
			}
			return snapResult;
		}

		private static bool ReissueAndApplyPhase(Live2DCharacterController controller, float virtualPos, out float phase)
		{
			phase = 0f;
			CubismMotionLayer cubismMotionLayer = ResolveMotionLayer(controller);
			if (cubismMotionLayer == null)
			{
				return false;
			}
			List<CubismFadePlayingMotion> playingMotions = cubismMotionLayer.GetPlayingMotions();
			if (playingMotions != null)
			{
				if (playingMotions.Count == 0)
				{
					return false;
				}
				float latestMotionLength = GetLatestMotionLength(playingMotions);
				if (latestMotionLength <= 0f)
				{
					return false;
				}
				ApplyPhase(cubismMotionLayer, playingMotions, phase = NativeImports.fmodf(virtualPos, latestMotionLength));
				return true;
			}
			return false;
		}

		private static void ApplyPhase(CubismMotionLayer motionLayer, List<CubismFadePlayingMotion> playingMotions, float phase)
		{
			int count = playingMotions.Count;
			CubismFadePlayingMotion cubismFadePlayingMotion = playingMotions[count + -1];
			float time = Time.time;
			float endTime;
			if (!(cubismFadePlayingMotion.EndTime >= 0f))
			{
				endTime = cubismFadePlayingMotion.EndTime;
			}
			else if (!(cubismFadePlayingMotion.EndTime - phase / ((cubismFadePlayingMotion.Speed <= 0f) ? 1f : cubismFadePlayingMotion.Speed) <= time))
			{
				endTime = cubismFadePlayingMotion.EndTime - phase / ((cubismFadePlayingMotion.Speed <= 0f) ? 1f : cubismFadePlayingMotion.Speed);
			}
			else
			{
				float num = ((cubismFadePlayingMotion.Motion != null) ? cubismFadePlayingMotion.Motion.FadeOutTime : 0f);
				endTime = time + ((!(num < 0f)) ? num : 0f);
			}
			playingMotions[count + -1] = new CubismFadePlayingMotion
			{
				StartTime = cubismFadePlayingMotion.StartTime - phase / ((cubismFadePlayingMotion.Speed <= 0f) ? 1f : cubismFadePlayingMotion.Speed),
				EndTime = endTime,
				FadeInStartTime = cubismFadePlayingMotion.FadeInStartTime - phase / ((cubismFadePlayingMotion.Speed <= 0f) ? 1f : cubismFadePlayingMotion.Speed),
				Speed = cubismFadePlayingMotion.Speed,
				Motion = cubismFadePlayingMotion.Motion,
				IsLooping = cubismFadePlayingMotion.IsLooping,
				Weight = cubismFadePlayingMotion.Weight,
				FadeInTime = cubismFadePlayingMotion.FadeInTime,
				InstanceId = cubismFadePlayingMotion.InstanceId,
				IsAnimationEndEventInvoked = cubismFadePlayingMotion.IsAnimationEndEventInvoked
			};
			AnimationClipPlayable? animationClipPlayable = ResolveClipPlayable(motionLayer);
			if (animationClipPlayable.HasValue && animationClipPlayable.Value.IsValid())
			{
				animationClipPlayable.Value.SetTime(phase);
				animationClipPlayable.Value.GetGraph().Evaluate(0f);
			}
		}

		private static float GetLatestMotionLength(List<CubismFadePlayingMotion> playingMotions)
		{
			CubismFadePlayingMotion cubismFadePlayingMotion = playingMotions[playingMotions.Count + -1];
			if (!(cubismFadePlayingMotion.Motion != null))
			{
				return 0f;
			}
			return cubismFadePlayingMotion.Motion.MotionLength;
		}

		private static CubismMotionLayer ResolveMotionLayer(Live2DCharacterController controller)
		{
			if (controller != null)
			{
				Live2DCharacter character = controller.Character;
				if (character is null)
				{
					return null;
				}
				CubismMotionController motionController = character.MotionController;
				if (motionController is null)
				{
					return null;
				}
				ICubismFadeState[] fadeStates = motionController.GetFadeStates();
				if (fadeStates == null)
				{
					return null;
				}
				if (fadeStates.Length == 0)
				{
					return null;
				}
				ICubismFadeState cubismFadeState = fadeStates[0];
				if (cubismFadeState == null)
				{
					return null;
				}
				if (!(cubismFadeState is CubismMotionLayer))
				{
					return null;
				}
				return cubismFadeState as CubismMotionLayer;
			}
			return null;
		}

		private static AnimationClipPlayable? ResolveClipPlayable(CubismMotionLayer motionLayer)
		{
			AnimationClipPlayable clipPlayable = motionLayer.MotionState.ClipPlayable;
			AnimationClipPlayable? animationClipPlayable = null;
			return clipPlayable;
		}
	}
}
