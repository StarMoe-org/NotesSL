using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using App.LiveLogic;
using App.UI;
using App.Video;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace App.Live
{
	public class UISkillCutInMemberView : MonoBehaviour, ILivePausable
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CRenderMovieMaterialsOneFrame_003Ed__28 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public UISkillCutInMemberView _003C_003E4__this;

			public CancellationToken ct;

			internal Image _003Cimage_003E5__2;

			internal List<GameObject> _003CactivatedList_003E5__3;

			internal CanvasGroup _003CcanvasGroup_003E5__4;

			internal float _003CoriginalAlpha_003E5__5;

			internal bool _003CoriginalBlocksRaycasts_003E5__6;

			internal Material _003CoriginalMaterial_003E5__7;

			internal List<Material>.Enumerator _003C_003E7__wrap7;

			internal UniTask.Awaiter _003C_003Eu__1;

			public void MoveNext()
			{
				int num4;
				try
				{
					int num = _003C_003E1__state;
					int num2;
					List<Material> list = default;
					if (num == 0)
					{
						num2 = 1;
					}
					else
					{
						UISkillCutInMemberView uISkillCutInMemberView = _003C_003E4__this;
						if (!(uISkillCutInMemberView._videoImage == null) && !(uISkillCutInMemberView._videoPlayer == null))
						{
							list = new List<Material>(2);
							uISkillCutInMemberView._videoPlayer.CollectMaterials(list);
							if (list.Count != 0)
							{
								_003Cimage_003E5__2 = uISkillCutInMemberView._videoImage.gameObject.GetComponent<Image>();
								if (!(_003Cimage_003E5__2 == null))
								{
									_003CactivatedList_003E5__3 = new List<GameObject>();
									Transform transform = uISkillCutInMemberView._videoImage.transform;
									while (transform != null)
									{
										if (!transform.gameObject.activeSelf)
										{
											transform.gameObject.SetActive(value: true);
											_003CactivatedList_003E5__3.Add(transform.gameObject);
										}
										transform = transform.parent;
									}
									_003CcanvasGroup_003E5__4 = uISkillCutInMemberView._videoImage.gameObject.GetComponent<CanvasGroup>();
									float alpha = _003CcanvasGroup_003E5__4.alpha;
									CanvasGroup canvasGroup = _003CcanvasGroup_003E5__4;
									_003CoriginalAlpha_003E5__5 = alpha;
									bool blocksRaycasts = canvasGroup.blocksRaycasts;
									Image image = _003Cimage_003E5__2;
									_003CoriginalBlocksRaycasts_003E5__6 = blocksRaycasts;
									_003CoriginalMaterial_003E5__7 = image.material;
									uISkillCutInMemberView._videoImage.SetActive(isActive: true);
									if (num == 0)
									{
										num2 = 1;
										goto IL_0449;
									}
									num2 = 0;
									goto IL_0449;
								}
							}
						}
						goto end_IL_0006;
					}
					IL_0449:
					bool flag = default;
					bool flag5 = default;
					Exception ex4;
					try
					{
						int num3;
						bool flag3 = default;
						UniTask.Awaiter awaiter2 = default;
						bool flag4 = default;
						switch (num2)
						{
						default:
						{
							flag = (uint)num >> 31 != 0;
							_003C_003E7__wrap7 = list.GetEnumerator();
							flag = (uint)num >> 31 != 0;
							if (num == 0)
							{
								goto case 1;
							}
							bool flag2 = (uint)num >> 31 != 0;
							num3 = 0;
							flag3 = flag2;
							break;
						}
						case 1:
						{
							UniTask.Awaiter awaiter = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							_003C_003E1__state = -1;
							awaiter2 = awaiter;
							flag4 = true;
							num3 = 1;
							break;
						}
						}
						Exception ex2;
						try
						{
							switch (num3)
							{
							case 1:
								flag5 = flag4;
								awaiter2.GetResult();
								flag3 = flag4;
								goto default;
							default:
							{
								flag5 = flag3;
								if (!_003C_003E7__wrap7.MoveNext())
								{
									break;
								}
								Image image2 = _003Cimage_003E5__2;
								flag5 = flag3;
								Material current = ((List<Material>.Enumerator)_003C_003E7__wrap7).Current;
								flag5 = flag3;
								image2.material = current;
								CancellationToken cancellationToken = ct;
								flag5 = flag3;
								UniTask task = UniTask.NextFrame(cancellationToken);
								flag5 = flag3;
								flag5 = flag3;
								if (task.Status != UniTaskStatus.Pending)
								{
									UniTask.Awaiter awaiter3 = new UniTask.Awaiter(in task);
									flag4 = flag5;
									awaiter2 = awaiter3;
									goto case 1;
								}
								_003C_003E1__state = 0;
								_003C_003Eu__1 = new UniTask.Awaiter(in task);
								flag5 = false;
								UniTask.Awaiter awaiter4 = new UniTask.Awaiter(in task);
								flag5 = false;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter4, ref this);
								goto IL_0768;
							}
							}
						}
						catch (Exception ex)
						{
							ex2 = ex;
							num4 = 0;
							goto IL_07a2;
						}
						flag5 = flag3;
						num4 = 17;
						ex2 = null;
						IL_07a2:
						if (flag5)
						{
							flag = flag5;
							_003C_003E7__wrap7.Dispose();
						}
						if (ex2 != null)
						{
							flag = flag5;
							throw ex2;
						}
						goto end_IL_0449;
						IL_0768:
						flag5 = false;
						num4 = 16;
						ex2 = null;
						goto IL_07a2;
						end_IL_0449:;
					}
					catch (Exception ex3)
					{
						ex4 = ex3;
						flag5 = flag;
						num4 = 0;
						goto IL_08cc;
					}
					if (num4 != 17 && num4 != 0)
					{
						ex4 = null;
					}
					else
					{
						_003C_003E7__wrap7 = default;
						ex4 = null;
						num4 = 18;
					}
					IL_08cc:
					if (flag5)
					{
						_003Cimage_003E5__2.material = _003CoriginalMaterial_003E5__7;
						_003CcanvasGroup_003E5__4.alpha = _003CoriginalAlpha_003E5__5;
						_003CcanvasGroup_003E5__4.blocksRaycasts = _003CoriginalBlocksRaycasts_003E5__6;
						List<GameObject>.Enumerator enumerator = _003CactivatedList_003E5__3.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								enumerator.Current.SetActive(value: false);
							}
						}
						finally
						{
							if (flag5)
							{
								enumerator.Dispose();
							}
						}
					}
					if (ex4 == null)
					{
						goto IL_0b2c;
					}
					throw ex4;
					end_IL_0006:;
				}
				catch (Exception exception)
				{
					_003C_003E1__state = -2;
					_003Cimage_003E5__2 = null;
					_003CactivatedList_003E5__3 = null;
					_003CcanvasGroup_003E5__4 = null;
					_003CoriginalMaterial_003E5__7 = null;
					_003C_003Et__builder.SetException(exception);
					return;
				}
				goto IL_0b67;
				IL_0b2c:
				if (!(num4 == 0 || num4 == 18))
				{
					return;
				}
				IL_0b67:
				_003C_003E1__state = -2;
				_003Cimage_003E5__2 = null;
				_003CactivatedList_003E5__3 = null;
				_003CcanvasGroup_003E5__4 = null;
				_003CoriginalMaterial_003E5__7 = null;
				_003C_003Et__builder.SetResult();
			}

			[DebuggerHidden]
			public void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				_003C_003Et__builder.SetStateMachine(stateMachine);
			}
		}

		private static readonly Vector2 DefaultFaceCenterPivot = new Vector2
		{
			x = 0.5f,
			y = 0.5f
		};

		[SerializeField]
		private Image[] _images;

		[SerializeField]
		private RawImage[] _bgImages;

		[SerializeField]
		private UIVideoImage _videoImage;

		[SerializeField]
		private float _videoScale = 1f;

		[Tooltip("顔へ寄せる量の上限(画面上のpx)。X/Y それぞれに効き、0 以下の軸は上限なし。上限に当たった軸は顔が立ち絵の顔まで届かない")]
		[SerializeField]
		private Vector2 _videoFaceAlignMaxOffset;

		[SerializeField]
		private Animator _transitionAnimator;

		[SerializeField]
		private AnimationClip _transitionClip;

		private Dictionary<long, int> _characterIdIndexMap;

		private MemberCardVideoPlayer _videoPlayer;

		private MemberCardVideoTransition _videoTransition;

		private int _currentIndex = -1;

		private Vector2 _videoFaceCenterPivot = DefaultFaceCenterPivot;

		private void OnDestroy()
		{
			_videoTransition?.Dispose();
			_videoTransition = null;
		}

		public void Initialize(IMemberDataContainer memberDataContainer, ILiveResourceContainer liveResourceContainer)
		{
			if (_videoImage != null)
			{
				_videoImage.SetActive(isActive: false);
				_videoImage.gameObject.SetActive(value: false);
			}
			_characterIdIndexMap = new Dictionary<long, int>();
			int num = _images.Length;
			if (num >= 1)
			{
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					Image[] images = _images;
					if ((uint)num2 >= (uint)images.Length)
					{
						throw new IndexOutOfRangeException();
					}
					if (memberDataContainer == null)
					{
						throw new NullReferenceException();
					}
					Image image = images[(nint)num2];
					IMemberData memberData = memberDataContainer.SelfMemberList[num3];
					Sprite sprite = liveResourceContainer.MemberResultSpriteAssetDictionary[memberData.ID];
					Rect rect = sprite.rect;
					if (rect.width > 0f && rect.height > 0f)
					{
						RectTransform rectTransform = image.rectTransform;
						Vector2 pivot = sprite.pivot;
						Vector2 pivot2 = sprite.pivot;
						rectTransform.pivot = new Vector2
						{
							x = pivot.x / rect.width,
							y = pivot2.y / rect.height
						};
					}
					image.sprite = sprite;
					image.gameObject.SetActive(value: false);
					_characterIdIndexMap[memberData.CharacterID] = num3;
					if (num2 + 1L == (uint)num)
					{
						break;
					}
					num2++;
					num3++;
				}
			}
			int num4 = _bgImages.Length;
			if (num4 < 1)
			{
				return;
			}
			int num5 = 0;
			long num6 = 0L;
			while (true)
			{
				RawImage[] bgImages = _bgImages;
				if ((uint)num5 >= (uint)bgImages.Length)
				{
					throw new IndexOutOfRangeException();
				}
				if (memberDataContainer == null)
				{
					throw new NullReferenceException();
				}
				RawImage rawImage = bgImages[(nint)num6];
				IMemberData memberData2 = memberDataContainer.SelfMemberList[num5];
				rawImage.texture = liveResourceContainer.MemberBackgroundSpriteCenterFaceAssetDictionary[memberData2.ID];
				rawImage.gameObject.SetActive(value: false);
				if (num5 + 1 == num4)
				{
					break;
				}
				num6 = (uint)(num5 + 1);
				num5++;
			}
		}

		public async UniTask RenderOneFrame(CancellationToken ct)
		{
			Image[] images = _images;
			if (images.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					images[(nint)num].gameObject.SetActive(value: true);
					if (num2 + 1 >= images.Length)
					{
						break;
					}
					num++;
					num2++;
				}
			}
			await UniTask.NextFrame(ct);
			Image[] images2 = _images;
			if (images2.Length < 1)
			{
				return;
			}
			long num3 = 0L;
			int num4 = 0;
			while (true)
			{
				images2[(nint)num3].gameObject.SetActive(value: false);
				if (num4 + 1 >= images2.Length)
				{
					break;
				}
				num3++;
				num4++;
			}
		}

		public void Pause()
		{
		}

		public void Resume()
		{
		}

		public void SetupFromCharacterId(long characterId, float scale)
		{
			Setup(_characterIdIndexMap[characterId], scale);
		}

		private void Setup(int skillIndex, float scale)
		{
			Span<Image> span = _images.AsSpan();
			if (span.Length >= 1)
			{
				int num = span.Length;
				int num2 = 0;
				while (true)
				{
					span[num2].gameObject.SetActive(value: false);
					if (num == 1)
					{
						break;
					}
					num2++;
					num += -1;
				}
			}
			Span<RawImage> span2 = _bgImages.AsSpan();
			if (span2.Length >= 1)
			{
				int num3 = span2.Length;
				int num4 = 0;
				while (true)
				{
					span2[num4].gameObject.SetActive(value: false);
					if (num3 == 1)
					{
						break;
					}
					num4++;
					num3 += -1;
				}
			}
			GameObject gameObject = _images[skillIndex].gameObject;
			gameObject.SetActive(value: true);
			Transform transform = gameObject.transform;
			float y = Vector3.one.y;
			float z = Vector3.one.z;
			float x = Vector3.one.x;
			transform.localScale = new Vector3
			{
				x = x * scale,
				y = y * scale,
				z = z * scale
			};
			_bgImages[skillIndex].gameObject.SetActive(value: true);
			_currentIndex = skillIndex;
		}

		public MemberCardVideoPlayer GetOrCreateVideoPlayer()
		{
			if (_videoImage == null)
			{
				return null;
			}
			if (_videoPlayer == null)
			{
				GameObject gameObject = _videoImage.gameObject;
				_videoPlayer = gameObject.GetComponent<MemberCardVideoPlayer>();
				if (_videoPlayer == null)
				{
					_videoPlayer = gameObject.AddComponent<MemberCardVideoPlayer>();
				}
				_videoPlayer.SetVideoTarget(gameObject.GetComponent<Graphic>());
				_videoPlayer.SetOverrideShaderName("Sirius/Live/LiveSofdecSoftMaskable");
			}
			return _videoPlayer;
		}

		public void PrepareVideoTransition()
		{
			if (_videoTransition == null && !(_transitionAnimator == null) && !(_transitionClip == null))
			{
				_videoTransition = new MemberCardVideoTransition(_transitionAnimator, _transitionClip);
			}
		}

		public void ScheduleVideoTransition(double handoffSeconds)
		{
			_videoTransition?.Schedule(handoffSeconds);
		}

		public void TickVideoTransition(double playbackClockSeconds)
		{
			_videoTransition?.Tick(playbackClockSeconds);
		}

		public void ResetVideoTransition()
		{
			_videoTransition?.Reset();
		}

		public void SetVideoFaceCenterPivot(Vector2? faceCenterPivot)
		{
			float y;
			float x2;
			if (faceCenterPivot.HasValue)
			{
				float x = faceCenterPivot.GetValueOrDefault().x;
				y = faceCenterPivot.GetValueOrDefault().y;
				x2 = x;
			}
			else
			{
				x2 = DefaultFaceCenterPivot.x;
				y = DefaultFaceCenterPivot.y;
			}
			_videoFaceCenterPivot = new Vector2
			{
				x = x2,
				y = y
			};
		}

		public void SetVideoVisible(bool visible)
		{
			if (_videoImage == null)
			{
				return;
			}
			if (visible)
			{
				ApplyVideoLayout();
			}
			_videoImage.gameObject.SetActive(visible);
			_videoImage.SetActive(visible);
			int currentIndex = _currentIndex;
			if ((uint)currentIndex >> 31 << 31 == 0)
			{
				Image[] images = _images;
				if (currentIndex < images.Length)
				{
					images[currentIndex].gameObject.SetActive(!visible);
				}
			}
		}

		[AsyncStateMachine(typeof(_003CRenderMovieMaterialsOneFrame_003Ed__28))]
		public UniTask RenderMovieMaterialsOneFrame(CancellationToken ct)
		{
			_003CRenderMovieMaterialsOneFrame_003Ed__28 obj = new _003CRenderMovieMaterialsOneFrame_003Ed__28
			{
				_003C_003E1__state = -1,
				_003C_003E4__this = this,
				ct = ct
			};
			obj.MoveNext();
			return ((AsyncUniTaskMethodBuilder)obj._003C_003Et__builder).Task;
		}

		private void ApplyVideoLayout()
		{
			if (_videoPlayer == null)
			{
				return;
			}
			Vector2 partDisplaySize = _videoPlayer.GetPartDisplaySize(MemberCardVideoPart.Live2DIn);
			if (!(partDisplaySize.x <= 0f) && !(partDisplaySize.y <= 0f))
			{
				RectTransform currentStillRectTransform = GetCurrentStillRectTransform();
				if (!(currentStillRectTransform == null))
				{
					RectTransform rectTransform = _videoImage.RectTransform;
					Vector2 sizeDelta = rectTransform.sizeDelta;
					Vector2 scaleUnderCanvas = GetScaleUnderCanvas(rectTransform);
					float x = ClampPivotAxis(_videoFaceCenterPivot.x, DefaultFaceCenterPivot.x, _videoFaceAlignMaxOffset.x, sizeDelta.x * scaleUnderCanvas.x);
					float y = ClampPivotAxis(_videoFaceCenterPivot.y, DefaultFaceCenterPivot.y, _videoFaceAlignMaxOffset.y, partDisplaySize.y * sizeDelta.x / partDisplaySize.x * scaleUnderCanvas.y);
					rectTransform.pivot = new Vector2
					{
						x = x,
						y = y
					};
					rectTransform.position = currentStillRectTransform.position;
				}
			}
		}

		private static Vector2 GetScaleUnderCanvas(RectTransform rectTransform)
		{
			Vector3 localScale = rectTransform.localScale;
			Vector3 localScale2 = rectTransform.localScale;
			Canvas componentInParent = rectTransform.GetComponentInParent<Canvas>(includeInactive: true);
			float num;
			float num2;
			Transform transform;
			Transform transform2;
			if (!(componentInParent != null))
			{
				float x = localScale.x;
				num = localScale2.y;
				num2 = x;
				transform = null;
				transform2 = rectTransform;
			}
			else
			{
				transform = componentInParent.transform;
				float x2 = localScale.x;
				num = localScale2.y;
				num2 = x2;
				transform2 = rectTransform;
			}
			while (true)
			{
				transform2 = transform2.parent;
				if (!(transform2 != null))
				{
					break;
				}
				if (!(transform2 != transform))
				{
					return new Vector2
					{
						x = num2,
						y = num
					};
				}
				Vector3 localScale3 = transform2.localScale;
				Vector3 localScale4 = transform2.localScale;
				float num3 = num2 * localScale3.x;
				num *= localScale4.y;
				num2 = num3;
			}
			return new Vector2
			{
				x = num2,
				y = num
			};
		}

		private static float ClampPivotAxis(float pivot, float defaultPivot, float maxOffset, float displaySize)
		{
			if (maxOffset <= 0f)
			{
				return pivot;
			}
			if (displaySize <= 0f)
			{
				return pivot;
			}
			return ((pivot - defaultPivot < -(maxOffset / displaySize)) ? (-(maxOffset / displaySize)) : ((!(pivot - defaultPivot > maxOffset / displaySize)) ? (pivot - defaultPivot) : (maxOffset / displaySize))) + defaultPivot;
		}

		private RectTransform GetCurrentStillRectTransform()
		{
			int currentIndex = _currentIndex;
			if ((uint)currentIndex >> 31 << 31 == 0)
			{
				Image[] images = _images;
				if (currentIndex >= images.Length)
				{
					return null;
				}
				return images[currentIndex].rectTransform;
			}
			return null;
		}
	}
}
