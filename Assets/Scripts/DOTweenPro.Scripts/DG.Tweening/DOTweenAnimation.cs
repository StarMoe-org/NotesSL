using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using DG.Tweening.Core;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace DG.Tweening
{
	[AddComponentMenu("DOTween/DOTween Animation")]
	public class DOTweenAnimation : ABSAnimationComponent
	{
		public enum AnimationType
		{
			None,
			Move,
			LocalMove,
			Rotate,
			LocalRotate,
			Scale,
			Color,
			Fade,
			Text,
			PunchPosition,
			PunchRotation,
			PunchScale,
			ShakePosition,
			ShakeRotation,
			ShakeScale,
			CameraAspect,
			CameraBackgroundColor,
			CameraFieldOfView,
			CameraOrthoSize,
			CameraPixelRect,
			CameraRect,
			UIWidthHeight
		}

		public enum TargetType
		{
			Unset,
			Camera,
			CanvasGroup,
			Image,
			Light,
			RectTransform,
			Renderer,
			SpriteRenderer,
			Rigidbody,
			Rigidbody2D,
			Text,
			Transform,
			tk2dBaseSprite,
			tk2dTextMesh,
			TextMeshPro,
			TextMeshProUGUI
		}

		public bool targetIsSelf = true;

		public GameObject targetGO;

		public bool tweenTargetIsTargetGO = true;

		public float delay;

		public float duration = 1f;

		public Ease easeType = Ease.OutQuad;

		public AnimationCurve easeCurve;

		public LoopType loopType;

		public int loops;

		public string id;

		public bool isRelative;

		public bool isFrom;

		public bool isIndependentUpdate;

		public bool autoKill;

		public bool isValid;

		public Component target;

		public AnimationType animationType;

		public TargetType targetType;

		public TargetType forcedTargetType;

		public bool useTargetAsV3;

		public float endValueFloat;

		public Vector3 endValueV3;

		public Vector2 endValueV2;

		public Color endValueColor;

		public string endValueString;

		public Rect endValueRect;

		public Transform endValueTransform;

		public bool optionalBool0;

		public bool optionalBool1;

		public float optionalFloat0;

		public int optionalInt0;

		public RotateMode optionalRotationMode;

		public ScrambleMode optionalScrambleMode;

		public ShakeRandomnessMode optionalShakeRandomnessMode;

		public string optionalString;

		private int _playCount;

		public void CreateTween(bool regenerateIfExists = false, bool andPlay = true)
		{
			string arg2;
			string format2;
			if (isValid)
			{
				Tween tween = base.tween;
				if (tween != null)
				{
					if (tween.active)
					{
						if (!regenerateIfExists)
						{
							return;
						}
						tween.Kill();
					}
					base.tween = null;
				}
				GameObject gameObject = ((!targetIsSelf) ? targetGO : base.gameObject);
				if (!(target == null) && !(gameObject == null))
				{
					TargetType targetType = forcedTargetType;
					if (targetType == TargetType.Unset)
					{
						targetType = this.targetType;
						if (targetType == TargetType.Unset)
						{
							targetType = (this.targetType = TypeToDOTargetType(target.GetType()));
						}
					}
					else
					{
						this.targetType = targetType;
					}
					AnimationType animationType = this.animationType;
					if ((uint)(animationType + -1) <= 20u)
					{
						Tweener tweener;
						string arg;
						string format;
						TargetType targetType3;
						Component component24;
						Vector3 endValue16;
						float num20;
						bool snapping3;
						Transform transform6;
						switch (animationType + -1)
						{
						case AnimationType.CameraRect:
						{
							bool flag9 = optionalBool0;
							Component component12 = target;
							float x2;
							float y2;
							if (flag9)
							{
								if (component12 is not null && !(component12 is RectTransform))
								{
									throw new InvalidCastException();
								}
								RectTransform rectTransform3 = component12 as RectTransform;
								x2 = endValueFloat;
								y2 = x2;
							}
							else
							{
								if (component12 is not null && !(component12 is RectTransform))
								{
									throw new InvalidCastException();
								}
								RectTransform rectTransform4 = component12 as RectTransform;
								x2 = endValueV2.x;
								y2 = endValueV2.y;
							}
							tweener = DOTweenModuleUI.DOSizeDelta(duration: duration, target: (RectTransform)component12, endValue: new Vector2
							{
								x = x2,
								y = y2
							});
							goto IL_1f1a;
						}
						case AnimationType.CameraPixelRect:
						{
							Rect endValue6 = endValueRect;
							Component component10 = target;
							float num8 = duration;
							if (component10 is not null && !(component10 is Camera))
							{
								throw new InvalidCastException();
							}
							tweener = (component10 as Camera).DORect(endValue6, num8);
							goto IL_1f1a;
						}
						case AnimationType.CameraOrthoSize:
						{
							Rect endValue17 = endValueRect;
							Component component25 = target;
							float num21 = duration;
							if (component25 is not null && !(component25 is Camera))
							{
								throw new InvalidCastException();
							}
							tweener = (component25 as Camera).DOPixelRect(endValue17, num21);
							goto IL_1f1a;
						}
						case AnimationType.CameraFieldOfView:
						{
							Component component26 = target;
							float endValue18 = endValueFloat;
							float num22 = duration;
							if (component26 is not null && !(component26 is Camera))
							{
								throw new InvalidCastException();
							}
							tweener = (component26 as Camera).DOOrthoSize(endValue18, num22);
							goto IL_1f1a;
						}
						case AnimationType.CameraBackgroundColor:
						{
							Component component27 = target;
							float endValue19 = endValueFloat;
							float num23 = duration;
							if (component27 is not null && !(component27 is Camera))
							{
								throw new InvalidCastException();
							}
							tweener = (component27 as Camera).DOFieldOfView(endValue19, num23);
							goto IL_1f1a;
						}
						case AnimationType.CameraAspect:
						{
							Color endValue5 = endValueColor;
							Component component9 = target;
							float num7 = duration;
							if (component9 is not null && !(component9 is Camera))
							{
								throw new InvalidCastException();
							}
							tweener = (component9 as Camera).DOColor(endValue5, num7);
							goto IL_1f1a;
						}
						case AnimationType.ShakeScale:
						{
							Component component19 = target;
							float endValue13 = endValueFloat;
							float num15 = duration;
							if (component19 is not null && !(component19 is Camera))
							{
								throw new InvalidCastException();
							}
							tweener = (component19 as Camera).DOAspect(endValue13, num15);
							goto IL_1f1a;
						}
						case AnimationType.ShakeRotation:
							tweener = gameObject.transform.DOShakeScale(strength: endValueV3, duration: duration, vibrato: optionalInt0, randomness: optionalFloat0, fadeOut: optionalBool1, randomnessMode: optionalShakeRandomnessMode);
							goto IL_1f1a;
						case AnimationType.ShakePosition:
							tweener = gameObject.transform.DOShakeRotation(strength: endValueV3, duration: duration, vibrato: optionalInt0, randomness: optionalFloat0, fadeOut: optionalBool1, randomnessMode: optionalShakeRandomnessMode);
							goto IL_1f1a;
						case AnimationType.PunchScale:
							if (targetType != TargetType.RectTransform)
							{
								if (targetType != TargetType.Transform)
								{
									break;
								}
								Component component7 = target;
								float num5 = duration;
								Vector3 strength = endValueV3;
								int vibrato = optionalInt0;
								float randomness = optionalFloat0;
								bool snapping = optionalBool0;
								bool fadeOut = optionalBool1;
								ShakeRandomnessMode randomnessMode = optionalShakeRandomnessMode;
								Transform transform3 = component7 as Transform;
								if (component7 is not null)
								{
									bool flag5 = component7 is Transform;
									if (!flag5)
									{
										throw new InvalidCastException();
									}
									if (!flag5)
									{
										throw new InvalidCastException();
									}
								}
								tweener = transform3.DOShakePosition(num5, strength, vibrato, randomness, snapping, fadeOut, randomnessMode);
							}
							else
							{
								float x = endValueV3.x;
								float y = endValueV3.y;
								Component component8 = target;
								float num6 = duration;
								int vibrato2 = optionalInt0;
								float randomness2 = optionalFloat0;
								bool flag6 = optionalBool0;
								bool flag7 = optionalBool1;
								ShakeRandomnessMode randomnessMode2 = optionalShakeRandomnessMode;
								if (component8 is not null && !(component8 is RectTransform))
								{
									throw new InvalidCastException();
								}
								tweener = (component8 as RectTransform).DOShakeAnchorPos(num6, new Vector2
								{
									x = x,
									y = y
								}, vibrato2, randomness2, flag6, flag7, randomnessMode2);
							}
							goto IL_1f1a;
						case AnimationType.PunchRotation:
							tweener = gameObject.transform.DOPunchScale(endValueV3, duration, optionalInt0, optionalFloat0);
							goto IL_1f1a;
						case AnimationType.PunchPosition:
							tweener = gameObject.transform.DOPunchRotation(endValueV3, duration, optionalInt0, optionalFloat0);
							goto IL_1f1a;
						case AnimationType.Text:
							if (targetType != TargetType.RectTransform)
							{
								if (targetType != TargetType.Transform)
								{
									break;
								}
								Component component21 = target;
								Vector3 punch = endValueV3;
								float num17 = duration;
								int vibrato3 = optionalInt0;
								float elasticity = optionalFloat0;
								bool snapping2 = optionalBool0;
								Transform transform5 = component21 as Transform;
								if (component21 is not null)
								{
									bool flag15 = component21 is Transform;
									if (!flag15)
									{
										throw new InvalidCastException();
									}
									if (!flag15)
									{
										throw new InvalidCastException();
									}
								}
								tweener = transform5.DOPunchPosition(punch, num17, vibrato3, elasticity, snapping2);
							}
							else
							{
								float x3 = endValueV3.x;
								float y3 = endValueV3.y;
								Component component22 = target;
								float num18 = duration;
								int vibrato4 = optionalInt0;
								float elasticity2 = optionalFloat0;
								bool flag16 = optionalBool0;
								if (component22 is not null && !(component22 is RectTransform))
								{
									throw new InvalidCastException();
								}
								tweener = (component22 as RectTransform).DOPunchAnchorPos(new Vector2
								{
									x = x3,
									y = y3
								}, num18, vibrato4, elasticity2, flag16);
							}
							goto IL_1f1a;
						case AnimationType.Fade:
						{
							if (targetType != TargetType.Text)
							{
								break;
							}
							Component component20 = target;
							string endValue14 = endValueString;
							float num16 = duration;
							bool richTextEnabled = optionalBool0;
							ScrambleMode scrambleMode = optionalScrambleMode;
							string scrambleChars = optionalString;
							Text text3 = component20 as Text;
							if (component20 is not null)
							{
								bool flag14 = component20 is Text;
								if (!flag14)
								{
									throw new InvalidCastException();
								}
								if (!flag14)
								{
									throw new InvalidCastException();
								}
							}
							tweener = text3.DOText(endValue14, num16, richTextEnabled, scrambleMode, scrambleChars);
							goto IL_1f1a;
						}
						case AnimationType.Color:
							isRelative = false;
							if (targetType <= TargetType.RectTransform)
							{
								if (targetType != TargetType.CanvasGroup)
								{
									if (targetType != TargetType.Image)
									{
										if (targetType != TargetType.Light)
										{
											break;
										}
										Component component13 = target;
										float endValue8 = endValueFloat;
										float num10 = duration;
										if (component13 is not null && !(component13 is Light))
										{
											throw new InvalidCastException();
										}
										tweener = (component13 as Light).DOIntensity(endValue8, num10);
									}
									else
									{
										Component component14 = target;
										float endValue9 = endValueFloat;
										float num11 = duration;
										Graphic graphic2 = component14 as Graphic;
										if (component14 is not null)
										{
											bool flag10 = component14 is Graphic;
											if (!flag10)
											{
												throw new InvalidCastException();
											}
											if (!flag10)
											{
												throw new InvalidCastException();
											}
										}
										tweener = graphic2.DOFade(endValue9, num11);
									}
								}
								else
								{
									Component component15 = target;
									float endValue10 = endValueFloat;
									float num12 = duration;
									if (component15 is not null && !(component15 is CanvasGroup))
									{
										throw new InvalidCastException();
									}
									tweener = (component15 as CanvasGroup).DOFade(endValue10, num12);
								}
							}
							else if (targetType != TargetType.Text)
							{
								if (targetType != TargetType.SpriteRenderer)
								{
									if (targetType != TargetType.Renderer)
									{
										break;
									}
									Component component16 = target;
									Renderer renderer4 = component16 as Renderer;
									if (component16 is not null)
									{
										bool flag11 = component16 is Renderer;
										if (!flag11)
										{
											throw new InvalidCastException();
										}
										if (!flag11)
										{
											throw new InvalidCastException();
										}
									}
									Renderer renderer5 = renderer4;
									if (renderer5 is null)
									{
										throw new NullReferenceException();
									}
									if (renderer5 is not null)
									{
										bool flag12 = component16 is Renderer;
										if (!flag12)
										{
											throw new InvalidCastException();
										}
										Renderer renderer6 = renderer4;
										if (!flag12)
										{
											throw new InvalidCastException();
										}
									}
									tweener = renderer5.material.DOFade(endValueFloat, duration);
								}
								else
								{
									Component component17 = target;
									float endValue11 = endValueFloat;
									float num13 = duration;
									if (component17 is not null && !(component17 is SpriteRenderer))
									{
										throw new InvalidCastException();
									}
									tweener = (component17 as SpriteRenderer).DOFade(endValue11, num13);
								}
							}
							else
							{
								Component component18 = target;
								float endValue12 = endValueFloat;
								float num14 = duration;
								Text text2 = component18 as Text;
								if (component18 is not null)
								{
									bool flag13 = component18 is Text;
									if (!flag13)
									{
										throw new InvalidCastException();
									}
									if (!flag13)
									{
										throw new InvalidCastException();
									}
								}
								tweener = text2.DOFade(endValue12, num14);
							}
							goto IL_1f1a;
						case AnimationType.Scale:
							isRelative = false;
							if (targetType > TargetType.RectTransform)
							{
								if (targetType != TargetType.Text)
								{
									if (targetType != TargetType.SpriteRenderer)
									{
										if (targetType != TargetType.Renderer)
										{
											break;
										}
										Component component2 = target;
										Renderer renderer = component2 as Renderer;
										if (component2 is not null)
										{
											bool flag = component2 is Renderer;
											if (!flag)
											{
												throw new InvalidCastException();
											}
											if (!flag)
											{
												throw new InvalidCastException();
											}
										}
										Renderer renderer2 = renderer;
										if (renderer2 is null)
										{
											throw new NullReferenceException();
										}
										if (renderer2 is not null)
										{
											bool flag2 = component2 is Renderer;
											if (!flag2)
											{
												throw new InvalidCastException();
											}
											Renderer renderer3 = renderer;
											if (!flag2)
											{
												throw new InvalidCastException();
											}
										}
										tweener = renderer2.material.DOColor(endValueColor, duration);
									}
									else
									{
										Color endValue = endValueColor;
										Component component3 = target;
										float num = duration;
										if (component3 is not null && !(component3 is SpriteRenderer))
										{
											throw new InvalidCastException();
										}
										tweener = (component3 as SpriteRenderer).DOColor(endValue, num);
									}
								}
								else
								{
									Component component4 = target;
									Color endValue2 = endValueColor;
									float num2 = duration;
									Text text = component4 as Text;
									if (component4 is not null)
									{
										bool flag3 = component4 is Text;
										if (!flag3)
										{
											throw new InvalidCastException();
										}
										if (!flag3)
										{
											throw new InvalidCastException();
										}
									}
									tweener = text.DOColor(endValue2, num2);
								}
							}
							else if (targetType != TargetType.Image)
							{
								if (targetType != TargetType.Light)
								{
									break;
								}
								Color endValue3 = endValueColor;
								Component component5 = target;
								float num3 = duration;
								if (component5 is not null && !(component5 is Light))
								{
									throw new InvalidCastException();
								}
								tweener = (component5 as Light).DOColor(endValue3, num3);
							}
							else
							{
								Component component6 = target;
								Color endValue4 = endValueColor;
								float num4 = duration;
								Graphic graphic = component6 as Graphic;
								if (component6 is not null)
								{
									bool flag4 = component6 is Graphic;
									if (!flag4)
									{
										throw new InvalidCastException();
									}
									if (!flag4)
									{
										throw new InvalidCastException();
									}
								}
								tweener = graphic.DOColor(endValue4, num4);
							}
							goto IL_1f1a;
						case AnimationType.LocalRotate:
						{
							Transform transform7 = gameObject.transform;
							float x4;
							float y4;
							float z;
							if (optionalBool0)
							{
								x4 = endValueFloat;
								y4 = x4;
								z = x4;
							}
							else
							{
								x4 = endValueV3.x;
								y4 = endValueV3.y;
								z = endValueV3.z;
							}
							tweener = ShortcutExtensions.DOScale(transform7, new Vector3
							{
								x = x4,
								y = y4,
								z = z
							}, duration);
							goto IL_1f1a;
						}
						case AnimationType.Rotate:
							tweener = gameObject.transform.DOLocalRotate(endValueV3, duration, optionalRotationMode);
							goto IL_1f1a;
						case AnimationType.LocalMove:
						{
							if (targetType != TargetType.Rigidbody && targetType != TargetType.Rigidbody2D && targetType != TargetType.Transform)
							{
								break;
							}
							Component component11 = target;
							Vector3 endValue7 = endValueV3;
							float num9 = duration;
							RotateMode mode = optionalRotationMode;
							Transform transform4 = component11 as Transform;
							if (component11 is not null)
							{
								bool flag8 = component11 is Transform;
								if (!flag8)
								{
									throw new InvalidCastException();
								}
								if (!flag8)
								{
									throw new InvalidCastException();
								}
							}
							tweener = transform4.DORotate(endValue7, num9, mode);
							goto IL_1f1a;
						}
						case AnimationType.Move:
							tweener = gameObject.transform.DOLocalMove(endValueV3, duration, optionalBool0);
							goto IL_1f1a;
						default:
							{
								if (useTargetAsV3)
								{
									Transform transform = endValueTransform;
									isRelative = false;
									if (transform == null)
									{
										arg = base.gameObject.name;
										format = "{0} :: This tween's TO target is NULL, a Vector3 of (0,0,0) will be used instead";
										goto IL_1bb1;
									}
									TargetType targetType2 = this.targetType;
									Transform transform2 = endValueTransform;
									if (targetType2 == TargetType.RectTransform)
									{
										RectTransform rectTransform = ((transform2 is null) ? null : (transform2 as RectTransform));
										if (rectTransform == null)
										{
											arg = base.gameObject.name;
											format = "{0} :: This tween's TO target should be a RectTransform, a Vector3 of (0,0,0) will be used instead";
											goto IL_1bb1;
										}
										Component component = target;
										RectTransform rectTransform2 = ((component is null) ? null : (component as RectTransform));
										if (rectTransform2 == null)
										{
											Debug.LogWarning($"{base.gameObject.name} :: This tween's target and TO target are not of the same type. Please reassign the values", base.gameObject);
										}
										else
										{
											Vector2 vector = DOTweenModuleUI.Utils.SwitchToRectTransform(rectTransform, rectTransform2);
											endValueV3 = new Vector3
											{
												x = vector.x,
												y = vector.y
											};
										}
									}
									else
									{
										endValueV3 = transform2.position;
									}
								}
								goto IL_1d16;
							}
							IL_1bb1:
							Debug.LogWarning(string.Format(format, arg), base.gameObject);
							endValueV3 = Vector3.zero;
							goto IL_1d16;
							IL_1f1a:
							base.tween = tweener;
							break;
							IL_1d16:
							targetType3 = this.targetType;
							if (targetType3 <= TargetType.Rigidbody)
							{
								if (targetType3 == TargetType.RectTransform)
								{
									Vector3 endValue15 = endValueV3;
									Component component23 = target;
									float num19 = duration;
									bool flag17 = optionalBool0;
									if (component23 is not null && !(component23 is RectTransform))
									{
										throw new InvalidCastException();
									}
									tweener = (component23 as RectTransform).DOAnchorPos3D(endValue15, num19, flag17);
									goto IL_1f1a;
								}
								if (targetType3 != TargetType.Rigidbody)
								{
									break;
								}
							}
							else if (targetType3 != TargetType.Rigidbody2D && targetType3 != TargetType.Transform)
							{
								break;
							}
							component24 = target;
							endValue16 = endValueV3;
							num20 = duration;
							snapping3 = optionalBool0;
							transform6 = component24 as Transform;
							if (component24 is not null)
							{
								bool flag18 = component24 is Transform;
								if (!flag18)
								{
									throw new InvalidCastException();
								}
								if (!flag18)
								{
									throw new InvalidCastException();
								}
							}
							tweener = transform6.DOMove(endValue16, num20, snapping3);
							goto IL_1f1a;
						}
					}
					Tween tween2 = base.tween;
					if (tween2 == null)
					{
						return;
					}
					bool flag19 = isFrom;
					bool flag20 = isRelative;
					if (flag19)
					{
						if (!(tween2 is Tweener))
						{
							throw new InvalidCastException();
						}
						Tweener tweener2 = (tween2 as Tweener).From(flag20);
					}
					else
					{
						Tween tween3 = tween2.SetRelative(flag20);
					}
					Tween tween4 = TweenSettingsExtensions.SetTarget(target: targetIsSelf ? base.gameObject : (tweenTargetIsTargetGO ? targetGO : base.gameObject), t: base.tween).SetDelay(delay).SetLoops(loopType: loopType, loops: loops)
						.SetAutoKill(autoKill)
						.OnKill(() =>
						{
							base.tween = null;
						});
					if (isSpeedBased)
					{
						Tween tween5 = base.tween.SetSpeedBased();
					}
					Ease ease = easeType;
					Tween t = base.tween;
					if (ease == Ease.INTERNAL_Custom)
					{
						Tween tween6 = t.SetEase(easeCurve);
					}
					else
					{
						Tween tween7 = t.SetEase(ease);
					}
					if (!string.IsNullOrEmpty(id))
					{
						Tween tween8 = base.tween.SetId(id);
					}
					Tween tween9 = base.tween.SetUpdate(isIndependentUpdate);
					if (hasOnStart)
					{
						UnityEvent unityEvent = onStart;
						if (unityEvent != null)
						{
							Tween tween10 = base.tween.OnStart(unityEvent.Invoke);
						}
					}
					else
					{
						onStart = null;
					}
					if (hasOnPlay)
					{
						UnityEvent unityEvent2 = onPlay;
						if (unityEvent2 != null)
						{
							Tween tween11 = base.tween.OnPlay(unityEvent2.Invoke);
						}
					}
					else
					{
						onPlay = null;
					}
					if (hasOnUpdate)
					{
						UnityEvent unityEvent3 = onUpdate;
						if (unityEvent3 != null)
						{
							Tween tween12 = base.tween.OnUpdate(unityEvent3.Invoke);
						}
					}
					else
					{
						onUpdate = null;
					}
					if (hasOnStepComplete)
					{
						UnityEvent unityEvent4 = onStepComplete;
						if (unityEvent4 != null)
						{
							Tween tween13 = base.tween.OnStepComplete(unityEvent4.Invoke);
						}
					}
					else
					{
						onStepComplete = null;
					}
					if (hasOnComplete)
					{
						UnityEvent unityEvent5 = onComplete;
						if (unityEvent5 != null)
						{
							Tween tween14 = base.tween.OnComplete(unityEvent5.Invoke);
						}
					}
					else
					{
						onComplete = null;
					}
					if (hasOnRewind)
					{
						UnityEvent unityEvent6 = onRewind;
						if (unityEvent6 != null)
						{
							Tween tween15 = base.tween.OnRewind(unityEvent6.Invoke);
						}
					}
					else
					{
						onRewind = null;
					}
					Tween t2 = base.tween;
					if (andPlay)
					{
						Tween tween16 = t2.Play();
					}
					else
					{
						Tween tween17 = t2.Pause();
					}
					if (hasOnTweenCreated)
					{
						onTweenCreated?.Invoke();
					}
					return;
				}
				if (targetIsSelf)
				{
					if (!(target == null))
					{
						arg2 = base.gameObject.name;
						format2 = "{0} :: This DOTweenAnimation's target/GameObject is unset: the tween will not be created.";
					}
					else
					{
						arg2 = base.gameObject.name;
						format2 = "{0} :: This DOTweenAnimation's target is NULL, because the animation was created with a DOTween Pro version older than 0.9.255. To fix this, exit Play mode then simply select this object, and it will update automatically";
					}
				}
				else
				{
					arg2 = base.gameObject.name;
					format2 = "{0} :: This DOTweenAnimation's target/GameObject is unset: the tween will not be created.";
				}
			}
			else
			{
				if (!regenerateIfExists)
				{
					return;
				}
				arg2 = base.gameObject.name;
				format2 = "{0} :: This DOTweenAnimation isn't valid and its tween won't be created";
			}
			Debug.LogWarning(string.Format(format2, arg2), base.gameObject);
		}

		public override void DORestart()
		{
			DORestart(fromHere: false);
		}

		public override void DORestart(bool fromHere)
		{
			Tween tween = base.tween;
			_playCount = -1;
			if (tween != null)
			{
				if (fromHere && isRelative)
				{
					ReEvaluateRelativeTween();
				}
				DOTween.Restart(targetIsSelf ? gameObject : (tweenTargetIsTargetGO ? targetGO : gameObject));
			}
			else if (Debugger.logPriority >= 2)
			{
				Debugger.LogNullTween(base.tween);
			}
		}

		public override void DOKill()
		{
			int num = DOTween.Kill(targetIsSelf ? gameObject : (tweenTargetIsTargetGO ? targetGO : gameObject));
			tween = null;
		}

		public static TargetType TypeToDOTargetType(Type t)
		{
			string text = t.ToString();
			int num = text.LastIndexOf(".");
			if (num != -1)
			{
				text = text.Substring(num + 1);
			}
			if (text.IndexOf("Renderer") != -1)
			{
				text = ((!(text != "SpriteRenderer")) ? text : "Renderer");
			}
			if (!(text == "RawImage"))
			{
				if (text == "Graphic")
				{
					text = "Image";
				}
			}
			else
			{
				text = "Image";
			}
			object obj = Enum.Parse(typeof(TargetType), text);
			if (obj == null)
			{
				throw new NullReferenceException();
			}
			return (TargetType)obj;
		}

		private void ReEvaluateRelativeTween()
		{
			GameObject gameObject = ((!targetIsSelf) ? targetGO : base.gameObject);
			if (gameObject == null)
			{
				Debug.LogWarning($"{base.gameObject.name} :: This DOTweenAnimation's target/GameObject is unset: the tween will not be created.", base.gameObject);
				return;
			}
			switch (animationType)
			{
			case AnimationType.Move:
			{
				Tween tween2 = base.tween;
				Vector3 position = gameObject.transform.position;
				float z2 = endValueV3.z;
				float x2 = endValueV3.x;
				float y2 = endValueV3.y;
				Vector3 vector2 = new Vector3
				{
					x = position.x + x2,
					y = position.y + y2,
					z = position.z + z2
				};
				Tweener tweener2 = ((Tweener)tween2).ChangeEndValue(vector2, snapStartValue: true);
				break;
			}
			case AnimationType.LocalMove:
			{
				Tween tween = base.tween;
				Vector3 localPosition = gameObject.transform.localPosition;
				float z = endValueV3.z;
				float x = endValueV3.x;
				float y = endValueV3.y;
				Vector3 vector = new Vector3
				{
					x = localPosition.x + x,
					y = localPosition.y + y,
					z = localPosition.z + z
				};
				Tweener tweener = ((Tweener)tween).ChangeEndValue(vector, snapStartValue: true);
				break;
			}
			}
		}
	}
}
