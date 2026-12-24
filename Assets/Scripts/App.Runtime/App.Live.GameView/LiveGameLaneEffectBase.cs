using System;
using NaughtyAttributes;
using SiriusAsset.Live;
using UnityEngine;

namespace App.Live.GameView
{
	public abstract class LiveGameLaneEffectBase : LiveViewElementBase, ILivePausable
	{
		[NaughtyAttributes.ReadOnly]
		[SerializeField]
		private bool _isPlaying;

		[SerializeField]
		private LiveLaneEffectAsset _asset;

		private LiveLaneEffectViewType _viewType;

		private Action<LiveGameLaneEffectBase> _onStopCallback;

		public LiveLaneEffectViewType ViewType => _viewType;

		public void SetAsset(LiveLaneEffectAsset asset)
		{
			_asset = asset;
		}

		public void Initialize(LiveLaneEffectViewType viewType)
		{
			LiveLaneEffectAsset asset = _asset;
			_viewType = viewType;
			asset.ParentParticleCallback.RegisterStopCallback((ParticleSystem _) =>
			{
				OnStopCallback();
			});
		}

		public void SetWidth(float width)
		{
			ParticleSystem.MainModule main = _asset.SetupWidthParticleSystem.main;
			ParticleSystem.MinMaxCurve startSizeX = main.startSizeX;
			startSizeX.constant = width;
			main.startSizeX = startSizeX;
			LiveLaneEffectAsset.LeftCenterPosXSetParam[] leftCenterWidthSetParams = _asset.LeftCenterWidthSetParams;
			if (leftCenterWidthSetParams.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					LiveLaneEffectAsset.LeftCenterPosXSetParam leftCenterPosXSetParam = leftCenterWidthSetParams[(nint)num];
					Transform transform = leftCenterPosXSetParam.transform;
					float posOffset = leftCenterPosXSetParam.posOffset;
					Vector3 localPosition = transform.localPosition;
					Vector3 localPosition2 = leftCenterPosXSetParam.transform.localPosition;
					transform.localPosition = new Vector3
					{
						x = width * 0.5f + posOffset,
						y = localPosition.y,
						z = localPosition2.z
					};
					if (num2 + 1 >= leftCenterWidthSetParams.Length)
					{
						break;
					}
					num++;
					num2++;
				}
			}
			LiveLaneEffectAsset.RightCenterPosXSetParam[] rightCenterWidthSetParams = _asset.RightCenterWidthSetParams;
			if (rightCenterWidthSetParams.Length >= 1)
			{
				long num3 = 0L;
				int num4 = 0;
				while (true)
				{
					LiveLaneEffectAsset.RightCenterPosXSetParam rightCenterPosXSetParam = rightCenterWidthSetParams[(nint)num3];
					Transform transform2 = rightCenterPosXSetParam.transform;
					float posOffset2 = rightCenterPosXSetParam.posOffset;
					Vector3 localPosition3 = transform2.localPosition;
					Vector3 localPosition4 = rightCenterPosXSetParam.transform.localPosition;
					transform2.localPosition = new Vector3
					{
						x = posOffset2 - width * 0.5f,
						y = localPosition3.y,
						z = localPosition4.z
					};
					if (num4 + 1 >= rightCenterWidthSetParams.Length)
					{
						break;
					}
					num3++;
					num4++;
				}
				OnSetWidth(width);
			}
			else
			{
				OnSetWidth(width);
			}
		}

		protected virtual void OnSetWidth(float width)
		{
		}

		public void SetPosition(Vector3 pos)
		{
			transform.position = pos;
		}

		public void RegisterStopCallback(Action<LiveGameLaneEffectBase> completeCallback)
		{
			_onStopCallback = completeCallback;
		}

		public void Play()
		{
			if (_isPlaying)
			{
				Stop();
			}
			LiveLaneEffectAsset asset = _asset;
			_isPlaying = true;
			asset.ParentParticleSystem.Play();
		}

		public bool IsPlaying()
		{
			return _isPlaying;
		}

		public void Stop()
		{
			LiveLaneEffectAsset asset = _asset;
			_isPlaying = false;
			asset.ParentParticleSystem.Clear();
			_asset.ParentParticleSystem.Stop();
		}

		public void Pause()
		{
			if (_isPlaying)
			{
				_asset.ParentParticleSystem.Pause();
			}
		}

		public void Resume()
		{
			if (_isPlaying)
			{
				_asset.ParentParticleSystem.Play();
			}
		}

		private void OnStopCallback()
		{
			Action<LiveGameLaneEffectBase> onStopCallback = _onStopCallback;
			_isPlaying = false;
			onStopCallback?.Invoke(this);
		}
	}
}
