using System;
using App.Master;
using UnityEngine;
using ZLinq;
using ZLinq.Linq;

namespace App.Live.Background
{
	public class LiveBackgroundMovingLightController : MonoBehaviour
	{
		[Serializable]
		public class LightIndex
		{
			public MovingLight Light;

			public int ColorIndex;
		}

		[SerializeField]
		private AnimationPlayer _animationPlayer;

		[SerializeField]
		private float _fadeDuration = 0.2f;

		[SerializeField]
		private LightIndex[] _movingLights;

		[SerializeField]
		private LightIndex[] _sideMovingLights;

		[SerializeField]
		private LightIndex[] _upperMovingLights;

		private LiveMusicLightMoveType _moveType;

		private int _playOnStartIndex = 6;

		public void Initialize()
		{
			_animationPlayer.Initialize();
		}

		public void ChangeMode(LiveMusicLightMoveType moveType)
		{
			PlayLoop(moveType);
		}

		public void PlayOnStart(LiveMusicLightMoveType moveType)
		{
			_animationPlayer.Play(_playOnStartIndex);
			_moveType = moveType;
		}

		public void PlayLoop(LiveMusicLightMoveType moveType)
		{
			AnimationPlayer animationPlayer = _animationPlayer;
			_moveType = moveType;
			animationPlayer.PlayLoop((int)moveType);
		}

		public void SetUpperColors(ReadOnlySpan<Color> colors)
		{
			ValueEnumerable<FromArray<LightIndex>, LightIndex> valueEnumerable = _upperMovingLights.AsValueEnumerable();
			ValueEnumerator<FromArray<LightIndex>, LightIndex> enumerator = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
			using FromArray<LightIndex> fromArray = valueEnumerable.Enumerator;
			while (true)
			{
				if (!fromArray.TryGetNext(out var current))
				{
					return;
				}
				int colorIndex = current.ColorIndex;
				if ((uint)colorIndex >= (uint)colors.Length)
				{
					throw new IndexOutOfRangeException();
				}
				MovingLight light = current.Light;
				if (light is null)
				{
					break;
				}
				light.UpdateColor(colors[colorIndex]);
			}
			throw new NullReferenceException();
		}

		public void SetSideColors(ReadOnlySpan<Color> colors)
		{
			ValueEnumerable<FromArray<LightIndex>, LightIndex> valueEnumerable = _sideMovingLights.AsValueEnumerable();
			ValueEnumerator<FromArray<LightIndex>, LightIndex> enumerator = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
			using FromArray<LightIndex> fromArray = valueEnumerable.Enumerator;
			while (true)
			{
				if (!fromArray.TryGetNext(out var current))
				{
					return;
				}
				int colorIndex = current.ColorIndex;
				if ((uint)colorIndex >= (uint)colors.Length)
				{
					throw new IndexOutOfRangeException();
				}
				MovingLight light = current.Light;
				if (light is null)
				{
					break;
				}
				light.UpdateColor(colors[colorIndex]);
			}
			throw new NullReferenceException();
		}

		public void SetBottomColors(ReadOnlySpan<Color> colors)
		{
			ValueEnumerable<FromArray<LightIndex>, LightIndex> valueEnumerable = _movingLights.AsValueEnumerable();
			ValueEnumerator<FromArray<LightIndex>, LightIndex> enumerator = ValueEnumerableExtensions.GetEnumerator(in valueEnumerable);
			using FromArray<LightIndex> fromArray = valueEnumerable.Enumerator;
			while (true)
			{
				if (!fromArray.TryGetNext(out var current))
				{
					return;
				}
				int colorIndex = current.ColorIndex;
				if ((uint)colorIndex >= (uint)colors.Length)
				{
					throw new IndexOutOfRangeException();
				}
				MovingLight light = current.Light;
				if (light is null)
				{
					break;
				}
				light.UpdateColor(colors[colorIndex]);
			}
			throw new NullReferenceException();
		}

		public void ManualUpdate(float deltaTime)
		{
			if (_animationPlayer.IsDone)
			{
				PlayLoop(_moveType);
			}
			_animationPlayer.ManualUpdate(deltaTime);
		}

		public void TurnOff()
		{
			_animationPlayer.PlayLoop();
		}

		public void ForceUpdate()
		{
			Span<LightIndex> span = _movingLights.AsSpan();
			if (span.Length >= 1)
			{
				int num = span.Length;
				int num2 = 0;
				while (true)
				{
					span[num2].Light.ForceUpdate();
					if (num == 1)
					{
						break;
					}
					num2++;
					num += -1;
				}
			}
			Span<LightIndex> span2 = _sideMovingLights.AsSpan();
			if (span2.Length >= 1)
			{
				int num3 = span2.Length;
				int num4 = 0;
				while (true)
				{
					span2[num4].Light.ForceUpdate();
					if (num3 == 1)
					{
						break;
					}
					num4++;
					num3 += -1;
				}
			}
			Span<LightIndex> span3 = _upperMovingLights.AsSpan();
			if (span3.Length < 1)
			{
				return;
			}
			int num5 = span3.Length;
			int num6 = 0;
			while (true)
			{
				span3[num6].Light.ForceUpdate();
				if (num5 == 1)
				{
					break;
				}
				num6++;
				num5 += -1;
			}
		}
	}
}
