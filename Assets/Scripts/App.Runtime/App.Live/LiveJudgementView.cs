using System;
using System.Collections.Generic;
using App.LiveBase;
using App.LiveLogic;
using App.LiveLogic.Gekisou;
using FTLiveSimulator;
using Fwk.UI;
using SiriusAsset;
using UnityEngine;

namespace App.Live
{
	public class LiveJudgementView : UIPart
	{
		[SerializeField]
		private RectTransform _judgementEffectParent;

		[SerializeField]
		private Vector2 _centerAnchoredPosition;

		[SerializeField]
		private float _pattern2VerticalOffset;

		[SerializeField]
		private UILiveNoteJudgeEffectView _judgeEffectViewPrefab;

		[SerializeField]
		private float _showDuration;

		[SerializeField]
		private float _subScale;

		private bool _isTapAdjustMeasureMode;

		private float _accuracyOnePercentMs;

		private IReadOnlyLiveJudgementViewSettings _judgementViewSettings;

		private IReadOnlyLiveNoteJudgementRoot _judgementRoot;

		private RectTransform _laneAreaRect;

		private RectTransform _parentCanvasTransform;

		private Camera _laneRenderCamera;

		private Camera _canvasRenderCamera;

		private Vector3 _scaleCache;

		private List<UILiveNoteJudgeEffectView> _judgeResultPool;

		private IReadOnlyDictionary<NoteSimulateJudgement, Sprite> _judgementSprites;

		private LiveJudgementSpriteAsset _judgementSpriteAsset;

		private GekisouJudgeSpriteAsset _gekisouJudgeSpriteAsset;

		private bool IsShowJudgeResult
		{
			get
			{
				IReadOnlyLiveJudgementViewSettings judgementViewSettings = _judgementViewSettings;
				if (judgementViewSettings != null)
				{
					return judgementViewSettings.JudgeResultPositionType != JudgeResultPositionType.None;
				}
				return true;
			}
		}

		private bool IsJudgeOffsetMsDisplay => _judgementViewSettings?.IsJudgeOffsetMsDisplay ?? false;

		public void Initialize(LiveJudgementSpriteAsset judgementSpriteAsset, GekisouJudgeSpriteAsset gekisouJudgeSpriteAsset, int accuracyOnePercentMs, IReadOnlyLiveJudgementViewSettings judgementViewSettings, IReadOnlyLiveNoteJudgementRoot judgementRoot, Camera laneRenderCamera, RectTransform laneAreaRect)
		{
			_judgementViewSettings = judgementViewSettings;
			_accuracyOnePercentMs = accuracyOnePercentMs;
			_scaleCache = transform.localScale;
			Canvas componentInParent = GetComponentInParent<Canvas>();
			_parentCanvasTransform = componentInParent.GetComponent<RectTransform>();
			_canvasRenderCamera = componentInParent.worldCamera;
			_laneRenderCamera = laneRenderCamera;
			_laneAreaRect = laneAreaRect;
			_judgementRoot = judgementRoot;
			_judgementSpriteAsset = judgementSpriteAsset;
			_gekisouJudgeSpriteAsset = gekisouJudgeSpriteAsset;
			Dictionary<NoteSimulateJudgement, Sprite> dictionary = new Dictionary<NoteSimulateJudgement, Sprite>();
			dictionary.Add(NoteSimulateJudgement.Perfect, judgementSpriteAsset.PerfectSprite);
			dictionary.Add(NoteSimulateJudgement.Great, judgementSpriteAsset.GreatSprite);
			dictionary.Add(NoteSimulateJudgement.Good, judgementSpriteAsset.GoodSprite);
			dictionary.Add(NoteSimulateJudgement.Bad, judgementSpriteAsset.BadSprite);
			dictionary.Add(NoteSimulateJudgement.Miss, judgementSpriteAsset.MissSprite);
			dictionary.Add(NoteSimulateJudgement.Just, judgementSpriteAsset.JustSprite);
			_judgementSprites = dictionary;
			List<UILiveNoteJudgeEffectView> judgeResultPool = _judgeResultPool;
			if (judgeResultPool != null)
			{
				foreach (UILiveNoteJudgeEffectView item in judgeResultPool)
				{
					item.KillTweens();
					UnityEngine.Object.Destroy(item.gameObject);
				}
				_judgeResultPool.Clear();
			}
			else
			{
				_judgeResultPool = new List<UILiveNoteJudgeEffectView>();
			}
			JudgeResultPositionType judgeResultPositionType = _judgementViewSettings.JudgeResultPositionType;
			if (judgeResultPositionType != JudgeResultPositionType.Center && judgeResultPositionType != JudgeResultPositionType.Lane)
			{
				return;
			}
			int num = ((judgeResultPositionType == JudgeResultPositionType.Center) ? 1 : ((((judgeResultPositionType == JudgeResultPositionType.Lane) ? 1 : 0) & 1) << 3));
			while (true)
			{
				_judgeResultPool.Add(CreateJudgeResultView());
				if (num == 1)
				{
					break;
				}
				num += -1;
			}
		}

		protected override void OnKilled()
		{
			List<UILiveNoteJudgeEffectView> judgeResultPool = _judgeResultPool;
			if (judgeResultPool == null)
			{
				return;
			}
			foreach (UILiveNoteJudgeEffectView item in judgeResultPool)
			{
				item.KillTweens();
			}
		}

		public void ShowJudgement(IReadOnlyLiveExecutorFrameResult liveFrameResult, IReadOnlyGekisouFrameResult gekisouFrameResult)
		{
			if (_isTapAdjustMeasureMode)
			{
				return;
			}
			IReadOnlyLiveJudgementViewSettings judgementViewSettings = _judgementViewSettings;
			if (judgementViewSettings != null)
			{
				if (judgementViewSettings.JudgeResultPositionType != JudgeResultPositionType.Lane)
				{
					ShowJudgementCenter(liveFrameResult, gekisouFrameResult);
				}
				else
				{
					ShowJudgementLane(liveFrameResult, gekisouFrameResult);
				}
			}
			else
			{
				ShowJudgementCenter(liveFrameResult, gekisouFrameResult);
			}
		}

		private void ShowJudgementCenter(IReadOnlyLiveExecutorFrameResult liveFrameResult, IReadOnlyGekisouFrameResult gekisouFrameResult)
		{
			ReadOnlySpan<int> currentFrameJudgementNoteIdList = liveFrameResult.GetCurrentFrameJudgementNoteIdList();
			if (currentFrameJudgementNoteIdList.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				NoteSimulateJudgement judgement = liveFrameResult.GetNoteState(currentFrameJudgementNoteIdList[(int)num]).JudgementResult.Judgement;
				if (judgement != NoteSimulateJudgement.Pass && judgement != NoteSimulateJudgement.Wait)
				{
					break;
				}
				if (num + 1L == (uint)currentFrameJudgementNoteIdList.Length)
				{
					return;
				}
				num++;
			}
			GekisouMissionType gekisouMissionType = ResolveGekisouMission(gekisouFrameResult);
			SetScale(gekisouMissionType);
			bool flag = HasComboResetJudgement(liveFrameResult, currentFrameJudgementNoteIdList);
			if (!IsShowJudgeResult)
			{
				return;
			}
			UILiveNoteJudgeEffectView uILiveNoteJudgeEffectView = ResolveSingleView();
			Vector2 laneAnchoredPos = ApplyPositionPattern(_centerAnchoredPosition);
			long num2 = 0L;
			int num3 = -1;
			while (true)
			{
				int noteId = currentFrameJudgementNoteIdList[(int)num2];
				INoteSimulateJudgementResult judgementResult = liveFrameResult.GetNoteState(noteId).JudgementResult;
				NoteSimulateJudgement judgement2 = judgementResult.Judgement;
				ILiveNoteParameter noteParameter = liveFrameResult.GetNoteParameter(noteId);
				if ((uint)(judgement2 + -1) >= 2u)
				{
					if (judgement2 == NoteSimulateJudgement.Wait || judgement2 == NoteSimulateJudgement.Pass)
					{
						goto IL_0464;
					}
					if (flag)
					{
						goto IL_036b;
					}
				}
				int num4 = JudgementViewPriority.Get(judgement2);
				if (num3 < num4)
				{
					if (gekisouMissionType == GekisouMissionType.JustCount && judgement2 != NoteSimulateJudgement.Just && IsJudgementAccuracyShow(judgementResult.JudgementType))
					{
						uILiveNoteJudgeEffectView.ShowGekisou(0, laneAnchoredPos, judgement2, CalcAccuracyPercent(judgementResult.JudgementDiffTimeMs, _accuracyOnePercentMs));
					}
					else
					{
						uILiveNoteJudgeEffectView.Show(0, laneAnchoredPos, judgement2);
					}
					num3 = num4;
				}
				goto IL_036b;
				IL_0464:
				if (num2 + 1L == (uint)currentFrameJudgementNoteIdList.Length)
				{
					break;
				}
				num2++;
				continue;
				IL_036b:
				NoteSimulateJudgementTiming timing = judgementResult.Timing;
				if ((IsExecSubTweenJudgement(judgement2) || IsGekisouExecSubTweenJudgement(gekisouMissionType == GekisouMissionType.JustCount, judgement2)) && (timing != NoteSimulateJudgementTiming.None || IsNoneTimingMsDisplayEnabled()))
				{
					uILiveNoteJudgeEffectView.ShowSubTiming(timing, judgementResult.JudgementDiffTimeMs);
				}
				if (noteParameter.IsAssistJudgement)
				{
					uILiveNoteJudgeEffectView.ShowSubAssist();
				}
				goto IL_0464;
			}
		}

		private void ShowJudgementLane(IReadOnlyLiveExecutorFrameResult liveFrameResult, IReadOnlyGekisouFrameResult gekisouFrameResult)
		{
			ReadOnlySpan<int> currentFrameJudgementNoteIdList = liveFrameResult.GetCurrentFrameJudgementNoteIdList();
			GekisouMissionType gekisouMissionType = ResolveGekisouMission(gekisouFrameResult);
			SetScale(gekisouMissionType);
			bool flag = HasComboResetJudgement(liveFrameResult, currentFrameJudgementNoteIdList);
			int noteOverlapLaneBuffer = _judgementViewSettings?.NoteOverlapLaneBuffer ?? 0;
			if (currentFrameJudgementNoteIdList.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				int noteId = currentFrameJudgementNoteIdList[(int)num];
				INoteSimulateResult noteState = liveFrameResult.GetNoteState(noteId);
				INoteSimulateJudgementResult judgementResult = noteState.JudgementResult;
				NoteSimulateJudgement judgement = judgementResult.Judgement;
				if (judgement != NoteSimulateJudgement.Wait && judgement != NoteSimulateJudgement.Pass)
				{
					ILiveNoteParameter noteParameter = liveFrameResult.GetNoteParameter(noteId);
					INote note = noteState.Note;
					float laneStartFloat = note.LaneStartFloat;
					float laneEndFloat = note.LaneEndFloat;
					if (!((laneStartFloat + laneEndFloat) * 0.5f < 0f) && !((laneStartFloat + laneEndFloat) * 0.5f >= (float)_judgementRoot.LaneCount))
					{
						int laneStartIndex = note.LaneStartIndex;
						int laneEndIndex = note.LaneEndIndex;
						int laneCenterIndex = (int)((uint)((laneEndIndex + laneStartIndex < 0) ? (laneEndIndex + laneStartIndex + 1) : (laneEndIndex + laneStartIndex)) >> 1 << 1) >> 1;
						UILiveNoteJudgeEffectView uILiveNoteJudgeEffectView = ResolvePooledView(laneCenterIndex, noteOverlapLaneBuffer);
						Vector2 laneAnchoredPos = ConvertLaneToAnchoredPosition((laneStartFloat + laneEndFloat) * 0.5f);
						if ((!flag || (uint)(judgement + -3) >= 4294967294u) && IsShowJudgeResult)
						{
							if (gekisouMissionType == GekisouMissionType.JustCount && judgement != NoteSimulateJudgement.Just && IsJudgementAccuracyShow(judgementResult.JudgementType))
							{
								uILiveNoteJudgeEffectView.ShowGekisou(laneCenterIndex, laneAnchoredPos, judgement, CalcAccuracyPercent(judgementResult.JudgementDiffTimeMs, _accuracyOnePercentMs));
							}
							else
							{
								uILiveNoteJudgeEffectView.Show((int)((uint)((laneEndIndex + laneStartIndex < 0) ? (laneEndIndex + laneStartIndex + 1) : (laneEndIndex + laneStartIndex)) >> 1 << 1) >> 1, laneAnchoredPos, judgement);
							}
						}
						NoteSimulateJudgementTiming timing = judgementResult.Timing;
						if ((IsExecSubTweenJudgement(judgement) || IsGekisouExecSubTweenJudgement(gekisouMissionType == GekisouMissionType.JustCount, judgement)) && (timing != NoteSimulateJudgementTiming.None || IsNoneTimingMsDisplayEnabled()))
						{
							uILiveNoteJudgeEffectView.ShowSubTiming(timing, judgementResult.JudgementDiffTimeMs);
						}
						if (noteParameter.IsAssistJudgement)
						{
							uILiveNoteJudgeEffectView.ShowSubAssist();
						}
					}
				}
				if (num + 1L == (uint)currentFrameJudgementNoteIdList.Length)
				{
					break;
				}
				num++;
			}
		}

		private UILiveNoteJudgeEffectView ResolveSingleView()
		{
			List<UILiveNoteJudgeEffectView> judgeResultPool = _judgeResultPool;
			UILiveNoteJudgeEffectView uILiveNoteJudgeEffectView = ((judgeResultPool.Count < 1) ? null : judgeResultPool[0]);
			if (uILiveNoteJudgeEffectView == null)
			{
				uILiveNoteJudgeEffectView = CreateJudgeResultView();
				_judgeResultPool.Add(uILiveNoteJudgeEffectView);
			}
			return uILiveNoteJudgeEffectView;
		}

		private UILiveNoteJudgeEffectView ResolvePooledView(int laneCenterIndex, int noteOverlapLaneBuffer)
		{
			List<UILiveNoteJudgeEffectView>.Enumerator enumerator = _judgeResultPool.GetEnumerator();
			UILiveNoteJudgeEffectView uILiveNoteJudgeEffectView = null;
			int num = int.MaxValue;
			try
			{
				while (enumerator.MoveNext())
				{
					UILiveNoteJudgeEffectView current = enumerator.Current;
					if (current.IsActive)
					{
						int laneCenterIndex2 = current.LaneCenterIndex;
						UILiveNoteJudgeEffectView uILiveNoteJudgeEffectView2 = ((!((((laneCenterIndex2 - laneCenterIndex < 0) ? (-(laneCenterIndex2 - laneCenterIndex)) : (laneCenterIndex2 - laneCenterIndex)) <= noteOverlapLaneBuffer) & (((laneCenterIndex2 - laneCenterIndex < 0) ? (-(laneCenterIndex2 - laneCenterIndex)) : (laneCenterIndex2 - laneCenterIndex)) < num))) ? uILiveNoteJudgeEffectView : current);
						num = ((!((((laneCenterIndex2 - laneCenterIndex < 0) ? (-(laneCenterIndex2 - laneCenterIndex)) : (laneCenterIndex2 - laneCenterIndex)) <= noteOverlapLaneBuffer) & (((laneCenterIndex2 - laneCenterIndex < 0) ? (-(laneCenterIndex2 - laneCenterIndex)) : (laneCenterIndex2 - laneCenterIndex)) < num))) ? num : ((laneCenterIndex2 - laneCenterIndex < 0) ? (-(laneCenterIndex2 - laneCenterIndex)) : (laneCenterIndex2 - laneCenterIndex)));
						uILiveNoteJudgeEffectView = uILiveNoteJudgeEffectView2;
					}
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			if (uILiveNoteJudgeEffectView == null)
			{
				foreach (UILiveNoteJudgeEffectView item in _judgeResultPool)
				{
					if (item.IsActive)
					{
						continue;
					}
					uILiveNoteJudgeEffectView = item;
					break;
				}
			}
			if (uILiveNoteJudgeEffectView == null)
			{
				uILiveNoteJudgeEffectView = CreateJudgeResultView();
				_judgeResultPool.Add(uILiveNoteJudgeEffectView);
			}
			return uILiveNoteJudgeEffectView;
		}

		private UILiveNoteJudgeEffectView CreateJudgeResultView()
		{
			UILiveNoteJudgeEffectView uILiveNoteJudgeEffectView = UnityEngine.Object.Instantiate(_judgeEffectViewPrefab, _judgementEffectParent);
			uILiveNoteJudgeEffectView.Initialize(isJudgeOffsetMsDisplay: IsJudgeOffsetMsDisplay, judgementSpriteAsset: _judgementSpriteAsset, gekisouJudgeSpriteAsset: _gekisouJudgeSpriteAsset, showDuration: _showDuration, judgementSprites: _judgementSprites);
			return uILiveNoteJudgeEffectView;
		}

		private Vector2 ApplyPositionPattern(Vector2 basePosition)
		{
			IReadOnlyLiveJudgementViewSettings judgementViewSettings = _judgementViewSettings;
			float y;
			if (judgementViewSettings == null)
			{
				y = basePosition.y;
			}
			else
			{
				if (judgementViewSettings.JudgeDisplayPositionPattern != JudgeDisplayPositionPattern.Pattern2)
				{
					y = basePosition.y;
					return new Vector2
					{
						x = basePosition.x,
						y = y
					};
				}
				float pattern2VerticalOffset = _pattern2VerticalOffset;
				y = basePosition.y + pattern2VerticalOffset;
			}
			return new Vector2
			{
				x = basePosition.x,
				y = y
			};
		}

		private Vector2 ConvertLaneToAnchoredPosition(float laneCenterFloat)
		{
			bool flag = RectTransformUtility.ScreenPointToLocalPointInRectangle(screenPoint: RectTransformUtility.WorldToScreenPoint(worldPoint: _laneAreaRect.TransformPoint(GetLaneLocalOnRawImage(laneCenterFloat)), cam: _canvasRenderCamera), rect: _parentCanvasTransform, cam: _canvasRenderCamera, localPoint: out var localPoint);
			Vector2 anchoredPosition = _judgementEffectParent.anchoredPosition;
			return ApplyPositionPattern(new Vector2
			{
				x = localPoint.x,
				y = anchoredPosition.y
			});
		}

		private Vector3 GetLaneLocalOnRawImage(float laneCenterFloat)
		{
			IReadOnlyLiveNoteJudgementRoot judgementRoot = _judgementRoot;
			Vector3 vector = _laneRenderCamera.WorldToViewportPoint(judgementRoot.GetNoteJudgementPosition(laneCenterFloat));
			Rect rect = _laneAreaRect.rect;
			return new Vector3
			{
				x = (vector.x + -0.5f) * rect.width,
				y = (vector.y + -0.5f) * rect.height
			};
		}

		private void SetScale(GekisouMissionType gekisouMission)
		{
			float num;
			float num2;
			float num3;
			if (gekisouMission == GekisouMissionType.Luck)
			{
				float subScale = _subScale;
				float x = Vector3.one.x;
				float y = Vector3.one.y;
				num = subScale * Vector3.one.z;
				num2 = x * subScale;
				num3 = y * subScale;
			}
			else
			{
				num2 = Vector3.one.x;
				num3 = Vector3.one.y;
				num = Vector3.one.z;
			}
			float x2 = _scaleCache.x;
			float y2 = _scaleCache.y;
			float z = _scaleCache.z;
			if (!((num - z) * (num - z) + ((num2 - x2) * (num2 - x2) + (num3 - y2) * (num3 - y2)) < 9.9999994E-11f))
			{
				transform.localScale = new Vector3
				{
					x = num2,
					y = num3,
					z = num
				};
				_scaleCache = new Vector3
				{
					x = num2,
					y = num3,
					z = num
				};
			}
		}

		private static GekisouMissionType ResolveGekisouMission(IReadOnlyGekisouFrameResult frameResult)
		{
			if (frameResult != null)
			{
				ReadOnlySpan<int> currentFrameParameterUpdateRangeIndexList = frameResult.CurrentFrameParameterUpdateRangeIndexList;
				if (currentFrameParameterUpdateRangeIndexList.Length < 1)
				{
					return GekisouMissionType.None;
				}
				long num = 0L;
				IReadOnlyGekisouRangeState gekisouRangeState;
				while (true)
				{
					gekisouRangeState = frameResult.GetGekisouRangeState(currentFrameParameterUpdateRangeIndexList[(int)num]);
					if (gekisouRangeState.SimulateState == GekisouRangeSimulateState.Playing)
					{
						break;
					}
					if (num + 1L != (uint)currentFrameParameterUpdateRangeIndexList.Length)
					{
						num++;
						continue;
					}
					return GekisouMissionType.None;
				}
				return gekisouRangeState.GekisouRange.GekisouMissionType;
			}
			return GekisouMissionType.None;
		}

		private static bool HasComboResetJudgement(IReadOnlyLiveExecutorFrameResult liveFrameResult, ReadOnlySpan<int> judgementNoteIdList)
		{
			if (judgementNoteIdList.Length >= 1)
			{
				long num = 0L;
				NoteSimulateJudgement judgement;
				while (true)
				{
					if (liveFrameResult == null)
					{
						throw new NullReferenceException();
					}
					judgement = liveFrameResult.GetNoteState(judgementNoteIdList[(int)num]).JudgementResult.Judgement;
					if ((uint)(judgement + -1) < 2u || num + 1L == (uint)judgementNoteIdList.Length)
					{
						break;
					}
					num++;
				}
				return (uint)(judgement + -1) < 2u;
			}
			return false;
		}

		private bool IsExecSubTweenJudgement(NoteSimulateJudgement judgement)
		{
			IReadOnlyLiveJudgementViewSettings judgementViewSettings = _judgementViewSettings;
			if (judgementViewSettings != null)
			{
				if (!judgementViewSettings.IsAlwaysShowFastSlow)
				{
					IReadOnlyLiveJudgementViewSettings judgementViewSettings2 = _judgementViewSettings;
					if (judgementViewSettings2 == null)
					{
						return false;
					}
					if (judgementViewSettings2.IsPerfectFastSlowDisplay)
					{
						int num;
						switch (judgement)
						{
						case NoteSimulateJudgement.Good:
							return true;
						case NoteSimulateJudgement.Perfect:
							return true;
						default:
							num = ((judgement != NoteSimulateJudgement.Bad) ? 1 : 0);
							break;
						case NoteSimulateJudgement.Great:
							num = 0;
							break;
						}
						return num == 0;
					}
					IReadOnlyLiveJudgementViewSettings judgementViewSettings3 = _judgementViewSettings;
					if (judgementViewSettings3 == null)
					{
						return false;
					}
					if (!judgementViewSettings3.IsFastSlowDisplay)
					{
						return false;
					}
					if (judgement != NoteSimulateJudgement.Good)
					{
						return judgement == NoteSimulateJudgement.Great || judgement == NoteSimulateJudgement.Bad;
					}
					return true;
				}
				return true;
			}
			return false;
		}

		private static bool IsGekisouExecSubTweenJudgement(bool isJustGekisou, NoteSimulateJudgement judgement)
		{
			return (judgement == NoteSimulateJudgement.Perfect) & isJustGekisou;
		}

		private bool IsNoneTimingMsDisplayEnabled()
		{
			return IsJudgeOffsetMsDisplay;
		}

		internal static int CalcAccuracyPercent(int judgementDiffTimeMs, float accuracyOnePercentMs)
		{
			if (judgementDiffTimeMs == int.MaxValue)
			{
				return 0;
			}
			float num = (float)((judgementDiffTimeMs < 0) ? (-judgementDiffTimeMs) : judgementDiffTimeMs) / accuracyOnePercentMs;
			double num5;
			if (!(num >= 0f))
			{
				double num2 = Math.Truncate(num);
				if ((((double)num != num2) ? ((double)num - num2) : (((double)num == 0.0) ? ((double)num) : ((!((double)num < 0.0)) ? 0.0 : -0.0))) == -0.5)
				{
					double num3 = num2 + -1.0;
					double num4 = num2;
					num5 = (((((num4 != num4) ? 0L : ((!(num4 < 9.223372036854776E+18)) ? long.MaxValue : ((num4 > -9.223372036854776E+18) ? ((long)num4) : long.MinValue))) & 1L) != 0L) ? num3 : num2);
				}
				else
				{
					num5 = Math.Ceiling((double)num + -0.5);
				}
			}
			else
			{
				double num6 = Math.Truncate(num);
				if ((((double)num != num6) ? ((double)num - num6) : (((double)num == 0.0) ? ((double)num) : ((!((double)num < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num7 = num6 + 1.0;
					double num8 = num6;
					num5 = (((((num8 != num8) ? 0L : ((!(num8 < 9.223372036854776E+18)) ? long.MaxValue : ((num8 > -9.223372036854776E+18) ? ((long)num8) : long.MinValue))) & 1L) != 0L) ? num7 : num6);
				}
				else
				{
					num5 = Math.Floor((double)num + 0.5);
				}
			}
			int result;
			if (num5 == double.PositiveInfinity)
			{
				result = 0;
			}
			else
			{
				uint num9 = 100u;
				double num10 = num5;
				int num13;
				if ((int)num9 - ((num10 == num10) ? ((!(num10 < 2147483648.0)) ? int.MaxValue : ((num10 > -2147483648.0) ? ((int)num10) : int.MinValue)) : 0) < 100)
				{
					uint num11 = 100u;
					double num12 = num5;
					num13 = (int)num11 - ((num12 == num12) ? ((!(num12 < 2147483648.0)) ? int.MaxValue : ((num12 > -2147483648.0) ? ((int)num12) : int.MinValue)) : 0);
				}
				else
				{
					num13 = 100;
				}
				int num14 = num13;
				uint num15 = 100u;
				double num16 = num5;
				int num19;
				if ((int)num15 - ((num16 == num16) ? ((!(num16 < 2147483648.0)) ? int.MaxValue : ((num16 > -2147483648.0) ? ((int)num16) : int.MinValue)) : 0) < 100)
				{
					uint num17 = 100u;
					double num18 = num5;
					num19 = (int)num17 - ((num18 == num18) ? ((!(num18 < 2147483648.0)) ? int.MaxValue : ((num18 > -2147483648.0) ? ((int)num18) : int.MinValue)) : 0);
				}
				else
				{
					num19 = 100;
				}
				result = num14 & ~((int)((uint)num19 >> 31 << 31) >> 31);
			}
			return result;
		}

		private static bool IsJudgementAccuracyShow(NoteJudgementType judgement)
		{
			return ((((uint)judgement > 22u) ? 1 : ((2095103u >> (int)judgement) & 1)) & 0xFF) != 0;
		}
	}
}
