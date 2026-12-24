using System;
using System.Collections.Generic;
using System.Threading;
using CriWare;
using Cysharp.Threading.Tasks;
using Fwk.Generic;
using Live2D.Cubism.Core;
using Live2D.Cubism.Framework;
using Live2D.Cubism.Framework.Expression;
using Live2D.Cubism.Framework.HarmonicMotion;
using Live2D.Cubism.Framework.Motion;
using Live2D.Cubism.Framework.MotionFade;
using Live2D.Cubism.Framework.MouthMovement;
using Live2D.Cubism.Framework.Physics;
using Live2D.Cubism.Rendering;
using Live2D.Cubism.Rendering.Masking;
using Live2D.CubismMotionSyncPlugin.Framework;
using Live2D.CubismMotionSyncPlugin.Framework.Processor.CRI;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering;

namespace Live2DAnimation
{
	public class Live2DCharacter : MonoBehaviour
	{
		private enum WarmupState
		{
			None,
			Warmup,
			AllowUpdate,
			AllCompleted
		}

		public string DefaultMotionName;

		public string DefaultExpressionName;

		public Vector3 BasePosition;

		public float BaseScale = 1f;

		[SerializeField]
		[Header("モーションデータのリスト")]
		private List<AnimationClip> _motionList = new List<AnimationClip>();

		[SerializeField]
		[Header("表情名のリスト")]
		private List<string> _expressionList = new List<string>();

		[SerializeField]
		[Header("リムライトが有効か")]
		private bool _isRimLightEnabled;

		[SerializeField]
		[Header("リムライトの強度")]
		[Range(0f, 1f)]
		private float _rimLightIntensity = 0.2f;

		[SerializeField]
		[Header("リムライトのしきい値")]
		[Range(0f, 1f)]
		private float _rimLightThreshold = 0.9f;

		[SerializeField]
		[Header("リムライトの滑らかさ")]
		[Range(0f, 1f)]
		private float _rimLightSmoothness = 0.05f;

		private float _shadowIntensity;

		private readonly Dictionary<string, AnimationClip> _motionDataMap = new Dictionary<string, AnimationClip>();

		private readonly Dictionary<string, int> _expressionDataMap = new Dictionary<string, int>();

		private readonly HashSet<string> _expressionResetParameterIds = new HashSet<string>();

		private CubismParameter _angleXParameter;

		private CubismParameter _bodyAngleXParameter;

		private CubismParameter _bodyAngleXAddParameter;

		private CubismParameter _lookXParameter;

		private CubismParameter _lookYParameter;

		private CubismParameter _mouthOpenYParameter;

		private CubismParameter _mouthFormParameter;

		private CubismModel _model;

		private CubismRenderController _renderController;

		private CubismUpdateController _updateController;

		private CubismAutoEyeBlinkInput _autoEyeBlinkInput;

		private CubismEyeBlinkController _eyeBlinkController;

		private CubismMouthController _mouthController;

		private CubismMotionController _motionController;

		private CubismExpressionController _expressionController;

		private CubismHarmonicMotionController _harmonicMotionController;

		private Live2DParameterLoopController _parameterLoopController;

		private CubismPhysicsController _physicsController;

		private CubismMaskController _maskController;

		private CubismParameterStore _parameterStore;

		private float[] _composedParameterValues;

		private float[] _composedPartOpacities;

		private bool _usesExternalMaskTexture;

		private Transform _anchorHead;

		private Transform _anchorStomach;

		private GameObject[] _childrenGameObjects;

		private Live2DLipSyncController _lipSyncController;

		private bool _ignoreAllUpdate;

		private bool _hasWarnedMissingMaskController;

		private bool _hasWarnedMissingModel;

		private bool _isShowing;

		private bool _isPausing;

		private bool _hasPendingMotion;

		private string _pendingMotionName;

		private float _pendingMotionFadeInTime;

		private bool _pendingMotionEndPose;

		private bool _hasPendingExpression;

		private string _pendingExpressionName;

		private float _pendingExpressionFadeInTime;

		private bool _hasPendingParameterLoop;

		private string _pendingParameterLoopMotionName;

		private float _pendingParameterLoopFadeTime;

		private bool _isAutoEyeBlinking = true;

		private bool _isEyeBlinkStopped;

		private bool _wasAutoEyeBlinkingBeforeStop = true;

		private float _eyeBlinkStopStartOpening;

		private float _eyeBlinkStopElapsedTime;

		private float _eyeBlinkStopDuration;

		private CubismParameter[] _eyeBlinkStopNeutralizeTargets;

		private bool _isCurrentMotionDefault;

		private string _defaultFadeMotionName;

		private bool _playingHarmonicMotion;

		private float _angleX;

		private float _bodyAngleX;

		private bool _isLookEnabled;

		private float _lookX;

		private float _lookY;

		private float _motionSpeed = 1f;

		private bool _isKilled;

		private WarmupState _warmupState;

		private bool _forceUpdateScheduledThisFrame;

		private bool _isOverrideRotate;

		internal bool _isAdditiveOverrideRotate;

		private bool _isLightingEnabled;

		private bool _disableLightingForMultiplyBlendDrawables;

		internal float _appliedAdditiveAngleX;

		internal float _appliedAdditiveBodyAngleX;

		private ILive2DUpdateScheduler _updateScheduler;

		public CubismMotionController MotionController => _motionController;

		private bool ExistsPhysicsController => _physicsController != null;

		private Live2DCharacterProfiler _profiler = new Live2DCharacterProfiler();

		public bool IsInitialized { get; private set; }

		public int InstanceId => gameObject.GetInstanceID();

		public bool IsIgnoringAllUpdate => _ignoreAllUpdate;

		public CubismRenderController GetRenderController => _renderController;

		private void Awake()
		{
			_model = GetComponent<CubismModel>();
			_renderController = GetComponent<CubismRenderController>();
			_updateController = GetComponent<CubismUpdateController>();
			_autoEyeBlinkInput = GetComponent<CubismAutoEyeBlinkInput>();
			_mouthController = GetComponent<CubismMouthController>();
			_motionController = GetComponent<CubismMotionController>();
			_expressionController = GetComponent<CubismExpressionController>();
			_harmonicMotionController = GetComponent<CubismHarmonicMotionController>();
			_parameterStore = GetComponent<CubismParameterStore>();
			_parameterLoopController = GetComponent<Live2DParameterLoopController>();
			if (_parameterLoopController == null)
			{
				_parameterLoopController = gameObject.AddComponent<Live2DParameterLoopController>();
			}
			_physicsController = GetComponent<CubismPhysicsController>();
			_maskController = GetComponent<CubismMaskController>();
			_eyeBlinkController = GetComponent<CubismEyeBlinkController>();
			if (TryGetComponent<CubismMotionSyncCriProcessor>(out var component))
			{
				Live2DMotionSyncCriAudioInput live2DMotionSyncCriAudioInput = GetComponent<Live2DMotionSyncCriAudioInput>();
				if (live2DMotionSyncCriAudioInput == null)
				{
					live2DMotionSyncCriAudioInput = gameObject.AddComponent<Live2DMotionSyncCriAudioInput>();
				}
				component.MotionSyncAudioInput = live2DMotionSyncCriAudioInput;
			}
		}

		public void Kill()
		{
			if (_isKilled)
			{
				return;
			}
			_isKilled = true;
			try
			{
				DisableMaskController();
				ReleaseMaskRenderTextures();
				_lipSyncController?.Kill();
				_lipSyncController = null;
				_parameterLoopController.StopImmediately();
				ClearEyeBlinkStopOverride();
				Dictionary<string, AnimationClip> motionDataMap = _motionDataMap;
				_isCurrentMotionDefault = false;
				motionDataMap.Clear();
				_expressionDataMap.Clear();
				_motionController.AnimationEndHandler = null;
			}
			finally
			{
				_updateScheduler?.Unregister(this);
			}
		}

		private void DisableMaskController()
		{
			if (_maskController != null && _maskController.enabled)
			{
				_maskController.enabled = false;
			}
		}

		private void ReleaseMaskRenderTextures()
		{
			if (_usesExternalMaskTexture || _maskController == null)
			{
				return;
			}
			CubismMaskTexture maskTexture = _maskController.MaskTexture;
			if (maskTexture == null)
			{
				return;
			}
			maskTexture.ShouldUpdateThisFrame = false;
			RenderTexture[] renderTextures = maskTexture.RenderTextures;
			if (renderTextures != null)
			{
				if (renderTextures.Length < 1)
				{
					maskTexture.DeleteRenderTexture();
					return;
				}
				long num = 0L;
				while (true)
				{
					ReleaseRenderTexture(renderTextures[(nint)num]);
					renderTextures[(nint)num] = null;
					if (num + 1L >= renderTextures.Length)
					{
						break;
					}
					num++;
				}
				maskTexture.DeleteRenderTexture();
			}
			else
			{
				maskTexture.DeleteRenderTexture();
			}
		}

		private static void ReleaseRenderTexture(RenderTexture renderTexture)
		{
			if (!(renderTexture == null))
			{
				if (renderTexture.IsCreated())
				{
					renderTexture.Release();
				}
				if (Application.isPlaying)
				{
					UnityEngine.Object.Destroy(renderTexture);
				}
				else
				{
					UnityEngine.Object.DestroyImmediate(renderTexture);
				}
			}
		}

		public void Init(Live2DMaterialType materialType = Live2DMaterialType.Default)
		{
			if (IsInitialized)
			{
				return;
			}
			SetRendererMaterial(initialize: true, materialType);
			SetRimLightEnabled(_isRimLightEnabled);
			SetRimLightIntensity(_rimLightIntensity);
			SetRimLightThreshold(_rimLightThreshold);
			SetRimLightSmoothness(_rimLightSmoothness);
			SetShadowIntensity(_shadowIntensity);
			Transform transform = _model.transform;
			SetLocalPosition(BasePosition);
			ApplyBaseScale();
			transform.localRotation = Quaternion.identity;
			_renderController.SortingMode = CubismSortingMode.BackToFrontOrder;
			_anchorHead = transform.Find("Anchors/Head");
			_anchorStomach = transform.Find("Anchors/Stomach");
			Transform[] componentsInChildrenWithoutSelf = _model.gameObject.GetComponentsInChildrenWithoutSelf<Transform>();
			_childrenGameObjects = new GameObject[componentsInChildrenWithoutSelf.Length];
			int num = componentsInChildrenWithoutSelf.Length;
			if (num >= 1)
			{
				int num2 = 0;
				long num3 = 0L;
				while (true)
				{
					if ((uint)num2 >= (uint)num)
					{
						throw new IndexOutOfRangeException();
					}
					Transform transform2 = componentsInChildrenWithoutSelf[(nint)num3];
					GameObject[] childrenGameObjects = _childrenGameObjects;
					GameObject gameObject = transform2.gameObject;
					if ((uint)num2 >= (uint)childrenGameObjects.Length)
					{
						throw new IndexOutOfRangeException();
					}
					childrenGameObjects[(nint)num3] = gameObject;
					num = componentsInChildrenWithoutSelf.Length;
					if (num2 + 1 >= num)
					{
						break;
					}
					num2++;
					num3++;
				}
			}
			_parameterLoopController.Initialize(_model, GetComponent<CubismFadeController>()?.CubismFadeMotionList, _parameterStore);
			AdvLipSyncLateApplier advLipSyncLateApplier = _model.gameObject.GetComponent<AdvLipSyncLateApplier>();
			if (advLipSyncLateApplier == null)
			{
				advLipSyncLateApplier = _model.gameObject.AddComponent<AdvLipSyncLateApplier>();
			}
			advLipSyncLateApplier.Setup(ApplyAdvLipSyncBeforePhysics);
			EyeBlinkStopNeutralizer eyeBlinkStopNeutralizer = _model.gameObject.GetComponent<EyeBlinkStopNeutralizer>();
			if (eyeBlinkStopNeutralizer == null)
			{
				eyeBlinkStopNeutralizer = _model.gameObject.AddComponent<EyeBlinkStopNeutralizer>();
			}
			eyeBlinkStopNeutralizer.Setup(NeutralizeDefaultMotionEyeBlink);
			_updateController.Refresh();
			_updateController.Init();
			_lipSyncController = new Live2DLipSyncController(_mouthController);
			if (TryGetComponent<CubismMotionSyncController>(out var component))
			{
				_lipSyncController.SetMotionSyncController(component);
			}
			foreach (AnimationClip motion in _motionList)
			{
				_motionDataMap.Add(motion.name, motion);
			}
			List<string>.Enumerator enumerator2 = _expressionList.GetEnumerator();
			int num4 = 0;
			try
			{
				while (enumerator2.MoveNext())
				{
					string current2 = enumerator2.Current;
					_expressionDataMap.Add(current2, num4);
					num4++;
				}
			}
			finally
			{
				enumerator2.Dispose();
			}
			_motionController.AnimationEndHandler = OnPlayMotionFinished;
			CubismParameter cubismParameter = _model.Parameters.FindById("ParamAngleX");
			if (cubismParameter != null)
			{
				_angleXParameter = cubismParameter;
			}
			CubismParameter cubismParameter2 = _model.Parameters.FindById("ParamBodyAngleX");
			if (cubismParameter2 != null)
			{
				_bodyAngleXParameter = cubismParameter2;
			}
			CubismParameter cubismParameter3 = _model.Parameters.FindById("ParamBodyAngleXAdd");
			if (cubismParameter3 != null)
			{
				_bodyAngleXAddParameter = cubismParameter3;
			}
			CubismParameter cubismParameter4 = _model.Parameters.FindById("ParamEyeBallX");
			if (cubismParameter4 != null)
			{
				_lookXParameter = cubismParameter4;
			}
			CubismParameter cubismParameter5 = _model.Parameters.FindById("ParamEyeBallY");
			if (cubismParameter5 != null)
			{
				_lookYParameter = cubismParameter5;
			}
			CubismParameter cubismParameter6 = _model.Parameters.FindById("ParamMouthOpenY");
			if (cubismParameter6 != null)
			{
				_mouthOpenYParameter = cubismParameter6;
			}
			CubismParameter cubismParameter7 = _model.Parameters.FindById("ParamMouthForm");
			if (cubismParameter7 != null)
			{
				_mouthFormParameter = cubismParameter7;
			}
			_lipSyncController.SetLipSyncPresentationProfile(ResolveAdvLipSyncPresentationProfile());
			RemoveMouthParametersExceptMouthOpenY();
			_isAutoEyeBlinking = _autoEyeBlinkInput.IsBlinking;
			_eyeBlinkStopNeutralizeTargets = CollectEyeBlinkStopNeutralizeTargets();
			_defaultFadeMotionName = DefaultMotionName + ".fade";
			SetBreathMotionEnabled(flag: true);
			CubismRenderController renderController = _renderController;
			renderController.OverwriteFlagForModelMultiplyColors = true;
			CubismRenderer[] renderers = renderController.Renderers;
			if (renderers.Length >= 1)
			{
				long num5 = 0L;
				int num6 = 0;
				while (true)
				{
					MeshRenderer meshRenderer = renderers[(nint)num5].MeshRenderer;
					meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
					meshRenderer.receiveShadows = false;
					meshRenderer.allowOcclusionWhenDynamic = false;
					if (num6 + 1 >= renderers.Length)
					{
						break;
					}
					num5++;
					num6++;
				}
				IsInitialized = true;
			}
			else
			{
				IsInitialized = true;
			}
		}

		public void EnsureMouthParameter()
		{
			if (!(_mouthOpenYParameter == null) && _mouthOpenYParameter.GetComponent<CubismMouthParameter>() == null)
			{
				CubismMouthParameter cubismMouthParameter = _mouthOpenYParameter.gameObject.AddComponent<CubismMouthParameter>();
				_mouthController.Refresh();
			}
		}

		private void RemoveMouthParametersExceptMouthOpenY()
		{
			CubismModel model = _model;
			if (model is null || model.Parameters == null)
			{
				return;
			}
			CubismModel model2 = _model;
			long num = 0L;
			bool flag = false;
			while (num < model2.Parameters.Length)
			{
				CubismParameter cubismParameter = _model.Parameters[(nint)num];
				if (!(cubismParameter == null) && !(cubismParameter.Id == "ParamMouthOpenY"))
				{
					CubismMouthParameter[] components = cubismParameter.GetComponents<CubismMouthParameter>();
					if (components.Length >= 1)
					{
						long num2 = 0L;
						while (true)
						{
							UnityEngine.Object.DestroyImmediate(components[(nint)num2]);
							if (num2 + 1L >= components.Length)
							{
								break;
							}
							num2++;
						}
						flag = true;
					}
				}
				model2 = _model;
				num++;
			}
			if (flag)
			{
				_mouthController.Refresh();
			}
		}

		private AdvLipSyncStaticProfile ResolveAdvLipSyncPresentationProfile()
		{
			CubismModel model = _model;
			int num;
			float value;
			float value2;
			int num2;
			if (model is not null)
			{
				if (model.Parameters == null)
				{
					num = 0;
					value = 1f;
					value2 = 1f;
					num2 = 0;
				}
				else
				{
					CubismModel model2 = _model;
					long num3 = 0L;
					int num4 = 0;
					while (num3 < model2.Parameters.Length)
					{
						bool flag = _model.Parameters[(nint)num3]?.GetComponent<CubismMouthParameter>() == null;
						model2 = _model;
						long num5 = num3 + 1L;
						num4 += ((!flag) ? 1 : 0) & 1;
						num3 = num5;
					}
					if (num4 + -1 < 1)
					{
						num = 0;
						value = 1f;
						value2 = 1f;
						num2 = 0;
					}
					else
					{
						num = 0;
						value = (float)(num4 + -1) * 0.08f + 1f;
						value2 = 1f / ((float)(num4 + -1) * 0.18f + 1f);
						num2 = 0;
					}
				}
			}
			else
			{
				num = 0;
				value = 1f;
				value2 = 1f;
				num2 = 0;
			}
			return new AdvLipSyncStaticProfile
			{
				OpenScale = BitConverter.Int32BitsToSingle(num | BitConverter.SingleToInt32Bits(value)),
				FormScale = BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits(value2) | num2),
				UseMouthForm = true
			};
		}

		private void SetRendererMaterial(bool initialize, Live2DMaterialType materialType)
		{
			if (_renderController.Renderers.Length == 0 || !SingletonBehaviour<Live2DMaterialProvider>.ExistsInstance())
			{
				return;
			}
			CubismRenderer[] renderers = _renderController.Renderers;
			if (renderers.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				CubismRenderer cubismRenderer = renderers[(nint)num];
				Material material = cubismRenderer.Material;
				if (!(material == null))
				{
					string text = material.name;
					if (text.EndsWith(" (Instance)"))
					{
						if (false)
						{
							throw new NullReferenceException();
						}
						text = text.Substring(0, text.Length - " (Instance)".Length);
					}
					if (SingletonBehaviour<Live2DMaterialProvider>.Instance.TryGetMaterial(text, materialType, out var material2))
					{
						if (cubismRenderer.Material != null && initialize)
						{
							UnityEngine.Object.Destroy(cubismRenderer.Material);
							cubismRenderer.Material = null;
						}
						cubismRenderer.Material = material2;
					}
				}
				if (num2 + 1 >= renderers.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public async UniTask Warmup(bool standby, CancellationToken token)
		{
			_warmupState = WarmupState.Warmup;
			Show();
			Idle();
			PlayExpression(DefaultExpressionName, -1f);
			if (ExistsPhysicsController)
			{
				StabilizeAndRebindPhysics();
			}
			int i = 0;
			int num = 0;
			while (num < 4)
			{
				await UniTask.Yield(PlayerLoopTiming.Update, token);
				OnUpdateInternal();
				await UniTask.Yield(PlayerLoopTiming.PostLateUpdate, token);
				OnLateUpdateInternal();
				int num2 = i;
				i = num2 + 1;
				num = num2 + 1;
			}
			await UniTask.DelayFrame(3, PlayerLoopTiming.Update, token);
			_warmupState = WarmupState.AllowUpdate;
			await UniTask.DelayFrame(3, PlayerLoopTiming.Update, token);
			if (!standby)
			{
				Hide();
			}
			_warmupState = WarmupState.AllCompleted;
		}

		private static void RebindCubismPhysicsParameterIndices(CubismPhysicsController physicsController)
		{
			if (physicsController is null)
			{
				return;
			}
			CubismPhysicsRig rig = physicsController.Rig;
			if (rig == null)
			{
				return;
			}
			CubismPhysicsSubRig[] subRigs = rig.SubRigs;
			if (subRigs == null)
			{
				return;
			}
			CubismParameter[] parameters = physicsController.Parameters;
			if (parameters == null)
			{
				return;
			}
			for (long num = 0L; num < subRigs.Length; num++)
			{
				CubismPhysicsSubRig cubismPhysicsSubRig = subRigs[(nint)num];
				if (cubismPhysicsSubRig != null)
				{
					CubismPhysicsInput[] input = cubismPhysicsSubRig.Input;
					if (input != null)
					{
						for (long num2 = 0L; num2 < input.Length; num2++)
						{
							CubismParameter cubismParameter = parameters.FindById(input[(nint)num2].SourceId);
							if (cubismParameter is null)
							{
								cubismParameter = cubismPhysicsSubRig.Input[(nint)num2].Source;
							}
							int num3 = Array.IndexOf(parameters, cubismParameter);
							input = cubismPhysicsSubRig.Input;
							if ((uint)num3 >> 31 << 31 == 0)
							{
								input[(nint)num2].Source = cubismParameter;
								input = cubismPhysicsSubRig.Input;
								input[(nint)num2].SourceIndex = num3;
							}
						}
					}
					CubismPhysicsOutput[] output = cubismPhysicsSubRig.Output;
					if (output != null)
					{
						for (long num4 = 0L; num4 < output.Length; num4++)
						{
							CubismParameter cubismParameter2 = parameters.FindById(output[(nint)num4].DestinationId);
							if (cubismParameter2 is null)
							{
								cubismParameter2 = cubismPhysicsSubRig.Output[(nint)num4].Destination;
							}
							int num5 = Array.IndexOf(parameters, cubismParameter2);
							output = cubismPhysicsSubRig.Output;
							if ((uint)num5 >> 31 << 31 == 0)
							{
								output[(nint)num4].Destination = cubismParameter2;
								output = cubismPhysicsSubRig.Output;
								output[(nint)num4].DestinationIndex = num5;
							}
						}
					}
				}
				subRigs = rig.SubRigs;
			}
		}

		public async UniTask WaitWarmup(CancellationToken token)
		{
			WarmupState warmupState = _warmupState;
			if (warmupState != WarmupState.None && warmupState != WarmupState.AllCompleted)
			{
				await UniTask.WaitUntil(() => _warmupState == WarmupState.AllCompleted, PlayerLoopTiming.Update, token);
			}
		}

		public void Show()
		{
			ShowRenderer();
			gameObject.SetActiveFast(active: true);
			ClearPauseState(resumeHarmonicMotion: true);
		}

		private void ShowRenderer()
		{
			GameObject[] childrenGameObjects = _childrenGameObjects;
			_isShowing = true;
			if (childrenGameObjects.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				childrenGameObjects[(nint)num].SetActiveFast(active: true);
				if (num + 1L >= childrenGameObjects.Length)
				{
					break;
				}
				num++;
			}
		}

		public void Hide()
		{
			ClearPauseState(resumeHarmonicMotion: false);
			_parameterLoopController.StopImmediately();
			ClearEyeBlinkStopOverride();
			_isCurrentMotionDefault = false;
			ResetExpressionParametersToDefault();
			FlushExpressionResetToDrawableState();
			HideRenderer();
			gameObject.SetActiveFast(active: false);
		}

		private void HideRenderer()
		{
			GameObject[] childrenGameObjects = _childrenGameObjects;
			_isShowing = false;
			if (childrenGameObjects.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				childrenGameObjects[(nint)num].SetActiveFast(active: false);
				if (num + 1L >= childrenGameObjects.Length)
				{
					break;
				}
				num++;
			}
		}

		public bool IsShowing()
		{
			return _isShowing;
		}

		public void SetIgnoreAllUpdate(bool ignore)
		{
			if (_ignoreAllUpdate == ignore)
			{
				return;
			}
			CubismMaskController maskController = _maskController;
			_ignoreAllUpdate = ignore;
			if (maskController == null)
			{
				WarnMissingMaskController("マスク更新の停止・再開");
			}
			else
			{
				_maskController.enabled = !ignore;
			}
			if (_model == null)
			{
				WarnMissingModel("全更新停止の切り替え");
				return;
			}
			if (ignore)
			{
				DeliverPendingDrawableData();
			}
			CubismModel model = _model;
			bool ignoreAllUpdate = _ignoreAllUpdate;
			model.IgnoreModelUpdate = ignore;
			if (!ignoreAllUpdate && _isShowing)
			{
				ForceUpdateNow();
				_model.OnUpdate();
				_maskController?.OnLateUpdate();
			}
		}

		private void WarnMissingMaskController(string context)
		{
			if (!_hasWarnedMissingMaskController)
			{
				_hasWarnedMissingMaskController = true;
				Debug.LogWarning("[Live2D] CubismMaskController が見つからないため、" + context + "をスキップします: " + gameObject.name, this);
			}
		}

		private void WarnMissingModel(string context)
		{
			if (!_hasWarnedMissingModel)
			{
				_hasWarnedMissingModel = true;
				Debug.LogWarning("[Live2D] CubismModel が見つからないため、" + context + "を適用できません: " + gameObject.name, this);
			}
		}

		public void SetDistributedUpdate(ILive2DUpdateScheduler updateScheduler)
		{
			if (_isKilled)
			{
				Debug.LogError("[Live2DCharacter] Kill 済みのキャラクターへ分散更新を設定しようとしました", this);
				return;
			}
			if (_updateScheduler != null)
			{
				DisableDistributedUpdate();
			}
			if (updateScheduler != null)
			{
				_updateScheduler = updateScheduler;
				updateScheduler.Register(this);
				return;
			}
			throw new ArgumentNullException("updateScheduler");
		}

		public void DisableDistributedUpdate()
		{
			_updateScheduler?.Unregister(this);
			_updateScheduler = null;
		}

		public bool OnUpdate()
		{
			if (!_ignoreAllUpdate)
			{
				if (_isPausing)
				{
					return false;
				}
				if (!_isShowing)
				{
					return false;
				}
				if ((uint)_warmupState < 2u)
				{
					return false;
				}
				_parameterLoopController.AdvanceTime(Time.deltaTime * _motionSpeed);
				AdvanceEyeBlinkStopTransition();
				ILive2DUpdateScheduler updateScheduler = _updateScheduler;
				if (updateScheduler != null)
				{
					if (!_forceUpdateScheduledThisFrame)
					{
						updateScheduler.Schedule();
						bool flag = _updateScheduler.IsScheduled(this);
						CubismModel model = _model;
						if (flag)
						{
							model.IgnoreModelUpdate = false;
							OnUpdateInternal();
							return true;
						}
						model.IgnoreModelUpdate = true;
						return false;
					}
					_model.IgnoreModelUpdate = false;
					OnUpdateInternal();
					return true;
				}
				_model.IgnoreModelUpdate = false;
				OnUpdateInternal();
				return true;
			}
			return false;
		}

		private void OnUpdateInternal()
		{
			if (_isOverrideRotate && _isAdditiveOverrideRotate)
			{
				RestoreAdditiveOverrideAngles();
			}
			using (_profiler.BeginSample(Live2DCharacterProfiler.Type.MotionControllerUpdate))
			{
				_motionController.OnUpdate();
			}
			using (_profiler.BeginSample(Live2DCharacterProfiler.Type.ModelUpdate))
			{
				_model.OnUpdate();
			}
			using (_profiler.BeginSample(Live2DCharacterProfiler.Type.LipSyncUpdate))
			{
				_lipSyncController.OnUpdate();
			}
		}

		public void OnLateUpdate()
		{
			if (_ignoreAllUpdate || _isPausing || !_isShowing || (uint)_warmupState < 2u)
			{
				return;
			}
			ILive2DUpdateScheduler updateScheduler = _updateScheduler;
			if (updateScheduler != null)
			{
				if (_forceUpdateScheduledThisFrame)
				{
					OnLateUpdateInternal();
				}
				else if (updateScheduler.IsScheduled(this))
				{
					OnLateUpdateInternal();
				}
			}
			else
			{
				OnLateUpdateInternal();
			}
		}

		public void ApplyCurrentStateImmediately()
		{
			if (!_ignoreAllUpdate && !_isPausing && _isShowing && (uint)_warmupState >= 2u)
			{
				OnUpdateInternal();
				ForceEvaluateMotionGraph();
				OnLateUpdateInternal();
				_model.ForceUpdateNow();
			}
		}

		public void ApplyStateAtMotionTime(float motionSeconds, bool showsResult = true)
		{
			if (!_ignoreAllUpdate && !_isPausing && _isShowing && (uint)_warmupState >= 2u)
			{
				SeekPlayingMotion(motionSeconds);
				ApplyCurrentStateImmediately();
				if (showsResult)
				{
					ApplyCurrentStateImmediately();
				}
			}
		}

		private void SeekMotionEndPose()
		{
			if (!_ignoreAllUpdate && !_isPausing && _isShowing && (uint)_warmupState >= 2u)
			{
				ApplyStateAtMotionTime(float.MaxValue, showsResult: false);
				StabilizePhysics();
				ApplyCurrentStateImmediately();
				ApplyCurrentStateImmediately();
				_autoEyeBlinkInput.IsBlinking = _isAutoEyeBlinking;
			}
		}

		public void StabilizePhysics()
		{
			if (ExistsPhysicsController)
			{
				_physicsController.Rig?.Evaluate(6f);
				StabilizeAndRebindPhysics();
			}
		}

		private void StabilizeAndRebindPhysics()
		{
			_physicsController.Stabilization();
			RebindCubismPhysicsParameterIndices(_physicsController);
		}

		private void SeekPlayingMotion(float motionSeconds)
		{
			if (motionSeconds <= 0f)
			{
				return;
			}
			CubismMotionController motionController = _motionController;
			if (motionController is null)
			{
				return;
			}
			CubismMotionLayer[] motionLayers = motionController.MotionLayers;
			if (motionLayers == null || motionLayers.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				CubismMotionLayer cubismMotionLayer = motionLayers[(nint)num];
				CubismMotionState cubismMotionState;
				AnimationClip animationClip;
				int num2;
				if (cubismMotionLayer != null)
				{
					cubismMotionState = cubismMotionLayer.MotionState;
					if (cubismMotionState != null)
					{
						animationClip = cubismMotionState.Clip;
						num2 = 0;
						goto IL_012f;
					}
				}
				animationClip = null;
				num2 = 1;
				cubismMotionState = null;
				IL_012f:
				if (!(animationClip == null))
				{
					if (num2 != 0)
					{
						throw new NullReferenceException();
					}
					if (cubismMotionState.ClipPlayable.IsValid())
					{
						float length = cubismMotionState.Clip.length;
						if (!(cubismMotionState.ClipPlayable.GetTime() >= (double)((!(length + -0.0001f > motionSeconds)) ? (length + -0.0001f) : motionSeconds)))
						{
							cubismMotionState.ClipPlayable.SetTime((!(length + -0.0001f > motionSeconds)) ? (length + -0.0001f) : motionSeconds);
							AdvanceMotionFadeElapsedTime(cubismMotionLayer, (!(length + -0.0001f > motionSeconds)) ? (length + -0.0001f) : motionSeconds);
						}
					}
				}
				if (num + 1L >= motionLayers.Length)
				{
					break;
				}
				num++;
			}
		}

		private static void AdvanceMotionFadeElapsedTime(CubismMotionLayer motionLayer, float motionSeconds)
		{
			List<CubismFadePlayingMotion> playingMotions = motionLayer.GetPlayingMotions();
			if (playingMotions == null)
			{
				return;
			}
			int count = playingMotions.Count;
			if (count >= 1)
			{
				CubismFadePlayingMotion cubismFadePlayingMotion = playingMotions[count + -1];
				float time = Time.time;
				if (!(time - motionSeconds / ((!(cubismFadePlayingMotion.Speed > 0f)) ? 1f : cubismFadePlayingMotion.Speed) >= cubismFadePlayingMotion.FadeInStartTime))
				{
					playingMotions[count + -1] = new CubismFadePlayingMotion
					{
						StartTime = cubismFadePlayingMotion.StartTime,
						EndTime = cubismFadePlayingMotion.EndTime,
						FadeInStartTime = time - motionSeconds / ((!(cubismFadePlayingMotion.Speed > 0f)) ? 1f : cubismFadePlayingMotion.Speed),
						Speed = cubismFadePlayingMotion.Speed,
						Motion = cubismFadePlayingMotion.Motion,
						IsLooping = cubismFadePlayingMotion.IsLooping,
						Weight = cubismFadePlayingMotion.Weight,
						FadeInTime = cubismFadePlayingMotion.FadeInTime,
						InstanceId = cubismFadePlayingMotion.InstanceId,
						IsAnimationEndEventInvoked = cubismFadePlayingMotion.IsAnimationEndEventInvoked
					};
				}
			}
		}

		private void ForceEvaluateMotionGraph()
		{
			if (!(_motionController == null))
			{
				PlayableGraph playableGraph = _motionController.PlayableGraph;
				if (playableGraph.IsValid())
				{
					playableGraph.Evaluate();
				}
			}
		}

		private void OnLateUpdateInternal()
		{
			_lipSyncController.OnPreUpdate();
			ApplyEyeBlinkStopOverride();
			using (_profiler.BeginSample(Live2DCharacterProfiler.Type.UpdateControllerLate))
			{
				_updateController.OnLateUpdate();
			}
			if (!_isPausing)
			{
				using (_profiler.BeginSample(Live2DCharacterProfiler.Type.AutoEyeBlinkLate))
				{
					_autoEyeBlinkInput.OnLateUpdate();
				}
				using (_profiler.BeginSample(Live2DCharacterProfiler.Type.LipSyncLate))
				{
					_lipSyncController.OnLateUpdate();
				}
			}
			using (_profiler.BeginSample(Live2DCharacterProfiler.Type.AnglesLate))
			{
				OnUpdateAngle();
			}
			using (_profiler.BeginSample(Live2DCharacterProfiler.Type.LoopLate))
			{
				OnUpdateLook();
			}
		}

		private void ApplyMotionSyncLipSyncPostProcess()
		{
			_lipSyncController.ApplyMotionSyncPostProcess(_mouthOpenYParameter, _mouthFormParameter);
		}

		private void ApplyAdvLipSyncBeforePhysics()
		{
			if (_lipSyncController == null || _isPausing)
			{
				return;
			}
			using (_profiler.BeginSample(Live2DCharacterProfiler.Type.LipSyncLate))
			{
				_lipSyncController.OnManagedLateUpdate();
				ApplyMotionSyncLipSyncPostProcess();
			}
		}

		private void AdvanceEyeBlinkStopTransition()
		{
			if (_isEyeBlinkStopped)
			{
				float eyeBlinkStopElapsedTime = _eyeBlinkStopElapsedTime;
				if (!(eyeBlinkStopElapsedTime >= _eyeBlinkStopDuration))
				{
					_eyeBlinkStopElapsedTime = eyeBlinkStopElapsedTime + Time.deltaTime * _motionSpeed;
				}
			}
		}

		private void ApplyEyeBlinkStopOverride()
		{
			if (_isEyeBlinkStopped && !(_eyeBlinkController == null))
			{
				float eyeBlinkStopDuration = _eyeBlinkStopDuration;
				float num;
				if (!(eyeBlinkStopDuration > 0f))
				{
					num = 1f;
				}
				else
				{
					float eyeBlinkStopElapsedTime = _eyeBlinkStopElapsedTime;
					num = ((eyeBlinkStopElapsedTime / eyeBlinkStopDuration < 0f) ? 0f : ((!(eyeBlinkStopElapsedTime / eyeBlinkStopDuration > 1f)) ? (eyeBlinkStopElapsedTime / eyeBlinkStopDuration) : 1f));
				}
				CubismEyeBlinkController eyeBlinkController = _eyeBlinkController;
				float eyeBlinkStopStartOpening = _eyeBlinkStopStartOpening;
				eyeBlinkController.EyeOpening = eyeBlinkStopStartOpening + ((!(num < 0f)) ? num : 0f) * (1f - eyeBlinkStopStartOpening);
			}
		}

		private void NeutralizeDefaultMotionEyeBlink()
		{
			if (!_isEyeBlinkStopped || !_isCurrentMotionDefault)
			{
				return;
			}
			CubismParameter[] eyeBlinkStopNeutralizeTargets = _eyeBlinkStopNeutralizeTargets;
			if (eyeBlinkStopNeutralizeTargets == null || eyeBlinkStopNeutralizeTargets.Length == 0 || HasNonDefaultMotionFadeContribution())
			{
				return;
			}
			float eyeBlinkStopDuration = _eyeBlinkStopDuration;
			float num;
			if (!(eyeBlinkStopDuration > 0f))
			{
				num = 1f;
			}
			else
			{
				float eyeBlinkStopElapsedTime = _eyeBlinkStopElapsedTime;
				num = ((eyeBlinkStopElapsedTime / eyeBlinkStopDuration < 0f) ? 0f : ((!(eyeBlinkStopElapsedTime / eyeBlinkStopDuration > 1f)) ? (eyeBlinkStopElapsedTime / eyeBlinkStopDuration) : 1f));
			}
			CubismParameter[] eyeBlinkStopNeutralizeTargets2 = _eyeBlinkStopNeutralizeTargets;
			if (eyeBlinkStopNeutralizeTargets2.Length < 1)
			{
				return;
			}
			long num2 = 0L;
			while (true)
			{
				CubismParameter cubismParameter = eyeBlinkStopNeutralizeTargets2[(nint)num2];
				if (!(cubismParameter == null))
				{
					float value = cubismParameter.Value;
					float defaultValue = cubismParameter.DefaultValue;
					cubismParameter.OverrideValue(value + ((!(num < 0f)) ? num : 0f) * (defaultValue - value));
				}
				if (num2 + 1L >= eyeBlinkStopNeutralizeTargets2.Length)
				{
					break;
				}
				num2++;
			}
		}

		private bool HasNonDefaultMotionFadeContribution()
		{
			if (_motionController != null)
			{
				CubismMotionLayer[] motionLayers = _motionController.MotionLayers;
				if (motionLayers == null)
				{
					return false;
				}
				if (motionLayers.Length < 1)
				{
					return false;
				}
				long num = 0L;
				while (true)
				{
					CubismMotionLayer cubismMotionLayer = motionLayers[(nint)num];
					if (cubismMotionLayer != null)
					{
						List<CubismFadePlayingMotion> playingMotions = cubismMotionLayer.GetPlayingMotions();
						if (playingMotions != null)
						{
							int count = playingMotions.Count;
							if (count != 0 && !HasLatestDefaultMotionOverriddenNeutralizeTargets(cubismMotionLayer, playingMotions[count + -1]))
							{
								foreach (CubismFadePlayingMotion item in playingMotions)
								{
									if (item.Motion == null || IsDefaultFadeMotion(item.Motion))
									{
										continue;
									}
									return true;
								}
							}
						}
					}
					if (num + 1L >= motionLayers.Length)
					{
						break;
					}
					num++;
				}
			}
			return false;
		}

		private bool IsDefaultFadeMotion(CubismFadeMotionData fadeMotion)
		{
			if (fadeMotion != null)
			{
				return string.Equals(fadeMotion.name, _defaultFadeMotionName, StringComparison.Ordinal);
			}
			return false;
		}

		private bool HasLatestDefaultMotionOverriddenNeutralizeTargets(CubismMotionLayer motionLayer, CubismFadePlayingMotion latestPlayingMotion)
		{
			if (IsDefaultFadeMotion(latestPlayingMotion.Motion) && !(motionLayer.GetLayerWeight() < 1f))
			{
				float[] parameterFadeInTimes = latestPlayingMotion.Motion.ParameterFadeInTimes;
				if (parameterFadeInTimes == null)
				{
					return false;
				}
				float[] parameterFadeOutTimes = latestPlayingMotion.Motion.ParameterFadeOutTimes;
				if (parameterFadeOutTimes == null)
				{
					return false;
				}
				float time = Time.time;
				float fadeOutTime = latestPlayingMotion.Motion.FadeOutTime;
				bool flag = fadeOutTime <= 0f || latestPlayingMotion.EndTime < 0f || latestPlayingMotion.EndTime - time >= fadeOutTime;
				CubismParameter[] eyeBlinkStopNeutralizeTargets = _eyeBlinkStopNeutralizeTargets;
				if (eyeBlinkStopNeutralizeTargets.Length < 1)
				{
					return true;
				}
				long num = 0L;
				while (true)
				{
					CubismParameter cubismParameter = eyeBlinkStopNeutralizeTargets[(nint)num];
					if (!(cubismParameter == null))
					{
						string id = cubismParameter.Id;
						int parameterIdIndex = latestPlayingMotion.Motion.GetParameterIdIndex(id);
						if ((uint)parameterIdIndex >> 31 << 31 != 0 || parameterIdIndex >= parameterFadeInTimes.Length || parameterIdIndex >= parameterFadeOutTimes.Length)
						{
							break;
						}
						float num2 = parameterFadeInTimes[parameterIdIndex];
						if (num2 < 0f)
						{
							float num3 = (time - latestPlayingMotion.FadeInStartTime) * latestPlayingMotion.Speed;
							float num4 = 0f;
							float num5 = num3;
							uint num6 = (uint)BitConverter.SingleToInt32Bits(num5);
							uint num7 = (uint)BitConverter.SingleToInt32Bits(num4);
							if (!(((num5 == num4) ? BitConverter.Int32BitsToSingle((int)(num6 & num7)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? (((num7 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num7)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? (((num6 & 0x7FFFFFFF) > 2139095040) ? BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : BitConverter.Int32BitsToSingle((int)num6)) : ((!(num5 > num4)) ? num4 : num5)))))) >= latestPlayingMotion.FadeInTime))
							{
								break;
							}
						}
						else if (num2 >= float.Epsilon && (time - latestPlayingMotion.FadeInStartTime) * latestPlayingMotion.Speed < num2)
						{
							break;
						}
						float num8 = parameterFadeOutTimes[parameterIdIndex];
						if (num8 < 0f)
						{
							if (!flag)
							{
								break;
							}
						}
						else if (num8 >= float.Epsilon && latestPlayingMotion.EndTime - (time - latestPlayingMotion.FadeInStartTime) * latestPlayingMotion.Speed >= 0f && latestPlayingMotion.EndTime - (time - latestPlayingMotion.FadeInStartTime) * latestPlayingMotion.Speed < num8)
						{
							break;
						}
					}
					if (num + 1L < eyeBlinkStopNeutralizeTargets.Length)
					{
						num++;
						continue;
					}
					return true;
				}
			}
			return false;
		}

		private CubismParameter[] CollectEyeBlinkStopNeutralizeTargets()
		{
			List<CubismParameter> list = new List<CubismParameter>(2);
			CubismEyeBlinkParameter[] componentsMany = _model.Parameters.GetComponentsMany<CubismEyeBlinkParameter>();
			if (componentsMany.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					CubismParameter component = componentsMany[(nint)num].GetComponent<CubismParameter>();
					if (component != null && !list.Contains(component))
					{
						list.Add(component);
					}
					if (num2 + 1 >= componentsMany.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			CubismParameter cubismParameter = _model.Parameters.FindById("ParamEyeLOpen");
			if (cubismParameter != null && !list.Contains(cubismParameter))
			{
				list.Add(cubismParameter);
			}
			CubismParameter cubismParameter2 = _model.Parameters.FindById("ParamEyeROpen");
			if (cubismParameter2 != null && !list.Contains(cubismParameter2))
			{
				list.Add(cubismParameter2);
			}
			return list.ToArray();
		}

		private void OnUpdateAngle()
		{
			if (!_isOverrideRotate)
			{
				return;
			}
			CubismParameter cubismParameter;
			float value;
			if (_isAdditiveOverrideRotate)
			{
				RestoreAdditiveOverrideAngles();
				if (_angleXParameter != null)
				{
					float angleX = _angleX;
					CubismParameter angleXParameter = _angleXParameter;
					_appliedAdditiveAngleX = angleX;
					angleXParameter.Value = angleX + angleXParameter.Value;
					ClampParameter(angleXParameter);
				}
				if (_bodyAngleXAddParameter != null)
				{
					cubismParameter = _bodyAngleXAddParameter;
					_appliedAdditiveBodyAngleX = 0f;
					value = _bodyAngleX;
				}
				else
				{
					if (!(_bodyAngleXParameter != null))
					{
						return;
					}
					float bodyAngleX = _bodyAngleX;
					cubismParameter = _bodyAngleXParameter;
					_appliedAdditiveBodyAngleX = bodyAngleX;
					value = bodyAngleX + cubismParameter.Value;
				}
			}
			else
			{
				if (_angleXParameter != null)
				{
					CubismParameter angleXParameter2 = _angleXParameter;
					angleXParameter2.Value = _angleX;
					ClampParameter(angleXParameter2);
				}
				if (_bodyAngleXParameter != null)
				{
					CubismParameter bodyAngleXParameter = _bodyAngleXParameter;
					bodyAngleXParameter.Value = _bodyAngleX;
					ClampParameter(bodyAngleXParameter);
				}
				if (!(_bodyAngleXAddParameter != null))
				{
					return;
				}
				cubismParameter = _bodyAngleXAddParameter;
				value = _bodyAngleX;
			}
			cubismParameter.Value = value;
			ClampParameter(cubismParameter);
		}

		internal void RestoreAdditiveOverrideAngles()
		{
			if (_appliedAdditiveAngleX != 0f && _angleXParameter != null)
			{
				CubismParameter angleXParameter = _angleXParameter;
				angleXParameter.Value -= _appliedAdditiveAngleX;
				ClampParameter(angleXParameter);
				_appliedAdditiveAngleX = 0f;
			}
			if (!(_bodyAngleXAddParameter != null))
			{
				if (_appliedAdditiveBodyAngleX != 0f && _bodyAngleXParameter != null)
				{
					CubismParameter bodyAngleXParameter = _bodyAngleXParameter;
					bodyAngleXParameter.Value -= _appliedAdditiveBodyAngleX;
					ClampParameter(bodyAngleXParameter);
					_appliedAdditiveBodyAngleX = 0f;
				}
			}
			else
			{
				_appliedAdditiveBodyAngleX = 0f;
			}
		}

		private void KeepPreviousMotionAsFadeSourceIfNeeded()
		{
			CubismMotionController motionController = _motionController;
			if (motionController is null)
			{
				return;
			}
			CubismMotionLayer[] motionLayers = motionController.MotionLayers;
			if (motionLayers == null || motionLayers.Length == 0)
			{
				return;
			}
			CubismMotionLayer cubismMotionLayer = motionLayers[0];
			if (cubismMotionLayer == null)
			{
				return;
			}
			List<CubismFadePlayingMotion> playingMotions = cubismMotionLayer.GetPlayingMotions();
			if (playingMotions == null)
			{
				return;
			}
			int count = playingMotions.Count;
			if (count < 2)
			{
				return;
			}
			CubismFadePlayingMotion cubismFadePlayingMotion = playingMotions[count + -1];
			if (cubismFadePlayingMotion.Motion == null || cubismFadePlayingMotion.FadeInTime <= 0f)
			{
				return;
			}
			int count2 = playingMotions.Count;
			CubismFadePlayingMotion cubismFadePlayingMotion2 = playingMotions[count2 + -2];
			if (!(cubismFadePlayingMotion2.Motion == null))
			{
				float time = Time.time;
				if (cubismFadePlayingMotion2.Motion is null)
				{
					throw new NullReferenceException();
				}
				float fadeOutTime = cubismFadePlayingMotion2.Motion.FadeOutTime;
				if (!(cubismFadePlayingMotion2.EndTime >= time + ((!(fadeOutTime < 0f)) ? fadeOutTime : 0f)))
				{
					playingMotions[count2 + -2] = new CubismFadePlayingMotion
					{
						StartTime = cubismFadePlayingMotion2.StartTime,
						EndTime = time + ((!(fadeOutTime < 0f)) ? fadeOutTime : 0f),
						FadeInStartTime = cubismFadePlayingMotion2.FadeInStartTime,
						Speed = cubismFadePlayingMotion2.Speed,
						Motion = cubismFadePlayingMotion2.Motion,
						Weight = cubismFadePlayingMotion2.Weight,
						FadeInTime = cubismFadePlayingMotion2.FadeInTime,
						InstanceId = cubismFadePlayingMotion2.InstanceId,
						IsAnimationEndEventInvoked = cubismFadePlayingMotion2.IsAnimationEndEventInvoked
					};
				}
			}
		}

		private void OnUpdateLook()
		{
			if (_lookXParameter != null && _isLookEnabled)
			{
				CubismParameter lookXParameter = _lookXParameter;
				lookXParameter.Value = _lookX;
				ClampParameter(lookXParameter);
			}
			if (_lookYParameter != null && _isLookEnabled)
			{
				CubismParameter lookYParameter = _lookYParameter;
				lookYParameter.Value = _lookY;
				ClampParameter(lookYParameter);
			}
		}

		public void ForceUpdateNow()
		{
			DeliverPendingDrawableData();
			if (_isOverrideRotate && _isAdditiveOverrideRotate)
			{
				RestoreAdditiveOverrideAngles();
			}
			OnUpdateAngle();
			OnUpdateLook();
			ScheduleForceUpdateFrame().Forget();
			_model.ForceUpdateNow();
		}

		private void FlushExpressionResetToDrawableState()
		{
			if (!(_model == null) && gameObject.activeInHierarchy)
			{
				bool ignoreModelUpdate = _model.IgnoreModelUpdate;
				DeliverPendingDrawableData();
				_model.ForceUpdateNow();
				_model.IgnoreModelUpdate = ignoreModelUpdate;
			}
		}

		private void DeliverPendingDrawableData()
		{
			if (_model == null || !gameObject.activeInHierarchy)
			{
				return;
			}
			CubismParameter[] parameters = _model.Parameters;
			CubismPart[] parts = _model.Parts;
			float[] composedParameterValues = _composedParameterValues;
			if (composedParameterValues != null)
			{
				int num = composedParameterValues.Length;
				int num2 = parameters.Length;
				if (num != num2)
				{
					_composedParameterValues = new float[num2];
				}
			}
			else
			{
				_composedParameterValues = new float[parameters.Length];
			}
			float[] composedPartOpacities = _composedPartOpacities;
			if (composedPartOpacities != null)
			{
				int num3 = composedPartOpacities.Length;
				int num4 = parts.Length;
				if (num3 != num4)
				{
					_composedPartOpacities = new float[num4];
				}
			}
			else
			{
				_composedPartOpacities = new float[parts.Length];
			}
			int num5 = parameters.Length;
			if (num5 >= 1)
			{
				float[] composedParameterValues2 = _composedParameterValues;
				long num6 = 0L;
				int num7 = 0;
				while (true)
				{
					composedParameterValues2[(nint)num6] = parameters[(nint)num6].Value;
					if (num5 == num7 + 1)
					{
						break;
					}
					num6++;
					num7++;
				}
			}
			int num8 = parts.Length;
			if (num8 >= 1)
			{
				float[] composedPartOpacities2 = _composedPartOpacities;
				int num9 = 0;
				long num10 = 0L;
				while (true)
				{
					if (num8 == num9)
					{
						throw new IndexOutOfRangeException();
					}
					composedPartOpacities2[(nint)num10] = parts[(nint)num10].Opacity;
					if ((num8 & ~((int)((uint)num8 >> 31 << 31) >> 31)) == num9 + 1)
					{
						break;
					}
					num10 = (uint)(num9 + 1);
					num9++;
				}
			}
			_model.OnUpdate();
			int num11 = parameters.Length;
			if (num11 >= 1)
			{
				float[] composedParameterValues3 = _composedParameterValues;
				int num12 = 0;
				long num13 = 0L;
				while (true)
				{
					if ((uint)num12 >= (uint)composedParameterValues3.Length)
					{
						throw new IndexOutOfRangeException();
					}
					CubismParameter cubismParameter = parameters[(nint)num13];
					if (cubismParameter is null)
					{
						throw new NullReferenceException();
					}
					cubismParameter.Value = composedParameterValues3[(nint)num13];
					if (num11 == num12 + 1)
					{
						break;
					}
					num12++;
					num13++;
				}
			}
			int num14 = parts.Length;
			if (num14 < 1)
			{
				return;
			}
			float[] composedPartOpacities3 = _composedPartOpacities;
			int num15 = 0;
			long num16 = 0L;
			while (true)
			{
				if ((uint)num15 >= (uint)composedPartOpacities3.Length)
				{
					throw new IndexOutOfRangeException();
				}
				CubismPart cubismPart = parts[(nint)num16];
				if (cubismPart is null)
				{
					throw new NullReferenceException();
				}
				cubismPart.Opacity = composedPartOpacities3[(nint)num16];
				if (num14 == num15 + 1)
				{
					break;
				}
				num15++;
				num16++;
			}
		}

		private async UniTask ScheduleForceUpdateFrame()
		{
			if (!_forceUpdateScheduledThisFrame)
			{
				_forceUpdateScheduledThisFrame = true;
				await UniTask.Yield(PlayerLoopTiming.LastPostLateUpdate, this.GetCancellationTokenOnDestroy());
				_forceUpdateScheduledThisFrame = false;
			}
		}

		private void ClampParameter(CubismParameter param)
		{
			if (!(param.Value < param.MinimumValue))
			{
				if (param.Value > param.MaximumValue)
				{
					param.Value = param.MaximumValue;
				}
			}
			else
			{
				param.Value = param.MinimumValue;
			}
		}

		public void SetParent(Transform parent, bool worldPositionStays = false)
		{
			transform.SetParent(parent, worldPositionStays);
		}

		public void SetLayer(int layer)
		{
			_model.gameObject.SetLayerRecursively(layer);
		}

		public void SetLayer(string layerName)
		{
			_model.gameObject.SetLayerRecursively(layerName);
		}

		public void Pause()
		{
			CubismMotionController motionController = _motionController;
			_isPausing = true;
			motionController.PauseAnimation();
			if (_model != null)
			{
				_model.IgnoreModelUpdate = true;
			}
			if (_playingHarmonicMotion)
			{
				_harmonicMotionController.Stop(0);
			}
		}

		public void Resume()
		{
			CubismMotionController motionController = _motionController;
			_isPausing = false;
			motionController.ResumeAnimation();
			if (_model != null)
			{
				_model.IgnoreModelUpdate = _ignoreAllUpdate;
			}
			if (_playingHarmonicMotion)
			{
				_harmonicMotionController.Play(0);
			}
			ResetExpressionParametersToDefault();
			if (_pendingMotionEndPose && !_ignoreAllUpdate && !_isPausing && _isShowing && (uint)_warmupState >= 2u)
			{
				_expressionController.CurrentFadeInTime = 0f;
			}
			PlayPendingMotionAndExpression();
			PlayPendingParameterLoop();
			if (_pendingMotionEndPose)
			{
				_pendingMotionEndPose = false;
				SeekMotionEndPose();
			}
		}

		public void SetMotionSpeed(float speed)
		{
			CubismAutoEyeBlinkInput autoEyeBlinkInput = _autoEyeBlinkInput;
			_motionSpeed = speed;
			autoEyeBlinkInput.SetBlinkingSpeed(speed);
			if (_isShowing && _motionController.IsAnyPlayingAnimation())
			{
				_motionController.SetAnimationSpeed(speed);
			}
		}

		public bool HasMotion(string motionName)
		{
			return _motionDataMap.GetValueOrDefault(motionName) != null;
		}

		public void PlayMotion(string motionName, float fadeInTime)
		{
			if (!_motionDataMap.TryGetValue(motionName, out var value) || !_isShowing)
			{
				return;
			}
			if (_isPausing)
			{
				_pendingMotionName = motionName;
				_pendingMotionFadeInTime = fadeInTime;
				_hasPendingMotion = true;
				_pendingMotionEndPose = false;
				return;
			}
			if (_isOverrideRotate && _isAdditiveOverrideRotate)
			{
				RestoreAdditiveOverrideAngles();
			}
			_motionController.PlayAnimation(value, 0, 3, false, _motionSpeed, fadeInTime);
			KeepPreviousMotionAsFadeSourceIfNeeded();
			bool isCurrentMotionDefault = motionName == DefaultMotionName;
			CubismAutoEyeBlinkInput autoEyeBlinkInput = _autoEyeBlinkInput;
			_isCurrentMotionDefault = isCurrentMotionDefault;
			autoEyeBlinkInput.IsBlinking = false;
		}

		public void Idle(float fadeInTime = -1f)
		{
			if (_isShowing)
			{
				AnimationClip clip = _motionDataMap[DefaultMotionName];
				if (_isOverrideRotate && _isAdditiveOverrideRotate)
				{
					RestoreAdditiveOverrideAngles();
				}
				_motionController.PlayAnimation(clip, 0, 3, isLoop: false, _motionSpeed, fadeInTime);
				KeepPreviousMotionAsFadeSourceIfNeeded();
				CubismAutoEyeBlinkInput autoEyeBlinkInput = _autoEyeBlinkInput;
				_isCurrentMotionDefault = true;
				autoEyeBlinkInput.IsBlinking = _isAutoEyeBlinking;
			}
		}

		private void OnPlayMotionFinished(int instanceId)
		{
			_autoEyeBlinkInput.IsBlinking = _isAutoEyeBlinking;
		}

		public void PlayExpression(string expressionName, float fadeInTime)
		{
			if (_expressionDataMap.TryGetValue(expressionName, out var value) && _isShowing)
			{
				if (_isPausing)
				{
					_pendingExpressionName = expressionName;
					_pendingExpressionFadeInTime = fadeInTime;
					_hasPendingExpression = true;
				}
				else
				{
					ResetExpressionParametersToDefault();
					CubismExpressionController expressionController = _expressionController;
					expressionController.CurrentFadeInTime = fadeInTime;
					expressionController.CurrentExpressionIndex = value;
				}
			}
		}

		private void ResetExpressionParametersToDefault()
		{
			if (_expressionController == null || _model == null)
			{
				return;
			}
			CubismExpressionList expressionsList = _expressionController.ExpressionsList;
			if (expressionsList is null)
			{
				return;
			}
			CubismExpressionData[] cubismExpressionObjects = expressionsList.CubismExpressionObjects;
			if (cubismExpressionObjects == null || _model.Parameters == null)
			{
				return;
			}
			_expressionResetParameterIds.Clear();
			if (cubismExpressionObjects.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					CubismExpressionData cubismExpressionData = cubismExpressionObjects[(nint)num];
					if (cubismExpressionData is not null)
					{
						CubismExpressionData.SerializableExpressionParameter[] parameters = cubismExpressionData.Parameters;
						if (parameters != null && parameters.Length >= 1)
						{
							long num2 = 0L;
							while (true)
							{
								string id = parameters[(nint)num2].Id;
								if (!string.IsNullOrEmpty(id) && _expressionResetParameterIds.Add(id))
								{
									CubismParameter cubismParameter = _model.Parameters.FindById(id);
									if (!(cubismParameter == null))
									{
										cubismParameter.OverrideValue(cubismParameter.DefaultValue);
									}
								}
								if (num2 + 1L >= parameters.Length)
								{
									break;
								}
								num2++;
							}
						}
					}
					if (num + 1L >= cubismExpressionObjects.Length)
					{
						break;
					}
					num++;
				}
			}
			_parameterStore?.SaveParameters();
		}

		private void ClearPauseState(bool resumeHarmonicMotion)
		{
			if (_isPausing)
			{
				CubismMotionController motionController = _motionController;
				_isPausing = false;
				motionController.ResumeAnimation();
				if (_model != null)
				{
					_model.IgnoreModelUpdate = _ignoreAllUpdate;
				}
			}
			if (resumeHarmonicMotion)
			{
				if (!_playingHarmonicMotion)
				{
					ClearPendingMotionAndExpression();
					return;
				}
				_harmonicMotionController.Play(0);
			}
			ClearPendingMotionAndExpression();
		}

		private void ClearPendingMotionAndExpression()
		{
			_hasPendingMotion = false;
			_pendingMotionName = null;
			_pendingMotionEndPose = false;
			_hasPendingExpression = false;
			_pendingExpressionName = null;
			_hasPendingParameterLoop = false;
			_pendingParameterLoopMotionName = null;
		}

		private void PlayPendingMotionAndExpression()
		{
			if (_hasPendingMotion)
			{
				string pendingMotionName = _pendingMotionName;
				float pendingMotionFadeInTime = _pendingMotionFadeInTime;
				_hasPendingMotion = false;
				_pendingMotionName = null;
				PlayMotion(pendingMotionName, pendingMotionFadeInTime);
			}
			if (_hasPendingExpression)
			{
				string pendingExpressionName = _pendingExpressionName;
				float pendingExpressionFadeInTime = _pendingExpressionFadeInTime;
				_hasPendingExpression = false;
				_pendingExpressionName = null;
				PlayExpression(pendingExpressionName, pendingExpressionFadeInTime);
			}
		}

		private void PlayPendingParameterLoop()
		{
			if (_hasPendingParameterLoop)
			{
				string pendingParameterLoopMotionName = _pendingParameterLoopMotionName;
				float pendingParameterLoopFadeTime = _pendingParameterLoopFadeTime;
				_hasPendingParameterLoop = false;
				_pendingParameterLoopMotionName = null;
				bool flag = string.IsNullOrEmpty(pendingParameterLoopMotionName);
				Live2DParameterLoopController parameterLoopController = _parameterLoopController;
				if (flag)
				{
					parameterLoopController.Stop(pendingParameterLoopFadeTime);
				}
				else
				{
					parameterLoopController.Play(pendingParameterLoopMotionName, pendingParameterLoopFadeTime);
				}
			}
		}

		public void SetLocalScale(float scale)
		{
			Transform transform = _model.transform;
			float x = Vector3.one.x;
			float y = Vector3.one.y;
			float z = Vector3.one.z;
			transform.localScale = new Vector3
			{
				x = x * scale,
				y = y * scale,
				z = z * scale
			};
		}

		public void ApplyBaseScale()
		{
			Transform transform = _model.transform;
			Vector3 localScale = transform.localScale;
			float baseScale = BaseScale;
			transform.localScale = new Vector3
			{
				x = baseScale,
				y = baseScale,
				z = baseScale
			};
		}

		public void SetLocalPosition(Vector3 position)
		{
			_model.transform.localPosition = position;
		}

		public Transform GetHeadAnchor()
		{
			return _anchorHead;
		}

		public Transform GetStomachAnchor()
		{
			return _anchorStomach;
		}

		public void SetLightingEnabled(bool flag)
		{
			_isLightingEnabled = flag;
			ApplyLightingState();
		}

		private void ApplyLightingState()
		{
			bool isLightingEnabled = _isLightingEnabled;
			CubismRenderController renderController = _renderController;
			if (isLightingEnabled)
			{
				renderController.EnableLighting();
				if (!_disableLightingForMultiplyBlendDrawables)
				{
					return;
				}
				CubismRenderer[] renderers = _renderController.Renderers;
				if (renderers.Length < 1)
				{
					return;
				}
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					CubismRenderer cubismRenderer = renderers[(nint)num];
					CubismDrawable component = cubismRenderer.GetComponent<CubismDrawable>();
					if (component != null && component.MultiplyBlend)
					{
						cubismRenderer.DisableLighting();
					}
					if (num2 + 1 >= renderers.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			else
			{
				renderController.DisableLighting();
			}
		}

		public void SetRimLightEnabled(bool flag)
		{
			CubismRenderController renderController = _renderController;
			_isRimLightEnabled = flag;
			if (flag)
			{
				renderController.EnableRimLighting();
			}
			else
			{
				renderController.DisableRimLighting();
			}
		}

		public void SetRimLightIntensity(float intensity)
		{
			CubismRenderController renderController = _renderController;
			_rimLightIntensity = ((intensity < 0f) ? 0f : ((!(intensity > 1f)) ? intensity : 1f));
			renderController.SetRimIntensity((intensity < 0f) ? 0f : ((!(intensity > 1f)) ? intensity : 1f));
		}

		public void SetRimLightThreshold(float threshold)
		{
			CubismRenderController renderController = _renderController;
			_rimLightThreshold = ((threshold < 0f) ? 0f : ((!(threshold > 1f)) ? threshold : 1f));
			renderController.SetRimIntensity((threshold < 0f) ? 0f : ((!(threshold > 1f)) ? threshold : 1f));
		}

		public void SetRimLightSmoothness(float smoothness)
		{
			CubismRenderController renderController = _renderController;
			_rimLightSmoothness = ((smoothness < 0f) ? 0f : ((!(smoothness > 1f)) ? smoothness : 1f));
			renderController.SetRimSmoothness((smoothness < 0f) ? 0f : ((!(smoothness > 1f)) ? smoothness : 1f));
		}

		public void SetShadowIntensity(float intensity)
		{
			CubismRenderController renderController = _renderController;
			_shadowIntensity = ((intensity < 0f) ? 0f : ((!(intensity > 1f)) ? intensity : 1f));
			renderController.SetShadowIntensity((intensity < 0f) ? 0f : ((!(intensity > 1f)) ? intensity : 1f));
		}

		public void SetBreathMotionEnabled(bool flag)
		{
			CubismHarmonicMotionController harmonicMotionController = _harmonicMotionController;
			_playingHarmonicMotion = flag;
			if (flag)
			{
				harmonicMotionController.Play(0);
			}
			else
			{
				harmonicMotionController.Stop(0);
			}
		}

		private void ClearEyeBlinkStopOverride()
		{
			if (!_isEyeBlinkStopped)
			{
				return;
			}
			_isEyeBlinkStopped = false;
			bool wasAutoEyeBlinkingBeforeStop = _wasAutoEyeBlinkingBeforeStop;
			CubismMotionController motionController = _motionController;
			_eyeBlinkStopElapsedTime = 0f;
			_eyeBlinkStopDuration = 0f;
			_isAutoEyeBlinking = wasAutoEyeBlinkingBeforeStop;
			CubismAutoEyeBlinkInput autoEyeBlinkInput;
			bool isBlinking;
			if (motionController.IsAnyPlayingAnimation())
			{
				if (_isCurrentMotionDefault)
				{
					autoEyeBlinkInput = _autoEyeBlinkInput;
					isBlinking = _isAutoEyeBlinking;
				}
				else
				{
					autoEyeBlinkInput = _autoEyeBlinkInput;
					isBlinking = false;
				}
			}
			else
			{
				autoEyeBlinkInput = _autoEyeBlinkInput;
				isBlinking = _isAutoEyeBlinking;
			}
			autoEyeBlinkInput.IsBlinking = isBlinking;
		}

		public void SetPhysicsEnabled(bool flag)
		{
			if (ExistsPhysicsController)
			{
				_physicsController.AllowPhysics = flag;
			}
		}

		public void SetMaskTexture(CubismMaskTexture texture)
		{
			if (_maskController == null)
			{
				WarnMissingMaskController("外部マスクテクスチャの登録");
			}
			else if (!_usesExternalMaskTexture || !(_maskController.MaskTexture == texture))
			{
				_maskController.RegisterExternalMaskTexture(texture);
				_maskController.IsManualUpdate = true;
				_usesExternalMaskTexture = true;
			}
		}

		public bool IsScheduledForUpdate()
		{
			return _updateScheduler?.IsScheduled(this) ?? true;
		}

		public void UpdateMask(CommandBuffer commandBuffer)
		{
			if (_maskController == null)
			{
				WarnMissingMaskController("マスク描画");
			}
			else
			{
				_maskController.RenderMaskManually(commandBuffer);
			}
		}

		public void EnableMouthOpening(bool enable)
		{
			CubismMouthController mouthController = _mouthController;
			mouthController.BlendMode = CubismParameterBlendMode.Multiply;
			mouthController.MouthOpening = ((!enable) ? 0f : 1f);
		}
	}
}
