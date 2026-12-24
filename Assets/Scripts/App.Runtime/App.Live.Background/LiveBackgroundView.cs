using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Live;
using NaughtyAttributes;
using SiriusAsset;
using UnityEngine;
using ZLinq;

namespace App.Live.Background
{
	public class LiveBackgroundView : MonoBehaviour
	{
		[SerializeField]
		private Animator _animator;

		[SerializeField]
		private string _hideAnimationClipName;

		[SerializeField]
		private string _defaultAnimationClipName;

		[SerializeField]
		private LiveBackgroundCharacter[] _characters;

		[SerializeField]
		private LiveBackgroundTimelineDirector _timelineDirector;

		[SerializeField]
		private LiveBackgroundTimelineDirector _finishTimelineDirector;

		[SerializeField]
		private LiveBackgroundCameraController _cameraController;

		[SerializeField]
		private LiveBackgroundTimelineAsset _timelineAsset;

		[SerializeField]
		private LiveBackgroundTimelineAsset _finishTimelineAsset;

		[SerializeField]
		private LiveBackgroundTimelineAsset _tutorialTimelineAsset;

		[SerializeField]
		private LiveBackgroundMonitor _monitor;

		[SerializeField]
		private GameObject _liveSrageRoot;

		[SerializeField]
		private LiveStageAsset _liveStage;

		[SerializeField]
		private LiveBackgroundPenlights _penlightsView;

		[SerializeField]
		private LiveBackgroundLightController _lightController;

		[SerializeField]
		private LiveLetterboxView _letterboxView;

		[SerializeField]
		private CanvasGroup _backgroundShadowCanvasGroup;

		[SerializeField]
		private bool _enableAmbientColor;

		[SerializeField]
		private bool _useDefaultLiveStage;

		[SerializeField]
		private Live2DModelRenderTextureCreator _live2DModelRenderTextureCreator;

		[SerializeField]
		private Animator[] _timelineAnimators;

		[SerializeField]
		private AmbientColorController _ambientColorController;

		private bool _isTestPlay;

		private GameObject _stageBlinkLightInstance;

		private float _currentTime;

		private bool _preEnableAmbientColor;

		private bool _isLightWeightMode;

		private float _hideBackgroundStartTime = -1f;

		public LiveBackgroundCameraController CameraController => _cameraController;

		public LiveBackgroundMonitor Monitor => _monitor;

		public Live2DModelRenderTextureCreator Live2DModelRenderTextureCreator => _live2DModelRenderTextureCreator;

		public LiveBackgroundLightController LightController => _lightController;

		public LiveBackgroundCharacter[] Characters => _characters;

		public LiveBackgroundTimelineAsset FinishTimelineAsset => _finishTimelineAsset;

		public LiveBackgroundTimelineAsset TutorialTimelineAsset => _tutorialTimelineAsset;

		public LiveBackgroundPenlights PenlightView => _penlightsView;

		public LiveLetterboxView LetterboxView => _letterboxView;

		public LiveStageAsset LiveStage => _liveStage;

		public void Initialize(Camera liveMainCamera, ILiveResourceContainer resourceContainer, float bgRenderTextureScale = 1f, int cameraFPS = 30, bool isLightMode = false)
		{
			_isLightWeightMode = isLightMode;
			InitializeComponentState();
			if (!isLightMode)
			{
				_animator.Play(_defaultAnimationClipName, 0, 0f);
			}
		}

		private void InitializeComponentState()
		{
			Animator[] timelineAnimators = _timelineAnimators;
			if (timelineAnimators.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				timelineAnimators[(nint)num].runtimeAnimatorController = null;
				if (num2 + 1 >= timelineAnimators.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		public void Setup(ILiveResourceContainer resourceContainer)
		{
			if (!_useDefaultLiveStage)
			{
				GameObject liveStage = resourceContainer.LiveStage;
				if (_liveStage != null && _liveStage.gameObject != liveStage)
				{
					UnityEngine.Object.Destroy(_liveStage.gameObject);
				}
				liveStage.transform.SetParent(_liveSrageRoot.transform, worldPositionStays: false);
				liveStage.SetActiveFast(active: true);
				_liveStage = liveStage.GetComponent<LiveStageAsset>();
			}
			SetupStageBlinkLight(resourceContainer);
			ApplyAmbientColor(_enableAmbientColor, _ambientColorController);
		}

		private void SetupStageBlinkLight(ILiveResourceContainer resourceContainer)
		{
			GameObject stageBlinkLight = resourceContainer.StageBlinkLight;
			if (!(stageBlinkLight == null))
			{
				if (_stageBlinkLightInstance != null && _stageBlinkLightInstance != stageBlinkLight)
				{
					UnityEngine.Object.Destroy(_stageBlinkLightInstance);
				}
				_stageBlinkLightInstance = stageBlinkLight;
				_stageBlinkLightInstance.transform.SetParent(_lightController.transform, worldPositionStays: false);
				_stageBlinkLightInstance.SetActiveFast(active: true);
				GameObject stageBlinkLightInstance = _stageBlinkLightInstance;
				_lightController.SetBlinkLightView(stageBlinkLightInstance.GetComponent<BlinkLightView>());
			}
		}

		public void StateInitialize()
		{
			if (!_isLightWeightMode)
			{
				InitializeComponentState();
				ResetAmbientColor();
				_animator.Play(_defaultAnimationClipName, 0, 0f);
				_hideBackgroundStartTime = -1f;
			}
		}

		public void PlayHideBackground()
		{
			_animator.Play(_hideAnimationClipName, 0, 0f);
			_hideBackgroundStartTime = Time.time;
		}

		public bool IsFinishedHideBackground()
		{
			if (!(_hideBackgroundStartTime < 0f))
			{
				AnimatorStateInfo currentAnimatorStateInfo = _animator.GetCurrentAnimatorStateInfo(0);
				if (currentAnimatorStateInfo.IsName(_hideAnimationClipName))
				{
					return currentAnimatorStateInfo.normalizedTime >= 1f;
				}
				return Time.time - _hideBackgroundStartTime > 0.1f;
			}
			return false;
		}

		public void SetBackgroundBrightness(float alpha)
		{
			if (!(_backgroundShadowCanvasGroup == null))
			{
				_backgroundShadowCanvasGroup.alpha = 1f - alpha;
			}
		}

		[Button(null, EButtonEnableMode.Always)]
		public void ApplyAmbientColor()
		{
			ApplyAmbientColor(_enableAmbientColor, _ambientColorController);
		}

		private void ApplyAmbientColor(bool isOn, AmbientColorController ambientColorController)
		{
			if (ambientColorController is null)
			{
				throw new NullReferenceException();
			}
			if (isOn)
			{
				LiveStageAsset liveStage = _liveStage;
				Color ambientStageColor = ambientColorController.AmbientStageColor;
				Color ambientCharacterColor = ambientColorController.AmbientCharacterColor;
				liveStage.SetAmbientColor(ambientStageColor);
				LiveBackgroundCharacter[] characters = _characters;
				if (characters.Length >= 1)
				{
					long num = 0L;
					int num2 = 0;
					while (true)
					{
						characters[(nint)num].SetAmbientColor(ambientCharacterColor);
						if (num2 + 1 >= characters.Length)
						{
							break;
						}
						num++;
						num2++;
					}
				}
				_preEnableAmbientColor = isOn;
				return;
			}
			if (!_preEnableAmbientColor)
			{
				_preEnableAmbientColor = isOn;
				return;
			}
			_liveStage.SetAmbientColor(new Color
			{
				r = 1f,
				g = 1f,
				b = 1f,
				a = 1f
			});
			LiveBackgroundCharacter[] characters2 = _characters;
			if (characters2.Length < 1)
			{
				_preEnableAmbientColor = isOn;
				return;
			}
			long num3 = 0L;
			int num4 = 0;
			while (true)
			{
				characters2[(nint)num3].SetAmbientColor(new Color
				{
					r = 1f,
					g = 1f,
					b = 1f,
					a = 1f
				});
				if (num4 + 1 >= characters2.Length)
				{
					break;
				}
				num3++;
				num4++;
			}
			_preEnableAmbientColor = isOn;
		}

		private void ResetAmbientColor()
		{
			LiveStageAsset liveStage = _liveStage;
			_preEnableAmbientColor = false;
			liveStage.SetAmbientColor(new Color
			{
				r = 1f,
				g = 1f,
				b = 1f,
				a = 1f
			});
			LiveBackgroundCharacter[] characters = _characters;
			if (characters.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				characters[(nint)num].SetAmbientColor(new Color
				{
					r = 1f,
					g = 1f,
					b = 1f,
					a = 1f
				});
				if (num2 + 1 >= characters.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		public ICharacterCameraAnchors GetCharacterCameraAnchors(int memberIndex)
		{
			if ((uint)memberIndex >> 31 << 31 == 0)
			{
				LiveBackgroundCharacter[] characters = _characters;
				if (characters.Length <= memberIndex)
				{
					return null;
				}
				return characters[memberIndex].Anchors;
			}
			return null;
		}

		public void Clear()
		{
			if (!_isLightWeightMode)
			{
				if (_timelineDirector != null)
				{
					UnityEngine.Object.Destroy(_timelineDirector.gameObject);
					_timelineDirector = null;
				}
				if (_finishTimelineDirector != null)
				{
					UnityEngine.Object.Destroy(_finishTimelineDirector.gameObject);
					_finishTimelineDirector = null;
				}
			}
		}

		public UniTask RenderOneFrame(CancellationToken cancellationToken)
		{
			return UniTask.WaitUntil(_characters, (LiveBackgroundCharacter[] characters) => characters.AsValueEnumerable().All((LiveBackgroundCharacter x) => x.IsReady), PlayerLoopTiming.Update, cancellationToken);
		}

		private void Update()
		{
			if (_isTestPlay)
			{
				_currentTime += Time.deltaTime;
			}
		}
	}
}
