using System;
using Live2D.Cubism.Core;
using Live2D.Cubism.Framework.MotionFade;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace Live2D.Cubism.Framework.Motion
{
	[RequireComponent(typeof(CubismFadeController))]
	public class CubismMotionController : MonoBehaviour
	{
		[SerializeField]
		public Action<int> AnimationBeginHandler;

		[SerializeField]
		public Action<int> AnimationEndHandler;

		public int LayerCount = 1;

		private CubismFadeMotionList _cubismFadeMotionList;

		private bool _isActive;

		private PlayableGraph _playableGrap;

		private AnimationPlayableOutput _playableOutput;

		private AnimationLayerMixerPlayable _layerMixer;

		private CubismMotionLayer[] _motionLayers;

		private int[] _motionPriorities;

		public PlayableGraph PlayableGraph => _playableGrap;

		public CubismMotionLayer[] MotionLayers => _motionLayers;

		private void OnAnimationBegin(int layerIndex, int instanceId)
		{
			AnimationBeginHandler?.Invoke(instanceId);
		}

		private void OnAnimationEnd(int layerIndex, int instanceId)
		{
			int[] motionPriorities = _motionPriorities;
			Action<int> animationEndHandler = AnimationEndHandler;
			motionPriorities[layerIndex] = 0;
			animationEndHandler?.Invoke(instanceId);
		}

		public void PlayAnimation(AnimationClip clip, int layerIndex = 0, int priority = 2, bool isLoop = true, float speed = 1f, float fadeInTime = -1f)
		{
			if (enabled && _isActive && !(_cubismFadeMotionList == null))
			{
				bool flag = clip == null;
				if ((uint)layerIndex >> 31 << 31 == 0 && !flag && LayerCount > layerIndex)
				{
					int[] motionPriorities = _motionPriorities;
					int num = motionPriorities[layerIndex];
					if (priority == 3 || num < priority)
					{
						CubismMotionLayer[] motionLayers = _motionLayers;
						motionPriorities[layerIndex] = priority;
						motionLayers[layerIndex].PlayAnimation(clip, isLoop, speed, fadeInTime);
						if (!_playableGrap.IsPlaying())
						{
							_playableGrap.Play();
						}
						return;
					}
				}
			}
			Debug.Log("can't start motion.");
		}

		public bool IsAnyPlayingAnimation()
		{
			CubismMotionLayer[] motionLayers = _motionLayers;
			int num = motionLayers.Length;
			int num2;
			if (num >= 1)
			{
				num2 = 0;
				long num3 = 0L;
				while (true)
				{
					if (num == num2)
					{
						throw new IndexOutOfRangeException();
					}
					if (!motionLayers[(nint)num3].IsFinished)
					{
						break;
					}
					if ((num & ~((int)((uint)num >> 31 << 31) >> 31)) != num2 + 1)
					{
						num3 = (uint)(num2 + 1);
						num2++;
						continue;
					}
					num2++;
					break;
				}
			}
			else
			{
				num2 = 0;
			}
			return num2 < num;
		}

		public void SetAnimationSpeed(float speed)
		{
			CubismMotionLayer[] motionLayers = _motionLayers;
			if (motionLayers.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				motionLayers[(nint)num].SetStateSpeed(speed);
				if (num2 + 1 >= motionLayers.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		public ICubismFadeState[] GetFadeStates()
		{
			CubismMotionLayer[] motionLayers = _motionLayers;
			if (motionLayers == null)
			{
				int layerCount = LayerCount;
				LayerCount = ((layerCount <= 1) ? 1 : layerCount);
				_motionLayers = new CubismMotionLayer[(layerCount <= 1) ? 1 : layerCount];
				_motionPriorities = new int[LayerCount];
				motionLayers = _motionLayers;
			}
			return motionLayers;
		}

		public void PauseAnimation()
		{
			if (LayerCount < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				_motionLayers[(nint)num].PauseAnimation();
				if (num2 + 1 >= LayerCount)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		public void ResumeAnimation()
		{
			if (LayerCount < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				_motionLayers[(nint)num].ResumeAnimation();
				if (num2 + 1 >= LayerCount)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private void OnEnable()
		{
			_cubismFadeMotionList = GetComponent<CubismFadeController>().CubismFadeMotionList;
			if (_cubismFadeMotionList == null)
			{
				Debug.LogError("CubismMotionController : CubismFadeMotionList doesn't set in CubismFadeController.");
				return;
			}
			Animator component = GetComponent<Animator>();
			if (component.runtimeAnimatorController != null)
			{
				Debug.LogWarning("Animator Controller was set in Animator component.");
				return;
			}
			_isActive = true;
			PlayableGraph playableGraph = component.playableGraph;
			if (playableGraph.IsValid())
			{
				playableGraph.GetOutput(0).SetWeight(0f);
			}
			_playableGrap = PlayableGraph.Create("Playable Graph : " + this.FindCubismModel().name);
			_playableGrap.SetTimeUpdateMode(DirectorUpdateMode.GameTime);
			(_playableOutput = AnimationPlayableOutput.Create(_playableGrap, "Animation", component)).SetWeight(1f);
			AnimationLayerMixerPlayable layerMixer = AnimationLayerMixerPlayable.Create(_playableGrap, LayerCount);
			CubismMotionLayer[] motionLayers = _motionLayers;
			_layerMixer = layerMixer;
			if (motionLayers == null)
			{
				int layerCount = LayerCount;
				LayerCount = ((layerCount <= 1) ? 1 : layerCount);
				_motionLayers = new CubismMotionLayer[(layerCount <= 1) ? 1 : layerCount];
				_motionPriorities = new int[LayerCount];
			}
			if (LayerCount >= 1)
			{
				int num = 0;
				long num2 = 0L;
				while (true)
				{
					PlayableGraph playableGrap = _playableGrap;
					CubismFadeMotionList cubismFadeMotionList = _cubismFadeMotionList;
					CubismMotionLayer[] motionLayers2 = _motionLayers;
					CubismMotionLayer cubismMotionLayer = CubismMotionLayer.CreateCubismMotionLayer(playableGrap, cubismFadeMotionList, num);
					if (motionLayers2 == null)
					{
						throw new NullReferenceException();
					}
					if (cubismMotionLayer != null)
					{
						object obj = cubismMotionLayer;
						if (((!motionLayers2.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
						{
							throw new ArrayTypeMismatchException();
						}
					}
					if ((uint)num >= (uint)motionLayers2.Length)
					{
						throw new IndexOutOfRangeException();
					}
					motionLayers2[(nint)num2] = cubismMotionLayer;
					CubismMotionLayer[] motionLayers3 = _motionLayers;
					if ((uint)num >= (uint)motionLayers3.Length)
					{
						throw new IndexOutOfRangeException();
					}
					CubismMotionLayer cubismMotionLayer2 = motionLayers3[(nint)num2];
					Delegate obj2 = Delegate.Combine(cubismMotionLayer2.AnimationBeginHandler, new Action<int, int>(OnAnimationBegin));
					if (obj2 is not null)
					{
						if (!(obj2 is Action<int, int> animationBeginHandler))
						{
							throw new InvalidCastException();
						}
						cubismMotionLayer2.AnimationBeginHandler = animationBeginHandler;
						if (!(obj2 is Action<int, int>))
						{
							throw new InvalidCastException();
						}
					}
					else
					{
						cubismMotionLayer2.AnimationBeginHandler = null;
					}
					CubismMotionLayer[] motionLayers4 = _motionLayers;
					if ((uint)num >= (uint)motionLayers4.Length)
					{
						throw new IndexOutOfRangeException();
					}
					CubismMotionLayer cubismMotionLayer3 = motionLayers4[(nint)num2];
					Delegate obj3 = Delegate.Combine(cubismMotionLayer3.AnimationEndHandler, new Action<int, int>(OnAnimationEnd));
					if (obj3 is not null)
					{
						if (!(obj3 is Action<int, int> animationEndHandler))
						{
							throw new InvalidCastException();
						}
						cubismMotionLayer3.AnimationEndHandler = animationEndHandler;
						if (!(obj3 is Action<int, int>))
						{
							throw new InvalidCastException();
						}
					}
					else
					{
						cubismMotionLayer3.AnimationEndHandler = null;
					}
					CubismMotionLayer[] motionLayers5 = _motionLayers;
					if ((uint)num >= (uint)motionLayers5.Length)
					{
						throw new IndexOutOfRangeException();
					}
					PlayableExtensions.ConnectInput(playable: _layerMixer, inputIndex: num, sourcePlayable: motionLayers5[(nint)num2].PlayableOutput, sourceOutputIndex: 0);
					_layerMixer.SetInputWeight(num, 1f);
					if (num + 1 >= LayerCount)
					{
						break;
					}
					num++;
					num2++;
					continue;
				}
				_playableOutput.SetSourcePlayable(_layerMixer);
			}
			else
			{
				_playableOutput.SetSourcePlayable(_layerMixer);
			}
		}

		private void OnDisable()
		{
			if (_playableGrap.IsValid())
			{
				_playableGrap.Destroy();
			}
		}

		public void OnUpdate()
		{
			if (!_isActive)
			{
				return;
			}
			CubismMotionLayer[] motionLayers = _motionLayers;
			int num = motionLayers.Length;
			if (num < 1)
			{
				return;
			}
			int num2 = 0;
			long num3 = 0L;
			while (true)
			{
				if ((uint)num2 >= (uint)num)
				{
					throw new IndexOutOfRangeException();
				}
				motionLayers[(nint)num3].Update();
				motionLayers = _motionLayers;
				num = motionLayers.Length;
				if (motionLayers[(nint)num3].IsFinished)
				{
					_motionPriorities[(nint)num3] = 0;
				}
				if (num2 + 1 >= num)
				{
					break;
				}
				num3 = (uint)(num2 + 1);
				num2++;
			}
		}
	}
}
