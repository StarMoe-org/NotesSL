using System;
using System.Collections.Generic;
using App.LiveLogic;
using UnityEngine;
using UnityEngine.UI;

namespace App.Live
{
	public class UIComboCardCutInView : MonoBehaviour, ILivePausable
	{
		public enum CutInState
		{
			Hidden,
			In,
			Talk,
			Out
		}

		[Serializable]
		private class RaritySizeParam
		{
			public MemberRarity Rarity;

			public float Size = 0.67f;
		}

		[SerializeField]
		private RectTransform[] _sideRoots;

		[SerializeField]
		private RawImage[] _backgroundImages;

		[SerializeField]
		private Image[] _characterImages;

		[Tooltip("顔へ寄せる量の上限(px)。中央(0.5)からこの px 以上は寄せない。横に飛びすぎる素材を防ぐ（SkillCutIn の ClampPivotAxis 流用）。X=横の上限, Y=縦の上限。0 以下の軸は上限なし=素の顔合わせ。縦の顔高さ合わせを効かせるなら Y は 0 のまま")]
		[SerializeField]
		private Vector2 _faceAlignMaxOffset = new Vector2
		{
			x = 40f
		};

		[Tooltip("左右カードをレーン端からさらに外側へ広げる量(px)。+ で外へ（左は左、右は右へ）。0 = レーン端ぴったり")]
		[SerializeField]
		private float _sideHorizontalOffset;

		[Range(0f, 1f)]
		[SerializeField]
		[Tooltip("レーン端から画面端方向へ、空きマージンの何割ぶん外へ広げるか(0〜1)。ワイド端末ほど空きが増え自動で広がる。0=レーン端のまま")]
		private float _sideSpreadTowardEdge = 0.15f;

		[Tooltip("縦長端末(iPad等)でカードを上へ移動させる量(px)。16:9(1.78)で0、4:3(1.33)で最大。+ で上へ。0=無効")]
		[SerializeField]
		private float _narrowAspectVerticalOffset;

		[Tooltip("レアリティごとのキャラ表示倍率。R はカード絵で小さめに描かれるため大きめに補正する（SkillCutIn は R=1.4/他=1.0 相当）")]
		[SerializeField]
		private RaritySizeParam[] _characterSizeParams;

		[Header("Animator")]
		[SerializeField]
		private Animator _rootAnimator;

		[SerializeField]
		private Animator _rightInAnimator;

		[SerializeField]
		private string _rightInStateName;

		[SerializeField]
		[Header("全体 Animator のステート名・パラメータ名")]
		private string _inStateName;

		[SerializeField]
		private string _talkStateName;

		[SerializeField]
		private string _outStateName;

		[SerializeField]
		private string _outParameterName;

		private ILiveResourceContainer _resourceContainer;

		private IMemberDataContainer _memberDataContainer;

		private IReadOnlyLiveNoteJudgementRoot _judgementRoot;

		private Camera _laneRenderCamera;

		private RectTransform _laneAreaRect;

		private Camera _uiRenderCamera;

		private RectTransform _rootCanvasRect;

		private Vector2[] _sideBaseAnchoredPositions;

		private int _inStateHash;

		private int _talkStateHash;

		private int _outStateHash;

		private int _rightInStateHash;

		private int _outParameterHash;

		private bool _isOutRequested;

		private bool _isPaused;

		public void Initialize(ILiveResourceContainer resourceContainer, IMemberDataContainer memberDataContainer, IReadOnlyLiveNoteJudgementRoot judgementRoot, Camera laneRenderCamera, RectTransform laneAreaRect)
		{
			_resourceContainer = resourceContainer;
			_memberDataContainer = memberDataContainer;
			_judgementRoot = judgementRoot;
			_laneRenderCamera = laneRenderCamera;
			_laneAreaRect = laneAreaRect;
			Canvas componentInParent = GetComponentInParent<Canvas>();
			_uiRenderCamera = ((componentInParent != null) ? componentInParent.rootCanvas.worldCamera : null);
			RectTransform rootCanvasRect;
			if (!(componentInParent != null))
			{
				rootCanvasRect = null;
			}
			else
			{
				Transform transform = componentInParent.rootCanvas.transform;
				rootCanvasRect = ((transform is null) ? null : (transform as RectTransform));
			}
			_rootCanvasRect = rootCanvasRect;
			if (_uiRenderCamera == null)
			{
				Debug.LogError("[UIComboCardCutInView] 配置先 Canvas に worldCamera が割り当てられていないため、カードがレーンと合わない位置に出ます。");
			}
			LogErrorIfAnimatorNameEmpty(_inStateName, "_inStateName");
			LogErrorIfAnimatorNameEmpty(_talkStateName, "_talkStateName");
			LogErrorIfAnimatorNameEmpty(_outStateName, "_outStateName");
			LogErrorIfAnimatorNameEmpty(_outParameterName, "_outParameterName");
			LogErrorIfAnimatorNameEmpty(_rightInStateName, "_rightInStateName");
			int inStateHash = Animator.StringToHash(_inStateName);
			string talkStateName = _talkStateName;
			_inStateHash = inStateHash;
			int talkStateHash = Animator.StringToHash(talkStateName);
			string outStateName = _outStateName;
			_talkStateHash = talkStateHash;
			int outStateHash = Animator.StringToHash(outStateName);
			string outParameterName = _outParameterName;
			_outStateHash = outStateHash;
			int outParameterHash = Animator.StringToHash(outParameterName);
			string rightInStateName = _rightInStateName;
			_outParameterHash = outParameterHash;
			int rightInStateHash = Animator.StringToHash(rightInStateName);
			Animator rootAnimator = _rootAnimator;
			_rightInStateHash = rightInStateHash;
			if (rootAnimator == null)
			{
				Debug.LogError("[UIComboCardCutInView] 全体 Animator が未配線のためコンボカードカットインが進行しません。");
			}
			if (_rightInAnimator == null)
			{
				Debug.LogError("[UIComboCardCutInView] 右カードの Animator が未配線のため右カードが登場しません。");
			}
			if (!IsSideWired(0))
			{
				Debug.LogError("[UIComboCardCutInView] 左カードの配線が欠けているためコンボカードカットインを出せません。");
			}
			if (!IsSideWired(1))
			{
				Debug.LogError("[UIComboCardCutInView] 右カードの配線が欠けているため右カードが登場しません。");
			}
			_sideBaseAnchoredPositions = new Vector2[_sideRoots.Length];
			RectTransform[] sideRoots = _sideRoots;
			long num = 4L;
			long num2 = 0L;
			while (num + -4L < sideRoots.Length)
			{
				if (!(sideRoots[(nint)(num + -4L)] == null))
				{
					RectTransform rectTransform = _sideRoots[(nint)(num + -4L)];
					Vector2[] sideBaseAnchoredPositions = _sideBaseAnchoredPositions;
					Vector2 anchoredPosition = rectTransform.anchoredPosition;
					if ((uint)(num + -4L) >= (uint)sideBaseAnchoredPositions.Length)
					{
						throw new IndexOutOfRangeException();
					}
					sideBaseAnchoredPositions[(nint)num2] = anchoredPosition;
				}
				sideRoots = _sideRoots;
				num++;
				num2++;
			}
			HideAll();
		}

		public void Show(long leftMemberId, long? rightMemberId)
		{
			if (IsSideWired(0))
			{
				HideAll();
				SetupSide(0, leftMemberId);
				if (rightMemberId.HasValue)
				{
					SetupSide(1, ((long?)rightMemberId).Value);
				}
				UpdateLanePositions();
				_sideRoots[0].gameObject.SetActiveFast(active: true);
				if (!(_rootAnimator == null))
				{
					_rootAnimator.Rebind();
					_rootAnimator.SetBool(_outParameterHash, value: false);
					_rootAnimator.Play(_inStateHash, 0, 0f);
					_rootAnimator.speed = (_isPaused ? 0f : 1f);
					_rootAnimator.Update(0f);
				}
			}
		}

		public void PlayRightIn()
		{
			if (IsSideWired(1))
			{
				RectTransform[] sideRoots = _sideRoots;
				if ((uint)sideRoots.Length >> 1 << 1 == 0)
				{
					throw new IndexOutOfRangeException();
				}
				sideRoots[1].gameObject.SetActiveFast(active: true);
				if (!(_rightInAnimator == null))
				{
					_rightInAnimator.Rebind();
					_rightInAnimator.Play(_rightInStateHash, 0, 0f);
					_rightInAnimator.speed = (_isPaused ? 0f : 1f);
					_rightInAnimator.Update(0f);
				}
			}
		}

		public void RequestOut()
		{
			if (IsPlaying())
			{
				_isOutRequested = true;
			}
		}

		public CutInState GetCutInState()
		{
			if (IsPlaying())
			{
				if (_rootAnimator == null)
				{
					return CutInState.Hidden;
				}
				if (!_rootAnimator.IsInTransition(0) || _rootAnimator.GetNextAnimatorStateInfo(0).shortNameHash != _outStateHash)
				{
					int shortNameHash = _rootAnimator.GetCurrentAnimatorStateInfo(0).shortNameHash;
					if (shortNameHash == _outStateHash)
					{
						return CutInState.Out;
					}
					return (shortNameHash != _talkStateHash) ? CutInState.In : CutInState.Talk;
				}
				return CutInState.Out;
			}
			return CutInState.Hidden;
		}

		public bool IsPlaying()
		{
			RectTransform[] sideRoots = _sideRoots;
			int num = 0;
			int num2;
			while (true)
			{
				num2 = sideRoots.Length;
				if (num >= num2)
				{
					break;
				}
				if (IsSideActive(num))
				{
					return num < num2;
				}
				sideRoots = _sideRoots;
				num++;
			}
			return num < num2;
		}

		public void ManualUpdate()
		{
			if (IsPlaying())
			{
				if (_isOutRequested)
				{
					TryStartOut();
				}
				if (IsOutFinished())
				{
					HideAll();
				}
			}
		}

		public void Pause()
		{
			_isPaused = true;
			ApplyAnimatorSpeed();
		}

		public void Resume()
		{
			_isPaused = false;
			ApplyAnimatorSpeed();
		}

		public void Cancel()
		{
			HideAll();
		}

		public void CancelWithOut()
		{
			Animator rootAnimator = _rootAnimator;
			_isOutRequested = false;
			if (!(rootAnimator == null))
			{
				CutInState cutInState = GetCutInState();
				if (cutInState != CutInState.Hidden && cutInState != CutInState.Out)
				{
					_rootAnimator.SetBool(_outParameterHash, value: true);
					_rootAnimator.CrossFadeInFixedTime(_outStateHash, 0.1f, 0);
				}
			}
		}

		private void LogErrorIfAnimatorNameEmpty(string value, string fieldName)
		{
			if (string.IsNullOrEmpty(value))
			{
				Debug.LogError("[UIComboCardCutInView] " + fieldName + " が未設定のためコンボカードカットインが進行しません。");
			}
		}

		private void SetupSide(int index, long memberId)
		{
			if (!IsValidSide(index))
			{
				return;
			}
			Image[] characterImages = _characterImages;
			int num = characterImages.Length;
			ILiveResourceContainer resourceContainer = _resourceContainer;
			Image image = characterImages[index];
			bool flag = resourceContainer.MemberResultSpriteAssetDictionary.TryGetValue(memberId, out var value);
			if (flag)
			{
				float scale = GetScale(GetRarity(memberId));
				Rect rect = value.rect;
				if (rect.width > 0f && rect.height > 0f)
				{
					Vector2 pivot = value.pivot;
					Vector2 pivot2 = value.pivot;
					RectTransform rectTransform = image.rectTransform;
					float x = ClampFaceAlignPivot(maxOffset: _faceAlignMaxOffset.x, facePivot: pivot.x / rect.width, displaySize: scale * rect.width);
					float y = ClampFaceAlignPivot(maxOffset: _faceAlignMaxOffset.y, facePivot: pivot2.y / rect.height, displaySize: scale * rect.height);
					rectTransform.pivot = new Vector2
					{
						x = x,
						y = y
					};
				}
				image.sprite = value;
				image.rectTransform.localScale = new Vector3
				{
					x = scale,
					y = scale,
					z = 1f
				};
			}
			image.gameObject.SetActiveFast(flag);
			RawImage[] backgroundImages = _backgroundImages;
			int num2 = backgroundImages.Length;
			ILiveResourceContainer resourceContainer2 = _resourceContainer;
			RawImage rawImage = backgroundImages[index];
			bool flag2 = resourceContainer2.MemberBackgroundSpriteCenterFaceAssetDictionary.TryGetValue(memberId, out var value2);
			if (flag2)
			{
				rawImage.texture = value2;
			}
			rawImage.gameObject.SetActiveFast(flag2);
		}

		private void UpdateLanePositions()
		{
			int laneCount = _judgementRoot.LaneCount;
			if (laneCount >= 1)
			{
				SetSidePosition(0, 0f);
				SetSidePosition(1, laneCount + -1);
			}
		}

		private void SetSidePosition(int index, float laneCenter)
		{
			if (IsSideWired(index))
			{
				Transform parent = _sideRoots[index].parent;
				Vector2 vector = LiveViewUtility.ConvertLaneToUILocalPosition(_judgementRoot, _laneRenderCamera, _laneAreaRect, (parent is null) ? null : (parent as RectTransform), _uiRenderCamera, laneCenter);
				Vector2[] sideBaseAnchoredPositions = _sideBaseAnchoredPositions;
				float num = ((sideBaseAnchoredPositions == null) ? _sideRoots[index].anchoredPosition.y : ((sideBaseAnchoredPositions.Length > index) ? sideBaseAnchoredPositions[index].y : _sideRoots[index].anchoredPosition.y));
				float num2 = ((_rootCanvasRect != null) ? (_rootCanvasRect.rect.width * 0.5f) : 0f);
				float num3 = ((Screen.height < 1) ? (-1.7777778f) : ((float)Screen.width / (float)Screen.height + -1.7777778f));
				float num4 = num3 / 0.38888896f;
				float num5 = ((num4 < 0f) ? 0f : ((!(num4 > 1f)) ? num4 : 1f));
				RectTransform[] sideRoots = _sideRoots;
				float sideSpreadTowardEdge = _sideSpreadTowardEdge;
				float sideHorizontalOffset = _sideHorizontalOffset;
				RectTransform rectTransform = sideRoots[index];
				float narrowAspectVerticalOffset = _narrowAspectVerticalOffset;
				rectTransform.anchoredPosition = new Vector2
				{
					x = vector.x + ((index != 0) ? (sideHorizontalOffset + ((!(num2 - Math.Abs(vector.x) < 0f)) ? (num2 - Math.Abs(vector.x)) : 0f) * sideSpreadTowardEdge * num5) : (-(sideHorizontalOffset + ((!(num2 - Math.Abs(vector.x) < 0f)) ? (num2 - Math.Abs(vector.x)) : 0f) * sideSpreadTowardEdge * num5))),
					y = num + narrowAspectVerticalOffset * ((num3 / -0.44444442f < 0f) ? 0f : ((!(num3 / -0.44444442f > 1f)) ? (num3 / -0.44444442f) : 1f))
				};
			}
		}

		private MemberRarity GetRarity(long memberId)
		{
			IReadOnlyList<IMemberData> selfMemberList = _memberDataContainer.SelfMemberList;
			int num = 0;
			while (num < selfMemberList.Count)
			{
				if (selfMemberList[num].ID != memberId)
				{
					num++;
					continue;
				}
				return selfMemberList[num].Rarity;
			}
			Debug.LogError(string.Format("[{0}] memberId {1} が編成に見つからずレアリティを解決できません。", "UIComboCardCutInView", memberId));
			return MemberRarity.None;
		}

		private static float ClampFaceAlignPivot(float facePivot, float maxOffset, float displaySize)
		{
			if (maxOffset <= 0f)
			{
				return facePivot;
			}
			if (displaySize <= 0f)
			{
				return facePivot;
			}
			return ((facePivot + -0.5f < -(maxOffset / displaySize)) ? (-(maxOffset / displaySize)) : ((!(facePivot + -0.5f > maxOffset / displaySize)) ? (facePivot + -0.5f) : (maxOffset / displaySize))) + 0.5f;
		}

		private float GetScale(MemberRarity rarity)
		{
			RaritySizeParam[] characterSizeParams = _characterSizeParams;
			int num = characterSizeParams.Length;
			if (num >= 1)
			{
				int num2 = 0;
				long num3 = 0L;
				RaritySizeParam raritySizeParam;
				while (true)
				{
					if (num == num2)
					{
						throw new IndexOutOfRangeException();
					}
					raritySizeParam = characterSizeParams[(nint)num3];
					if (raritySizeParam.Rarity == rarity)
					{
						break;
					}
					if ((num & ~((int)((uint)num >> 31 << 31) >> 31)) != num2 + 1)
					{
						num3 = (uint)(num2 + 1);
						num2++;
						continue;
					}
					Debug.LogError(string.Format("[{0}] レアリティ {1} のサイズが未設定です。", "UIComboCardCutInView", rarity));
					return 0.62f;
				}
				return raritySizeParam.Size;
			}
			Debug.LogError(string.Format("[{0}] レアリティ {1} のサイズが未設定です。", "UIComboCardCutInView", rarity));
			return 0.62f;
		}

		private bool IsValidSide(int index)
		{
			if ((uint)index >> 31 << 31 == 0)
			{
				if (_sideRoots.Length <= index)
				{
					return false;
				}
				if (_characterImages.Length <= index)
				{
					return false;
				}
				return _backgroundImages.Length > index;
			}
			return false;
		}

		private bool IsSideWired(int index)
		{
			if (IsValidSide(index))
			{
				return _sideRoots[index] != null;
			}
			return false;
		}

		private bool IsSideActive(int index)
		{
			if (IsSideWired(index))
			{
				return _sideRoots[index].gameObject.activeSelf;
			}
			return false;
		}

		private void TryStartOut()
		{
			if (!(_rootAnimator == null))
			{
				if (GetCutInState() == CutInState.Talk)
				{
					_rootAnimator.SetBool(_outParameterHash, value: true);
					_isOutRequested = false;
				}
			}
			else
			{
				_isOutRequested = false;
			}
		}

		private bool IsOutFinished()
		{
			if (IsPlaying())
			{
				if (_rootAnimator == null)
				{
					return false;
				}
				if (_rootAnimator.IsInTransition(0))
				{
					return false;
				}
				AnimatorStateInfo currentAnimatorStateInfo = _rootAnimator.GetCurrentAnimatorStateInfo(0);
				if (currentAnimatorStateInfo.shortNameHash != _outStateHash)
				{
					return false;
				}
				return currentAnimatorStateInfo.normalizedTime >= 1f;
			}
			return false;
		}

		private void ApplyAnimatorSpeed()
		{
			bool isPaused = _isPaused;
			if (_rootAnimator != null)
			{
				_rootAnimator.speed = (isPaused ? 0f : 1f);
			}
			if (_rightInAnimator != null)
			{
				_rightInAnimator.speed = (isPaused ? 0f : 1f);
			}
		}

		private void HideAll()
		{
			RectTransform[] sideRoots = _sideRoots;
			_isOutRequested = false;
			long num = 4L;
			while (num + -4L < sideRoots.Length)
			{
				if (sideRoots[(nint)(num + -4L)] != null)
				{
					_sideRoots[(nint)(num + -4L)].gameObject.SetActiveFast(active: false);
				}
				sideRoots = _sideRoots;
				num++;
			}
		}
	}
}
