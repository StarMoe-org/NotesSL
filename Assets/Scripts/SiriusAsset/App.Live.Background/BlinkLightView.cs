using System;
using Cpp2CS;
using UnityEngine;

namespace App.Live.Background
{
	public class BlinkLightView : MonoBehaviour
	{
		[Serializable]
		private class StageLightRecord
		{
			public StageLightSpotType SpotType;

			public int Index;

			public float TimeOffset;

			public BlinkLight Light;
		}

		[SerializeField]
		private Material _baseMaterial;

		[SerializeField]
		private StageLightRecord[] _lights;

		[SerializeField]
		private float _interval = 0.5f;

		[SerializeField]
		private float _playSpeed = 1f;

		[SerializeField]
		private float _fadeDuration = 0.2f;

		[SerializeField]
		private AnimationPlayer _animationPlayer;

		[SerializeField]
		private BlinkLightParameterAnimationInterface blinkLightParameterAnimationInterface;

		private float _timer;

		private bool _isPlaying;

		public void Initialize(float playSpeed)
		{
			StageLightRecord[] lights = _lights;
			_playSpeed = playSpeed;
			Span<StageLightRecord> span = lights.AsSpan();
			if (span.Length < 1)
			{
				return;
			}
			int num = span.Length;
			int num2 = 0;
			while (true)
			{
				span[num2].Light.Initialize();
				if (num == 1)
				{
					break;
				}
				num2++;
				num += -1;
			}
		}

		public void PlayOnStart()
		{
			_animationPlayer.Play();
			float playSpeed = _playSpeed;
			_isPlaying = playSpeed > 0f;
			if (!(playSpeed > 0f))
			{
				TurnOffImpl();
			}
		}

		public void ManualUpdate(float deltaTime)
		{
			if (_interval == 0f || !_isPlaying)
			{
				return;
			}
			if (_animationPlayer.IsDone)
			{
				float interval = _interval;
				float playSpeed = _playSpeed;
				float timer = _timer;
				_timer = timer + playSpeed * deltaTime;
				float num;
				if (!(timer + playSpeed * deltaTime > interval))
				{
					num = timer + playSpeed * deltaTime;
				}
				else
				{
					_timer = 0f;
					num = 0f;
				}
				Span<StageLightRecord> span = _lights.AsSpan();
				if (span.Length < 1)
				{
					return;
				}
				int num2 = span.Length;
				int num3 = 0;
				while (true)
				{
					StageLightRecord stageLightRecord = span[num3];
					BlinkLight light = stageLightRecord.Light;
					if (light is null)
					{
						throw new NullReferenceException();
					}
					float timeOffset = stageLightRecord.TimeOffset;
					light.SetAlpha((1f - NativeImports.cosf((num / interval + timeOffset + (num / interval + timeOffset)) * MathF.PI)) * 0.5f);
					if (num2 == 1)
					{
						break;
					}
					num3++;
					num2 += -1;
				}
			}
			else
			{
				_animationPlayer.ManualUpdate(deltaTime);
				blinkLightParameterAnimationInterface.ManualUpdate(0f);
			}
		}

		public void SetAllColors(ReadOnlySpan<Color> colors)
		{
			Span<StageLightRecord> span = _lights.AsSpan();
			if (span.Length < 1)
			{
				return;
			}
			int num = span.Length;
			int num2 = 0;
			while (true)
			{
				span[num2].Light.SetColors(colors);
				if (num == 1)
				{
					break;
				}
				num2++;
				num += -1;
			}
		}

		public void SetAllAlpha(float alpha)
		{
			Span<StageLightRecord> span = _lights.AsSpan();
			if (span.Length < 1)
			{
				return;
			}
			int num = span.Length;
			int num2 = 0;
			while (true)
			{
				span[num2].Light.SetAlpha(alpha);
				if (num == 1)
				{
					break;
				}
				num2++;
				num += -1;
			}
		}

		public void ChangeSpeed(float speed)
		{
			_playSpeed = speed;
			_isPlaying = speed > 0f;
			if (!(speed > 0f))
			{
				TurnOffImpl();
			}
		}

		public void TurnOff()
		{
			_isPlaying = false;
			TurnOffImpl();
		}

		private void TurnOffImpl()
		{
			Span<StageLightRecord> span = _lights.AsSpan();
			if (span.Length < 1)
			{
				return;
			}
			int num = span.Length;
			int num2 = 0;
			while (true)
			{
				span[num2].Light.SetAlpha(0f);
				if (num == 1)
				{
					break;
				}
				num2++;
				num += -1;
			}
		}
	}
}
