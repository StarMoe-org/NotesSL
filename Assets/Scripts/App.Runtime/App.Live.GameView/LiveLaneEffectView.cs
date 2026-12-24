using System;
using System.Collections.Generic;
using App.LiveBase;
using App.LiveLogic;
using App.LiveLogic.Gekisou;
using FTLiveSimulator;
using SiriusAsset.Live;
using UnityEngine;
using ZLinq;
using ZLinq.Linq;

namespace App.Live.GameView
{
	public class LiveLaneEffectView : MonoBehaviour, ILivePausable
	{
		[SerializeField]
		private LiveLaneView _liveLaneView;

		[SerializeField]
		private Transform _effectRoot;

		[SerializeField]
		private LiveGameLaneEffectContainer[] _effectContainers;

		[SerializeField]
		private LiveGameLaneEffectContainer _grooveEffectContainer;

		private Dictionary<LiveLaneEffectViewType, LiveGameLaneEffectBase[]> _effectViewDictionary;

		private int _laneCount;

		private Dictionary<LiveLaneEffectViewType, List<int>> _playEffectLaneIndexListDictionary;

		public void FullInitialize(LiveLaneEffectAssetSettings assetSettings)
		{
			int laneCount = _liveLaneView.LaneCount;
			LiveLaneView liveLaneView = _liveLaneView;
			_laneCount = laneCount;
			double laneWidth = liveLaneView.LaneWidth;
			LiveGameLaneEffectContainer grooveEffectContainer = _grooveEffectContainer;
			grooveEffectContainer.BeforeInitialize(GetEffectAsset(grooveEffectContainer.EffectType, assetSettings));
			_effectViewDictionary = new Dictionary<LiveLaneEffectViewType, LiveGameLaneEffectBase[]>();
			_playEffectLaneIndexListDictionary = new Dictionary<LiveLaneEffectViewType, List<int>>();
			LiveGameLaneEffectContainer[] effectContainers = _effectContainers;
			if (effectContainers.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					LiveGameLaneEffectContainer liveGameLaneEffectContainer = effectContainers[(nint)num];
					liveGameLaneEffectContainer.BeforeInitialize(GetEffectAsset(liveGameLaneEffectContainer.EffectType, assetSettings));
					liveGameLaneEffectContainer.Initialize(laneCount);
					LiveLaneEffectViewType effectType = liveGameLaneEffectContainer.EffectType;
					_effectViewDictionary.Add(effectType, new LiveGameLaneEffectBase[laneCount]);
					_playEffectLaneIndexListDictionary.Add(effectType, new List<int>(laneCount));
					if (laneCount >= 1)
					{
						long num3 = 0L;
						int num4 = 0;
						while (true)
						{
							LiveGameLaneEffectBase liveGameLaneEffectBase = liveGameLaneEffectContainer.Rent();
							LiveGameLaneEffectBase[] array = _effectViewDictionary[effectType];
							if (array == null)
							{
								throw new NullReferenceException();
							}
							if (liveGameLaneEffectBase is not null)
							{
								object obj = liveGameLaneEffectBase;
								if (((!array.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
								{
									throw new ArrayTypeMismatchException();
								}
							}
							array[(nint)num3] = liveGameLaneEffectBase;
							liveGameLaneEffectBase.SetWidth((float)laneWidth / (float)laneCount);
							liveGameLaneEffectBase.SetPosition(new Vector3
							{
								x = (float)laneWidth / (float)laneCount * 0.5f + ((float)laneWidth / (float)laneCount * (float)num4 - (float)laneWidth * 0.5f)
							});
							liveGameLaneEffectBase.gameObject.SetActive(value: true);
							liveGameLaneEffectBase.RegisterStopCallback(OnStopLaneEffect);
							if ((uint)laneCount == num3 + 1L)
							{
								break;
							}
							num3++;
							num4++;
						}
					}
					if (num2 + 1 >= effectContainers.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				StateInitialize();
			}
			else
			{
				StateInitialize();
			}
		}

		private static LiveLaneEffectAsset GetEffectAsset(LiveLaneEffectViewType effectType, LiveLaneEffectAssetSettings assetSettings)
		{
			return effectType switch
			{
				LiveLaneEffectViewType.Gekisou => assetSettings.GekisouEffect, 
				LiveLaneEffectViewType.FlickRight => assetSettings.FlickRightEffect, 
				LiveLaneEffectViewType.FlickLeft => assetSettings.FlickLeftEffect, 
				LiveLaneEffectViewType.Flick => assetSettings.FlickEffect, 
				LiveLaneEffectViewType.Slide => assetSettings.SlideEffect, 
				LiveLaneEffectViewType.Normal => assetSettings.NormalEffect, 
				LiveLaneEffectViewType.InVain => assetSettings.InVainEffect, 
				_ => throw new ArgumentOutOfRangeException("effectType", effectType, null), 
			};
		}

		public void StateInitialize()
		{
			foreach (KeyValuePair<LiveLaneEffectViewType, LiveGameLaneEffectBase[]> item in _effectViewDictionary)
			{
				if (item.Value.Length < 1)
				{
					continue;
				}
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					item.Value[(nint)num].Stop();
					if (num2 + 1 >= item.Value.Length)
					{
						break;
					}
					num++;
					num2++;
				}
			}
			foreach (KeyValuePair<LiveLaneEffectViewType, List<int>> item2 in _playEffectLaneIndexListDictionary)
			{
				if (item2.Value == null)
				{
					throw new NullReferenceException();
				}
				item2.Value.Clear();
			}
			_grooveEffectContainer.ReturnAll();
		}

		public void UpdateFrame(IReadOnlyLiveFrameResult liveFrameResult)
		{
			IReadOnlyLiveExecutorFrameResult executorFrameResult = liveFrameResult.ExecutorFrameResult;
			using (ValueEnumerator<FromDictionary<LiveLaneEffectViewType, List<int>>, KeyValuePair<LiveLaneEffectViewType, List<int>>> valueEnumerator = _playEffectLaneIndexListDictionary.AsValueEnumerable().GetEnumerator<FromDictionary<LiveLaneEffectViewType, List<int>>, KeyValuePair<LiveLaneEffectViewType, List<int>>>())
			{
				while (true)
				{
					bool flag = valueEnumerator.MoveNext();
					KeyValuePair<LiveLaneEffectViewType, List<int>> current = valueEnumerator.Current;
					if (!flag)
					{
						break;
					}
					if (current.Value == null)
					{
						throw new NullReferenceException();
					}
					current.Value.Clear();
				}
			}
			IReadOnlyGekisouRangeState currentPlayingGekisouRangeState = GetCurrentPlayingGekisouRangeState(liveFrameResult);
			bool isJudgementGekisou;
			bool isJustCountGekisou;
			if (currentPlayingGekisouRangeState != null)
			{
				GekisouMissionType gekisouMissionType = currentPlayingGekisouRangeState.GekisouRange.GekisouMissionType;
				bool flag2 = currentPlayingGekisouRangeState.GekisouRange.GekisouMissionType == GekisouMissionType.JustCount;
				isJudgementGekisou = gekisouMissionType == GekisouMissionType.Luck;
				isJustCountGekisou = flag2;
			}
			else
			{
				isJustCountGekisou = false;
				isJudgementGekisou = false;
			}
			ReadOnlySpan<int> currentFrameJudgementNoteIdList = executorFrameResult.GetCurrentFrameJudgementNoteIdList();
			IReadOnlyGekisouFrameResult gekisouFrameResult = liveFrameResult.GekisouFrameResult;
			bool flag3;
			if (currentFrameJudgementNoteIdList.Length >= 1)
			{
				long num = 0L;
				flag3 = false;
				while (true)
				{
					int noteId = currentFrameJudgementNoteIdList[(int)num];
					INoteSimulateResult noteState = executorFrameResult.GetNoteState(noteId);
					INote note = noteState.Note;
					LiveLaneEffectViewType liveLaneEffectViewType = LiveLaneEffectViewUtility.ConvertToLiveNoteEffectViewType(noteState, executorFrameResult.GetNoteParameter(noteId), gekisouFrameResult?.GetGekisouNoteParameter(noteId), isJudgementGekisou, isJustCountGekisou);
					if (liveLaneEffectViewType != LiveLaneEffectViewType.None && (uint)(noteState.JudgementResult.Judgement + -3) <= 3u)
					{
						if (liveLaneEffectViewType == LiveLaneEffectViewType.Gekisou)
						{
							LiveGameLaneEffectBase liveGameLaneEffectBase = _grooveEffectContainer.Rent();
							double laneWidth = _liveLaneView.LaneWidth;
							int laneCount = _laneCount;
							float width = note.Width;
							liveGameLaneEffectBase.SetWidth((float)laneWidth / (float)laneCount * width);
							int laneStartIndex = note.LaneStartIndex;
							int laneEndIndex = note.LaneEndIndex;
							int laneStartIndex2 = note.LaneStartIndex;
							liveGameLaneEffectBase.SetPosition(new Vector3
							{
								x = (float)laneWidth / (float)laneCount * 0.5f + ((float)laneWidth / (float)laneCount * ((float)(laneEndIndex - laneStartIndex2) * 0.5f + (float)laneStartIndex) - (float)laneWidth * 0.5f)
							});
							liveGameLaneEffectBase.gameObject.SetActive(value: true);
							liveGameLaneEffectBase.Play();
						}
						else
						{
							for (int num2 = note.LaneStartIndex; num2 <= note.LaneEndIndex; num2++)
							{
								_playEffectLaneIndexListDictionary[liveLaneEffectViewType].Add(num2);
							}
							flag3 = true;
						}
					}
					if (num + 1L == (uint)currentFrameJudgementNoteIdList.Length)
					{
						break;
					}
					num++;
				}
			}
			else
			{
				flag3 = false;
			}
			ReadOnlySpan<LaneResultState> currentLaneResultStates = liveFrameResult.PresentationFrameResult.CurrentLaneResultStates;
			if (_laneCount >= 1)
			{
				long num3 = 0L;
				int num4 = 0;
				while (true)
				{
					if ((uint)currentLaneResultStates.Length == num3)
					{
						throw new IndexOutOfRangeException();
					}
					if (currentLaneResultStates[(int)num3] == LaneResultState.InVain)
					{
						_playEffectLaneIndexListDictionary[LiveLaneEffectViewType.InVain].Add(num4);
						flag3 = true;
					}
					if (num3 + 1L >= _laneCount)
					{
						break;
					}
					num3++;
					num4++;
				}
				if (!flag3)
				{
					return;
				}
			}
			else if (!flag3)
			{
				return;
			}
			List<int> list = _playEffectLaneIndexListDictionary[LiveLaneEffectViewType.InVain];
			int laneCount2 = _laneCount;
			if (laneCount2 < 1)
			{
				return;
			}
			bool flag4 = false;
			int num5 = 0;
			while (true)
			{
				if (laneCount2 > ((!flag4) ? (num5 + 1) : (num5 + -1)) && (uint)((!flag4) ? (num5 + 1) : (num5 + -1)) >> 31 << 31 == 0 && list.Contains(num5) && !list.Contains((!flag4) ? (num5 + 1) : (num5 + -1)))
				{
					list.Add((!flag4) ? (num5 + 1) : (num5 + -1));
				}
				laneCount2 = _laneCount;
				if (num5 + 1 >= laneCount2)
				{
					break;
				}
				bool flag5 = !flag4;
				num5++;
				flag4 = flag5;
			}
			if (laneCount2 < 1)
			{
				return;
			}
			int num6 = 0;
			long num7 = 0L;
			while (true)
			{
				LiveLaneEffectViewType liveLaneEffectViewType2;
				using (ValueEnumerator<FromDictionary<LiveLaneEffectViewType, List<int>>, KeyValuePair<LiveLaneEffectViewType, List<int>>> valueEnumerator2 = _playEffectLaneIndexListDictionary.AsValueEnumerable().GetEnumerator<FromDictionary<LiveLaneEffectViewType, List<int>>, KeyValuePair<LiveLaneEffectViewType, List<int>>>())
				{
					while (true)
					{
						bool flag6 = valueEnumerator2.MoveNext();
						KeyValuePair<LiveLaneEffectViewType, List<int>> current2 = valueEnumerator2.Current;
						if (!flag6)
						{
							liveLaneEffectViewType2 = LiveLaneEffectViewType.None;
							break;
						}
						if (current2.Key == LiveLaneEffectViewType.InVain || !current2.Value.Contains(num6))
						{
							continue;
						}
						liveLaneEffectViewType2 = current2.Key;
						break;
					}
				}
				if (liveLaneEffectViewType2 == LiveLaneEffectViewType.None)
				{
					if (!_playEffectLaneIndexListDictionary[LiveLaneEffectViewType.InVain].Contains(num6))
					{
						goto IL_0bb5;
					}
					liveLaneEffectViewType2 = LiveLaneEffectViewType.InVain;
				}
				LiveLaneEffectViewType liveLaneEffectViewType3;
				using (ValueEnumerator<FromDictionary<LiveLaneEffectViewType, List<int>>, KeyValuePair<LiveLaneEffectViewType, List<int>>> valueEnumerator3 = _playEffectLaneIndexListDictionary.AsValueEnumerable().GetEnumerator<FromDictionary<LiveLaneEffectViewType, List<int>>, KeyValuePair<LiveLaneEffectViewType, List<int>>>())
				{
					while (true)
					{
						bool flag7 = valueEnumerator3.MoveNext();
						KeyValuePair<LiveLaneEffectViewType, List<int>> current3 = valueEnumerator3.Current;
						if (!flag7)
						{
							liveLaneEffectViewType3 = LiveLaneEffectViewType.None;
							break;
						}
						if (!_effectViewDictionary[current3.Key][(nint)num7].IsPlaying())
						{
							continue;
						}
						liveLaneEffectViewType3 = current3.Key;
						break;
					}
				}
				if (liveLaneEffectViewType2 != LiveLaneEffectViewType.InVain || (uint)(liveLaneEffectViewType3 + -1) < 2u)
				{
					if (liveLaneEffectViewType3 != LiveLaneEffectViewType.None)
					{
						_effectViewDictionary[liveLaneEffectViewType3][(nint)num7].Stop();
						if (liveLaneEffectViewType3 == LiveLaneEffectViewType.Gekisou)
						{
							goto IL_0bb5;
						}
					}
					_effectViewDictionary[liveLaneEffectViewType2][(nint)num7].Play();
				}
				IL_0bb5:
				if (num7 + 1L >= _laneCount)
				{
					break;
				}
				num6++;
				num7++;
			}
		}

		public void Pause()
		{
			using ValueEnumerator<FromDictionary<LiveLaneEffectViewType, LiveGameLaneEffectBase[]>, KeyValuePair<LiveLaneEffectViewType, LiveGameLaneEffectBase[]>> valueEnumerator = _effectViewDictionary.AsValueEnumerable().GetEnumerator<FromDictionary<LiveLaneEffectViewType, LiveGameLaneEffectBase[]>, KeyValuePair<LiveLaneEffectViewType, LiveGameLaneEffectBase[]>>();
			while (true)
			{
				bool flag = valueEnumerator.MoveNext();
				KeyValuePair<LiveLaneEffectViewType, LiveGameLaneEffectBase[]> current = valueEnumerator.Current;
				if (!flag)
				{
					break;
				}
				if (current.Value.Length < 1)
				{
					continue;
				}
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					current.Value[(nint)num].Pause();
					if (num2 + 1 >= current.Value.Length)
					{
						break;
					}
					num++;
					num2++;
				}
			}
		}

		public void Resume()
		{
			using ValueEnumerator<FromDictionary<LiveLaneEffectViewType, LiveGameLaneEffectBase[]>, KeyValuePair<LiveLaneEffectViewType, LiveGameLaneEffectBase[]>> valueEnumerator = _effectViewDictionary.AsValueEnumerable().GetEnumerator<FromDictionary<LiveLaneEffectViewType, LiveGameLaneEffectBase[]>, KeyValuePair<LiveLaneEffectViewType, LiveGameLaneEffectBase[]>>();
			while (true)
			{
				bool flag = valueEnumerator.MoveNext();
				KeyValuePair<LiveLaneEffectViewType, LiveGameLaneEffectBase[]> current = valueEnumerator.Current;
				if (!flag)
				{
					break;
				}
				if (current.Value.Length < 1)
				{
					continue;
				}
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					current.Value[(nint)num].Resume();
					if (num2 + 1 >= current.Value.Length)
					{
						break;
					}
					num++;
					num2++;
				}
			}
		}

		private void OnStopLaneEffect(LiveGameLaneEffectBase laneEffect)
		{
			if (laneEffect.ViewType == LiveLaneEffectViewType.Gekisou)
			{
				_grooveEffectContainer.Return(laneEffect);
			}
		}

		private IReadOnlyGekisouRangeState GetCurrentPlayingGekisouRangeState(IReadOnlyLiveFrameResult liveFrameResult)
		{
			IReadOnlyGekisouFrameResult gekisouFrameResult = liveFrameResult.GekisouFrameResult;
			if (gekisouFrameResult != null)
			{
				int currentPlayingGekisouRangeIndex = gekisouFrameResult.CurrentPlayingGekisouRangeIndex;
				if ((uint)currentPlayingGekisouRangeIndex >> 31 << 31 != 0)
				{
					return null;
				}
				return gekisouFrameResult.GetGekisouRangeState(currentPlayingGekisouRangeIndex);
			}
			return null;
		}
	}
}
