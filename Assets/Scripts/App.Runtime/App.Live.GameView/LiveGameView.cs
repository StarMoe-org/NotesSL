using System;
using System.Collections.Generic;
using App.LiveBase;
using Cpp2CS;
using FTLiveSimulator;
using Fwk.Rendering;
using Fwk.Utility;
using SiriusAsset;
using SiriusAsset.Live;
using UnityEngine;
using UnityEngine.Rendering;

namespace App.Live.GameView
{
	public class LiveGameView : MonoBehaviour, ILivePausable
	{
		[SerializeField]
		private Camera _camera;

		[SerializeField]
		private Camera _effectCamera;

		[SerializeField]
		private RenderTexture _inGameRenderTexture;

		[SerializeField]
		private RenderTexture _effectRenderTexture;

		[SerializeField]
		private LiveSelfRenderCamera _effectSelfCamera;

		private Volume _cachedEffectVolume;

		[SerializeField]
		private LiveLaneView _laneView;

		[SerializeField]
		private LiveAllNoteView _allNoteView;

		[SerializeField]
		private LiveLaneEffectView _laneEffectView;

		[SerializeField]
		private LiveAllNoteEffectView _noteEffectView;

		private static readonly string _defaultLaneClipName = "live_game_view_default";

		private static readonly int _defaultLaneClipHash = Animator.StringToHash(_defaultLaneClipName);

		[SerializeField]
		private Animator _rootAnimator;

		private IReadOnlyLaneViewSettings _laneViewSettings;

		private Vector2 _spawnPoint2d;

		public Camera InGameCamera => _camera;

		public LiveAllNoteView AllNoteView => _allNoteView;

		public RenderTexture InGameRenderTexture => _inGameRenderTexture;

		public RenderTexture EffectRenderTexture => _effectRenderTexture;

		public IReadOnlyLiveNoteJudgementRoot JudgementRoot2D { get; private set; }

		public IReadOnlyLiveNoteJudgementRoot NoteJudgementRoot3D => _laneView.NoteJudgementRoot3D;

		public Volume EffectVolume
		{
			get
			{
				if (!(_cachedEffectVolume != null))
				{
					if (_effectCamera == null)
					{
						return null;
					}
					_cachedEffectVolume = _effectCamera.GetComponent<Volume>();
					return _cachedEffectVolume;
				}
				return _cachedEffectVolume;
			}
		}

		public VolumeProfile EffectVolumeProfile
		{
			get
			{
				if (!(EffectVolume != null))
				{
					return null;
				}
				return EffectVolume.sharedProfile;
			}
		}

		private void OnDestroy()
		{
			if ((bool)_effectRenderTexture)
			{
				UnityEngine.Object.Destroy(_effectRenderTexture);
			}
			if ((bool)_inGameRenderTexture)
			{
				UnityEngine.Object.Destroy(_inGameRenderTexture);
			}
		}

		public void ReserveTapAreaFadeIn()
		{
			_laneView.ReserveTapAreaFadeIn();
		}

		public void SetActive(bool isActive)
		{
			gameObject.SetActive(isActive);
		}

		public void FullInitialize(int laneCount, IReadOnlyLiveViewSettings liveViewSettings, IReadOnlyLaneViewSettings laneViewSettings, IReadOnlyNoteSettings noteSettings, IReadOnlyJudgementAreaOffsetSettings judgementAreaOffsetSettings, Sprite laneBgSprite, Sprite tapAreaSprite, LiveNoteSkinAsset noteSkinAsset, LiveNoteEffectAssetSettings noteEffectAssetSettings, LiveLaneEffectAssetSettings laneEffectAssetSettings, Texture outSideLineTexture, IReadOnlyLiveMusicScore musicScore, IJudgementAreaOffsetProvider judgementAreaOffsetProvider, bool isLightweightMode = false, ILiveQualitySetting qualitySetting = null, int renderTextureWidth = -1, int renderTextureHeight = -1, bool useSelfRenderCamera = true, int notePoolMaxInitCapacity = -1)
		{
			if (_inGameRenderTexture != null)
			{
				_camera.targetTexture = null;
				_inGameRenderTexture.Release();
				UnityEngine.Object.Destroy(_inGameRenderTexture);
				_inGameRenderTexture = null;
			}
			if (_effectRenderTexture != null)
			{
				_effectCamera.targetTexture = null;
				_effectRenderTexture.Release();
				UnityEngine.Object.Destroy(_effectRenderTexture);
				_effectRenderTexture = null;
			}
			int num = ((renderTextureWidth <= 0) ? Screen.width : renderTextureWidth);
			int num2 = ((renderTextureHeight <= 0) ? Screen.height : renderTextureHeight);
			_effectSelfCamera.SetRenderFrame(60);
			_effectSelfCamera.SetActive(useSelfRenderCamera);
			float fieldOfView = CalcVerticalFovKeepingHorizontal(54f, 1.7777778f, (!((float)num / (float)num2 > 1.7777778f)) ? ((float)num / (float)num2) : 1.7777778f);
			_camera.fieldOfView = fieldOfView;
			_effectCamera.fieldOfView = fieldOfView;
			Vector2 noteSpawnPosition = LiveViewUtility.GetNoteSpawnPosition(laneViewSettings.LaneBaseVertices);
			float num3 = MathUtility.EarlyFloatLerp(-0.05f, 0.05f, laneViewSettings.LaneJudgementPosOffset);
			LiveNoteViewJudgementRoot2D judgementRoot2D = (LiveNoteViewJudgementRoot2D)(JudgementRoot2D = new LiveNoteViewJudgementRoot2D(judgementPositions: laneViewSettings.JudgementPositions, spawnPosition: new Vector3
			{
				x = noteSpawnPosition.x,
				y = noteSpawnPosition.y
			}, offsetProgress: num3));
			_laneViewSettings = laneViewSettings;
			_spawnPoint2d = noteSpawnPosition;
			_laneView.Initialize(laneCount, liveViewSettings.LaneSplitCountType, liveViewSettings.LaneLineAlpha, outSideLineTexture, laneViewSettings.JudgementScreenBottomPosition, liveViewSettings.NoteStartPosition);
			_laneView.SerTapAreaSprite(tapAreaSprite);
			_laneView.SetBGAlpha(liveViewSettings.LaneBaseAlpha);
			_laneView.SetBGSprite(laneBgSprite);
			LiveLaneView laneView = _laneView;
			_allNoteView.FullInitialize(liveViewSettings, laneViewSettings, noteSettings, laneView.NoteJudgementRoot3D, judgementAreaOffsetSettings, noteSpawnPosition, num3, judgementRoot2D, noteSkinAsset, musicScore, judgementAreaOffsetProvider, notePoolMaxInitCapacity);
			_laneEffectView.FullInitialize(laneEffectAssetSettings);
			_noteEffectView.FullInitialize(noteEffectAssetSettings);
			_inGameRenderTexture = new RenderTexture(num, num2, 0, RenderTextureFormat.ARGB32);
			_inGameRenderTexture.depthStencilFormat = CameraTargetDepth.Format;
			_inGameRenderTexture.name = "LiveGameView_InGame";
			_camera.targetTexture = _inGameRenderTexture;
			bool flag = _inGameRenderTexture.Create();
			ClearRenderTexture(_inGameRenderTexture);
			float num4 = qualitySetting?.EffectRenderingScale ?? 0.5f;
			int width;
			if ((float)Math.Floor(num4 * (float)num) == float.PositiveInfinity)
			{
				width = int.MinValue;
			}
			else
			{
				float num5 = (float)Math.Floor(num4 * (float)num);
				width = ((num5 == num5) ? ((!(num5 < 2.1474836E+09f)) ? int.MaxValue : ((num5 > -2.1474836E+09f) ? ((int)num5) : int.MinValue)) : 0);
			}
			int height;
			if ((float)Math.Floor(num4 * (float)num2) == float.PositiveInfinity)
			{
				height = int.MinValue;
			}
			else
			{
				float num6 = (float)Math.Floor(num4 * (float)num2);
				height = ((num6 == num6) ? ((!(num6 < 2.1474836E+09f)) ? int.MaxValue : ((num6 > -2.1474836E+09f) ? ((int)num6) : int.MinValue)) : 0);
			}
			RenderTexture renderTexture = new RenderTexture(width, height, 0, RenderTextureFormat.RGB111110Float);
			renderTexture.name = "LiveGameView_Effect";
			renderTexture.useDynamicScale = false;
			renderTexture.depthStencilFormat = CameraTargetDepth.Format;
			_effectRenderTexture = renderTexture;
			_effectCamera.allowDynamicResolution = false;
			_effectCamera.targetTexture = _effectRenderTexture;
			bool flag2 = _effectRenderTexture.Create();
			ClearRenderTexture(_effectRenderTexture);
			StateInitialize();
		}

		public void StateInitialize()
		{
			_allNoteView.StateInitialize();
			_noteEffectView.StateInitialize();
			_laneEffectView.StateInitialize();
			if (_rootAnimator != null)
			{
				_rootAnimator.Play(_defaultLaneClipHash, 0, 0f);
			}
		}

		public void SkipLaneAnimation()
		{
			if (_rootAnimator != null)
			{
				_rootAnimator.Play(_defaultLaneClipHash, 0, 1f);
			}
		}

		public void Pause()
		{
			_allNoteView.Pause();
			_laneEffectView.Pause();
			_noteEffectView.Pause();
		}

		public void Resume()
		{
			_allNoteView.Resume();
			_laneEffectView.Resume();
			_noteEffectView.Resume();
		}

		public void UpdateFrame(IReadOnlyLiveFrameResult liveFrameResult = null)
		{
			_effectSelfCamera.ManualUpdate();
			if (liveFrameResult != null)
			{
				_allNoteView.UpdateNoteView(liveFrameResult);
				_laneEffectView.UpdateFrame(liveFrameResult);
				_noteEffectView.UpdateFrame(liveFrameResult);
			}
		}

		private static void ClearRenderTexture(RenderTexture rt)
		{
			RenderTexture active = RenderTexture.active;
			RenderTexture.active = rt;
			GL.Clear(clearDepth: true, clearColor: true, default);
			RenderTexture.active = active;
		}

		private static float CalcVerticalFovKeepingHorizontal(float verticalFovRefDeg, float aspectRef, float aspectNow)
		{
			float num = NativeImports.atanf(NativeImports.tanf(verticalFovRefDeg * (MathF.PI / 180f) * 0.5f) * aspectRef);
			float num2 = NativeImports.atanf(NativeImports.tanf((num + num) * 0.5f) / aspectNow);
			return (num2 + num2) * 57.29578f;
		}
	}
}
