using System;
using System.Collections.Generic;
using App.LiveLogic;
using App.LiveLogic.Gekisou;
using App.Video;
using CriWare.Assets;
using Fwk.Video;
using NaughtyAttributes;
using SiriusAsset.Live;
using UnityEngine;
using ZLinq;

namespace App.Live
{
	public class GekisouEffectView : MonoBehaviour, ILivePausable
	{
		private GekisouEffectAsset _asset;

		private RecycleVideoInfoController _gekisouVideoInfoController;

		private AnimationFinishEventTrigger _gekisouInAnimationFinishEventTrigger;

		private Action _onGekisouInAnimationFinished;

		private int _inHash;

		private int _outHash;

		private bool _hasVideo;

		private bool _isWaitingGekisouVideoRendered;

		public void Initialize(GekisouEffectAsset asset, Camera liveCamera, VideoInfo videoInfo, IReadOnlyList<CriManaUsmAsset> gekisouVideoAssets, Action onGekisouInAnimationFinished)
		{
			_asset = asset;
			Canvas videoCanvas = _asset.VideoCanvas;
			if (videoCanvas != null)
			{
				videoCanvas.worldCamera = liveCamera;
				if (videoInfo != null)
				{
					goto IL_00a8;
				}
				_hasVideo = false;
			}
			else
			{
				Debug.LogError("GekisouEffectAssetのVideoCanvasが未配線のため描画カメラを設定できない");
				if (videoInfo != null)
				{
					goto IL_00a8;
				}
				_hasVideo = false;
			}
			goto IL_01bb;
			IL_00a8:
			if (gekisouVideoAssets == null)
			{
				_hasVideo = false;
			}
			else
			{
				int count = gekisouVideoAssets.Count;
				_hasVideo = count > 0;
				if (count >= 1)
				{
					_gekisouVideoInfoController = new RecycleVideoInfoController(videoInfo, gekisouVideoAssets.AsValueEnumerable().ToArray());
					_asset.BackgroundVideoImage.SetVideo(videoInfo);
					GekisouEffectAsset asset2 = _asset;
					RecycleVideoInfoController gekisouVideoInfoController = _gekisouVideoInfoController;
					asset2.BgMaterialSetter.SetMaterial(gekisouVideoInfoController.GetMaterial(), 0.28f);
				}
			}
			IL_01bb:
			GekisouEffectAsset asset3 = _asset;
			_gekisouInAnimationFinishEventTrigger = new AnimationFinishEventTrigger(asset3.GekisouAnimator, asset3.InClipName, OnGekisouInAnimationFinished);
			_onGekisouInAnimationFinished = onGekisouInAnimationFinished;
			Initialize();
		}

		private void OnDestroy()
		{
			_gekisouInAnimationFinishEventTrigger?.Dispose();
		}

		[Button(null, EButtonEnableMode.Always)]
		private void Initialize()
		{
			if (!(_asset == null))
			{
				if (gameObject.activeInHierarchy)
				{
					GekisouEffectAsset asset = _asset;
					asset.GekisouAnimator.Play(asset.FadeClipName);
				}
				int inHash = Animator.StringToHash(_asset.InClipName);
				GekisouEffectAsset asset2 = _asset;
				_inHash = inHash;
				int outHash = Animator.StringToHash(asset2.OutClipName);
				GekisouEffectAsset asset3 = _asset;
				_outHash = outHash;
				if (asset3.VideoCanvas != null)
				{
					_asset.VideoCanvas.gameObject.SetActiveFast(active: true);
				}
			}
		}

		public void StateInitialize()
		{
			_asset.GekisouAnimator.speed = 1f;
			_isWaitingGekisouVideoRendered = false;
			HideVideoImage();
			FadeIn();
		}

		public void ManualUpdate(IReadOnlyGekisouFrameResult gekisouFrameResult, IReadOnlyPresentationFrameResult presentationFrameResult)
		{
			_asset.BgMaterialSetter.ManualUpdate();
			UpdateVideoImageVisibility();
			if (gekisouFrameResult == null)
			{
				return;
			}
			ReadOnlySpan<int> currentFrameStateUpdateRangeIndexList = gekisouFrameResult.CurrentFrameStateUpdateRangeIndexList;
			if (currentFrameStateUpdateRangeIndexList.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				switch (gekisouFrameResult.GetGekisouRangeState(currentFrameStateUpdateRangeIndexList[(int)num]).SimulateState)
				{
				case GekisouRangeSimulateState.Standby:
					FadeIn();
					break;
				case GekisouRangeSimulateState.RangeStartFrame:
					GekisouIn();
					HideVideoImage();
					if (presentationFrameResult.IsGekisouSkillExecutorExists)
					{
						PlayVideo(presentationFrameResult.GekisouSkillExecutorMember, presentationFrameResult.GekisouSkillExecutorMemberIndex);
					}
					break;
				case GekisouRangeSimulateState.Complete:
					GekisouOut();
					_isWaitingGekisouVideoRendered = false;
					break;
				}
				if (num + 1L == (uint)currentFrameStateUpdateRangeIndexList.Length)
				{
					break;
				}
				num++;
			}
		}

		private void HideVideoImage()
		{
			bool hasVideo = _hasVideo;
			_isWaitingGekisouVideoRendered = false;
			if (hasVideo)
			{
				_asset.BackgroundVideoImage.gameObject.SetActiveFast(active: false);
			}
		}

		private void PlayVideo(IMemberData memberData, int index)
		{
			if (index != -1 && _hasVideo)
			{
				_gekisouVideoInfoController.Play(index);
				_isWaitingGekisouVideoRendered = true;
			}
		}

		private void UpdateVideoImageVisibility()
		{
			if (_isWaitingGekisouVideoRendered && _gekisouVideoInfoController.IsPlayingAssetRendered)
			{
				_asset.BackgroundVideoImage.gameObject.SetActiveFast(active: true);
				_isWaitingGekisouVideoRendered = false;
			}
		}

		[Button(null, EButtonEnableMode.Always)]
		public void FadeIn()
		{
			if (!(_asset == null))
			{
				GekisouEffectAsset asset = _asset;
				asset.GekisouAnimator.Play(asset.FadeClipName);
			}
		}

		[Button(null, EButtonEnableMode.Always)]
		public void GekisouIn()
		{
			if (!(_asset == null))
			{
				_asset.GekisouAnimator.Play(_inHash);
			}
		}

		[Button(null, EButtonEnableMode.Always)]
		public void GekisouOut()
		{
			if (!(_asset == null))
			{
				_asset.GekisouAnimator.Play(_outHash);
			}
		}

		public void Pause()
		{
			_asset.GekisouAnimator.speed = 0f;
			if (_hasVideo)
			{
				_asset.BackgroundVideoImage.Pause();
			}
			ReadOnlySpan<ParticleSystem> pauseTargetParticleSystems = _asset.PauseTargetParticleSystems;
			if (pauseTargetParticleSystems.Length < 1)
			{
				return;
			}
			int num = pauseTargetParticleSystems.Length;
			int num2 = 0;
			while (true)
			{
				pauseTargetParticleSystems[num2].Pause();
				if (num == 1)
				{
					break;
				}
				num2++;
				num += -1;
			}
		}

		public void Resume()
		{
			_asset.GekisouAnimator.speed = 1f;
			if (_hasVideo)
			{
				_asset.BackgroundVideoImage.Resume();
			}
			ReadOnlySpan<ParticleSystem> pauseTargetParticleSystems = _asset.PauseTargetParticleSystems;
			if (pauseTargetParticleSystems.Length < 1)
			{
				return;
			}
			int num = pauseTargetParticleSystems.Length;
			int num2 = 0;
			while (true)
			{
				pauseTargetParticleSystems[num2].Play();
				if (num == 1)
				{
					break;
				}
				num2++;
				num += -1;
			}
		}

		private void OnGekisouInAnimationFinished()
		{
			_onGekisouInAnimationFinished?.Invoke();
		}
	}
}
