using System.Runtime.CompilerServices;
using Cpp2CS.Layouts;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace Live2D.Cubism.Framework.Motion
{
	public class CubismMotionState
	{
		private AnimationClipPlayable _ClipPlayable;

		public AnimationClip Clip { get; private set; }

		public AnimationMixerPlayable ClipMixer { get; private set; }

		public AnimationClipPlayable ClipPlayable
		{
			get
			{
				return _ClipPlayable;
			}
			private set
			{
				_ClipPlayable = value;
			}
		}

		public static CubismMotionState CreateCubismMotionState(PlayableGraph playableGraph, AnimationClip clip, bool isLoop = true, float speed = 1f)
		{
			CubismMotionState cubismMotionState = new CubismMotionState();
			cubismMotionState.Clip = clip;
			(cubismMotionState.ClipMixer = AnimationMixerPlayable.Create(playableGraph, 2)).SetSpeed(speed);
			AnimationClipPlayable animationClipPlayable = (cubismMotionState._ClipPlayable = AnimationClipPlayable.Create(playableGraph, cubismMotionState.Clip));
			if (!isLoop)
			{
				animationClipPlayable.SetDuration(clip.length + -0.0001f);
				PlayableHandle handle = Unsafe.As<AnimationClipPlayable, UnityEngine_Animations_AnimationClipPlayable>(ref cubismMotionState._ClipPlayable).m_Handle;
				PlayableHandle handle2 = Unsafe.As<AnimationClipPlayable, UnityEngine_Animations_AnimationClipPlayable>(ref cubismMotionState._ClipPlayable).m_Handle;
				animationClipPlayable = cubismMotionState._ClipPlayable;
			}
			cubismMotionState.ClipMixer.ConnectInput(0, animationClipPlayable, 0);
			cubismMotionState.ClipMixer.SetInputWeight(0, 1f);
			return cubismMotionState;
		}
	}
}
