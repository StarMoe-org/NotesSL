using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;

namespace FTLiveSimulator
{
	public class MusicScoreNoteCreator
	{
		public class Result
		{
			public INote Note;

			public string ErrorLog;

			public bool IsError;
		}

		[CompilerGenerated]
		private sealed class _003CGetRelativeEighthNotePositions_003Ed__45 : IEnumerable<IReadOnlyMusicScorePosition>, IEnumerable, IEnumerator<IReadOnlyMusicScorePosition>, IEnumerator, IDisposable
		{
			internal int _003C_003E1__state;

			internal IReadOnlyMusicScorePosition _003C_003E2__current;

			internal int _003C_003El__initialThreadId;

			internal IReadOnlyMusicScorePosition segStart;

			public IReadOnlyMusicScorePosition _003C_003E3__segStart;

			internal IReadOnlyList<BarChangeEvent> barChangeEventList;

			public IReadOnlyList<BarChangeEvent> _003C_003E3__barChangeEventList;

			internal IReadOnlyList<BPMChangeEvent> bpmChangeEventList;

			public IReadOnlyList<BPMChangeEvent> _003C_003E3__bpmChangeEventList;

			internal IReadOnlyMusicScorePosition segEnd;

			public IReadOnlyMusicScorePosition _003C_003E3__segEnd;

			internal int _003CcurrentBar_003E5__2;

			internal double _003CcurrentBarProgress_003E5__3;

			internal double _003CeighthPerBar_003E5__4;

			IReadOnlyMusicScorePosition IEnumerator<IReadOnlyMusicScorePosition>.Current
			{
				[DebuggerHidden]
				get
				{
					return _003C_003E2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return _003C_003E2__current;
				}
			}

			[DebuggerHidden]
			public _003CGetRelativeEighthNotePositions_003Ed__45(int _003C_003E1__state)
			{
				this._003C_003E1__state = _003C_003E1__state;
				_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			public bool MoveNext()
			{
				int num = _003C_003E1__state;
				double num2;
				if (num != 1)
				{
					if (num != 0)
					{
						return false;
					}
					IReadOnlyMusicScorePosition readOnlyMusicScorePosition = segStart;
					_003C_003E1__state = -1;
					int bar = readOnlyMusicScorePosition.Bar;
					IReadOnlyMusicScorePosition readOnlyMusicScorePosition2 = segStart;
					_003CcurrentBar_003E5__2 = bar;
					float barProgress = readOnlyMusicScorePosition2.BarProgress;
					int bar2 = _003CcurrentBar_003E5__2;
					IReadOnlyList<BarChangeEvent> barChangeEvents = barChangeEventList;
					_003CcurrentBarProgress_003E5__3 = barProgress;
					float barRhythm = MusicScoreUtility.GetBarRhythm(bar2, barChangeEvents);
					_003CeighthPerBar_003E5__4 = 1.0 / ((double)barRhythm + (double)barRhythm);
					num2 = 1.0 / ((double)barRhythm + (double)barRhythm);
				}
				else
				{
					num2 = _003CeighthPerBar_003E5__4;
					_003C_003E1__state = -1;
				}
				double num3 = _003CcurrentBarProgress_003E5__3;
				_003CcurrentBarProgress_003E5__3 = num3 + num2;
				double num4;
				if (!(num3 + num2 >= 1.0))
				{
					num4 = num3 + num2;
				}
				else
				{
					int num5 = _003CcurrentBar_003E5__2;
					IReadOnlyList<BarChangeEvent> barChangeEvents2 = barChangeEventList;
					_003CcurrentBar_003E5__2 = num5 + 1;
					_003CcurrentBarProgress_003E5__3 = num3 + num2 + -1.0;
					float barRhythm2 = MusicScoreUtility.GetBarRhythm(num5 + 1, barChangeEvents2);
					num4 = _003CcurrentBarProgress_003E5__3;
					_003CeighthPerBar_003E5__4 = 1.0 / ((double)barRhythm2 + (double)barRhythm2);
				}
				int timeMsFromBar = MusicScoreUtility.GetTimeMsFromBar(_003CcurrentBar_003E5__2, (float)num4, bpmChangeEventList, barChangeEventList);
				if (timeMsFromBar >= segEnd.TimeMs)
				{
					return false;
				}
				float barRhythm3 = MusicScoreUtility.GetBarRhythm(_003CcurrentBar_003E5__2, barChangeEventList);
				float num6 = (float)num4;
				int num7;
				if (barRhythm3 + barRhythm3 == float.PositiveInfinity)
				{
					num7 = int.MinValue;
				}
				else
				{
					float num8 = barRhythm3 + barRhythm3;
					num7 = ((num8 == num8) ? ((!(num8 < 2.1474836E+09f)) ? int.MaxValue : ((num8 > -2.1474836E+09f) ? ((int)num8) : int.MinValue)) : 0);
				}
				double num33;
				double num37;
				if (!(num6 * (float)num7 >= 0f))
				{
					float num9 = (float)num4;
					int num10;
					if (barRhythm3 + barRhythm3 == float.PositiveInfinity)
					{
						num10 = int.MinValue;
					}
					else
					{
						float num11 = barRhythm3 + barRhythm3;
						num10 = ((num11 == num11) ? ((!(num11 < 2.1474836E+09f)) ? int.MaxValue : ((num11 > -2.1474836E+09f) ? ((int)num11) : int.MinValue)) : 0);
					}
					double num12 = num9 * (float)num10;
					float num13 = (float)num4;
					int num14;
					if (barRhythm3 + barRhythm3 == float.PositiveInfinity)
					{
						num14 = int.MinValue;
					}
					else
					{
						float num15 = barRhythm3 + barRhythm3;
						num14 = ((num15 == num15) ? ((!(num15 < 2.1474836E+09f)) ? int.MaxValue : ((num15 > -2.1474836E+09f) ? ((int)num15) : int.MinValue)) : 0);
					}
					double num22;
					if (num12 == Math.Truncate(num13 * (float)num14))
					{
						float num16 = (float)num4;
						int num17;
						if (barRhythm3 + barRhythm3 == float.PositiveInfinity)
						{
							num17 = int.MinValue;
						}
						else
						{
							float num18 = barRhythm3 + barRhythm3;
							num17 = ((num18 == num18) ? ((!(num18 < 2.1474836E+09f)) ? int.MaxValue : ((num18 > -2.1474836E+09f) ? ((int)num18) : int.MinValue)) : 0);
						}
						if ((double)(num16 * (float)num17) == 0.0)
						{
							float num19 = (float)num4;
							int num20;
							if (barRhythm3 + barRhythm3 == float.PositiveInfinity)
							{
								num20 = int.MinValue;
							}
							else
							{
								float num21 = barRhythm3 + barRhythm3;
								num20 = ((num21 == num21) ? ((!(num21 < 2.1474836E+09f)) ? int.MaxValue : ((num21 > -2.1474836E+09f) ? ((int)num21) : int.MinValue)) : 0);
							}
							num22 = num19 * (float)num20;
						}
						else
						{
							float num23 = (float)num4;
							int num24;
							if (barRhythm3 + barRhythm3 == float.PositiveInfinity)
							{
								num24 = int.MinValue;
							}
							else
							{
								float num25 = barRhythm3 + barRhythm3;
								num24 = ((num25 == num25) ? ((!(num25 < 2.1474836E+09f)) ? int.MaxValue : ((num25 > -2.1474836E+09f) ? ((int)num25) : int.MinValue)) : 0);
							}
							num22 = ((!((double)(num23 * (float)num24) < 0.0)) ? 0.0 : -0.0);
						}
					}
					else
					{
						float num26 = (float)num4;
						int num27;
						if (barRhythm3 + barRhythm3 == float.PositiveInfinity)
						{
							num27 = int.MinValue;
						}
						else
						{
							float num28 = barRhythm3 + barRhythm3;
							num27 = ((num28 == num28) ? ((!(num28 < 2.1474836E+09f)) ? int.MaxValue : ((num28 > -2.1474836E+09f) ? ((int)num28) : int.MinValue)) : 0);
						}
						double num29 = num26 * (float)num27;
						float num30 = (float)num4;
						int num31;
						if (barRhythm3 + barRhythm3 == float.PositiveInfinity)
						{
							num31 = int.MinValue;
						}
						else
						{
							float num32 = barRhythm3 + barRhythm3;
							num31 = ((num32 == num32) ? ((!(num32 < 2.1474836E+09f)) ? int.MaxValue : ((num32 > -2.1474836E+09f) ? ((int)num32) : int.MinValue)) : 0);
						}
						num22 = num29 - Math.Truncate(num30 * (float)num31);
					}
					if (num22 == -0.5)
					{
						num33 = -1.0;
						goto IL_0cfc;
					}
					float num34 = (float)num4;
					int num35;
					if (barRhythm3 + barRhythm3 == float.PositiveInfinity)
					{
						num35 = int.MinValue;
					}
					else
					{
						float num36 = barRhythm3 + barRhythm3;
						num35 = ((num36 == num36) ? ((!(num36 < 2.1474836E+09f)) ? int.MaxValue : ((num36 > -2.1474836E+09f) ? ((int)num36) : int.MinValue)) : 0);
					}
					num37 = Math.Ceiling((double)(num34 * (float)num35) + -0.5);
				}
				else
				{
					float num38 = (float)num4;
					int num39;
					if (barRhythm3 + barRhythm3 == float.PositiveInfinity)
					{
						num39 = int.MinValue;
					}
					else
					{
						float num40 = barRhythm3 + barRhythm3;
						num39 = ((num40 == num40) ? ((!(num40 < 2.1474836E+09f)) ? int.MaxValue : ((num40 > -2.1474836E+09f) ? ((int)num40) : int.MinValue)) : 0);
					}
					double num41 = num38 * (float)num39;
					float num42 = (float)num4;
					int num43;
					if (barRhythm3 + barRhythm3 == float.PositiveInfinity)
					{
						num43 = int.MinValue;
					}
					else
					{
						float num44 = barRhythm3 + barRhythm3;
						num43 = ((num44 == num44) ? ((!(num44 < 2.1474836E+09f)) ? int.MaxValue : ((num44 > -2.1474836E+09f) ? ((int)num44) : int.MinValue)) : 0);
					}
					double num51;
					if (num41 == Math.Truncate(num42 * (float)num43))
					{
						float num45 = (float)num4;
						int num46;
						if (barRhythm3 + barRhythm3 == float.PositiveInfinity)
						{
							num46 = int.MinValue;
						}
						else
						{
							float num47 = barRhythm3 + barRhythm3;
							num46 = ((num47 == num47) ? ((!(num47 < 2.1474836E+09f)) ? int.MaxValue : ((num47 > -2.1474836E+09f) ? ((int)num47) : int.MinValue)) : 0);
						}
						if ((double)(num45 * (float)num46) == 0.0)
						{
							float num48 = (float)num4;
							int num49;
							if (barRhythm3 + barRhythm3 == float.PositiveInfinity)
							{
								num49 = int.MinValue;
							}
							else
							{
								float num50 = barRhythm3 + barRhythm3;
								num49 = ((num50 == num50) ? ((!(num50 < 2.1474836E+09f)) ? int.MaxValue : ((num50 > -2.1474836E+09f) ? ((int)num50) : int.MinValue)) : 0);
							}
							num51 = num48 * (float)num49;
						}
						else
						{
							float num52 = (float)num4;
							int num53;
							if (barRhythm3 + barRhythm3 == float.PositiveInfinity)
							{
								num53 = int.MinValue;
							}
							else
							{
								float num54 = barRhythm3 + barRhythm3;
								num53 = ((num54 == num54) ? ((!(num54 < 2.1474836E+09f)) ? int.MaxValue : ((num54 > -2.1474836E+09f) ? ((int)num54) : int.MinValue)) : 0);
							}
							num51 = ((!((double)(num52 * (float)num53) < 0.0)) ? 0.0 : -0.0);
						}
					}
					else
					{
						float num55 = (float)num4;
						int num56;
						if (barRhythm3 + barRhythm3 == float.PositiveInfinity)
						{
							num56 = int.MinValue;
						}
						else
						{
							float num57 = barRhythm3 + barRhythm3;
							num56 = ((num57 == num57) ? ((!(num57 < 2.1474836E+09f)) ? int.MaxValue : ((num57 > -2.1474836E+09f) ? ((int)num57) : int.MinValue)) : 0);
						}
						double num58 = num55 * (float)num56;
						float num59 = (float)num4;
						int num60;
						if (barRhythm3 + barRhythm3 == float.PositiveInfinity)
						{
							num60 = int.MinValue;
						}
						else
						{
							float num61 = barRhythm3 + barRhythm3;
							num60 = ((num61 == num61) ? ((!(num61 < 2.1474836E+09f)) ? int.MaxValue : ((num61 > -2.1474836E+09f) ? ((int)num61) : int.MinValue)) : 0);
						}
						num51 = num58 - Math.Truncate(num59 * (float)num60);
					}
					if (num51 == 0.5)
					{
						num33 = 1.0;
						goto IL_0cfc;
					}
					float num62 = (float)num4;
					int num63;
					if (barRhythm3 + barRhythm3 == float.PositiveInfinity)
					{
						num63 = int.MinValue;
					}
					else
					{
						float num64 = barRhythm3 + barRhythm3;
						num63 = ((num64 == num64) ? ((!(num64 < 2.1474836E+09f)) ? int.MaxValue : ((num64 > -2.1474836E+09f) ? ((int)num64) : int.MinValue)) : 0);
					}
					num37 = Math.Floor((double)(num62 * (float)num63) + 0.5);
				}
				goto IL_100f;
				IL_0cfc:
				float num65 = (float)num4;
				int num66;
				if (barRhythm3 + barRhythm3 == float.PositiveInfinity)
				{
					num66 = int.MinValue;
				}
				else
				{
					float num67 = barRhythm3 + barRhythm3;
					num66 = ((num67 == num67) ? ((!(num67 < 2.1474836E+09f)) ? int.MaxValue : ((num67 > -2.1474836E+09f) ? ((int)num67) : int.MinValue)) : 0);
				}
				double num68 = Math.Truncate(num65 * (float)num66);
				double num72;
				if ((((num68 != num68) ? 0L : ((!(num68 < 9.223372036854776E+18)) ? long.MaxValue : ((num68 > -9.223372036854776E+18) ? ((long)num68) : long.MinValue))) & 1L) == 0L)
				{
					float num69 = (float)num4;
					int num70;
					if (barRhythm3 + barRhythm3 == float.PositiveInfinity)
					{
						num70 = int.MinValue;
					}
					else
					{
						float num71 = barRhythm3 + barRhythm3;
						num70 = ((num71 == num71) ? ((!(num71 < 2.1474836E+09f)) ? int.MaxValue : ((num71 > -2.1474836E+09f) ? ((int)num71) : int.MinValue)) : 0);
					}
					num72 = Math.Truncate(num69 * (float)num70);
				}
				else
				{
					float num73 = (float)num4;
					int num74;
					if (barRhythm3 + barRhythm3 == float.PositiveInfinity)
					{
						num74 = int.MinValue;
					}
					else
					{
						float num75 = barRhythm3 + barRhythm3;
						num74 = ((num75 == num75) ? ((!(num75 < 2.1474836E+09f)) ? int.MaxValue : ((num75 > -2.1474836E+09f) ? ((int)num75) : int.MinValue)) : 0);
					}
					num72 = Math.Truncate(num73 * (float)num74) + num33;
				}
				num37 = num72;
				IL_100f:
				int bar3 = _003CcurrentBar_003E5__2;
				IReadOnlyMusicScorePosition musicScorePosition = (_003C_003E2__current = new MusicScorePosition());
				int rhythm;
				if (num37 == double.PositiveInfinity)
				{
					rhythm = int.MinValue;
				}
				else
				{
					double num76 = num37;
					rhythm = ((num76 == num76) ? ((!(num76 < 2147483648.0)) ? int.MaxValue : ((num76 > -2147483648.0) ? ((int)num76) : int.MinValue)) : 0);
				}
				int rhythmicUnit;
				if (barRhythm3 + barRhythm3 == float.PositiveInfinity)
				{
					rhythmicUnit = int.MinValue;
				}
				else
				{
					float num77 = barRhythm3 + barRhythm3;
					rhythmicUnit = ((num77 == num77) ? ((!(num77 < 2.1474836E+09f)) ? int.MaxValue : ((num77 > -2.1474836E+09f) ? ((int)num77) : int.MinValue)) : 0);
				}
				((MusicScorePosition)musicScorePosition).Apply(bar3, rhythm, rhythmicUnit, (float)num4, timeMsFromBar);
				_003C_003E1__state = 1;
				return true;
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}

			[DebuggerHidden]
			IEnumerator<IReadOnlyMusicScorePosition> IEnumerable<IReadOnlyMusicScorePosition>.GetEnumerator()
			{
				_003CGetRelativeEighthNotePositions_003Ed__45 obj;
				if (_003C_003E1__state == -2)
				{
					if (_003C_003El__initialThreadId != Environment.CurrentManagedThreadId)
					{
						obj = new _003CGetRelativeEighthNotePositions_003Ed__45(0);
					}
					else
					{
						_003C_003E1__state = 0;
						obj = this;
					}
				}
				else
				{
					obj = new _003CGetRelativeEighthNotePositions_003Ed__45(0);
				}
				obj.segStart = _003C_003E3__segStart;
				obj.segEnd = _003C_003E3__segEnd;
				obj.bpmChangeEventList = _003C_003E3__bpmChangeEventList;
				obj.barChangeEventList = _003C_003E3__barChangeEventList;
				return obj;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<IReadOnlyMusicScorePosition>)this).GetEnumerator();
			}
		}

		private IReadOnlyList<BPMChangeEvent> _bpmChangeEventList;

		private IReadOnlyList<BarChangeEvent> _barChangeEventList;

		private IReadOnlyList<IFever> _feverList;

		private List<ILineBeginNote> _lineBeginNoteCacheList = new List<ILineBeginNote>(3);

		private int _slideNoteComboRhythmicUnit;

		private int _currentNoteId;

		private int _currentLineId;

		private int _currentGuideLineId;

		private NoteBase _pairNoteTmpNote;

		private readonly Dictionary<int, ILineBeginNote> _lineNoteBeginDictionary = new Dictionary<int, ILineBeginNote>(100);

		private readonly int[] _currentNoteLineIndexArray = new int[20];

		private readonly int[] _currentGuideNoteLineIndexArray = new int[20];

		private readonly StringBuilder _logStringBuilder = new StringBuilder(12);

		private readonly Result _result = new Result();

		public void Initialize(int startNoteId, IReadOnlyList<BPMChangeEvent> bpmChangeEventList, IReadOnlyList<BarChangeEvent> barChangeEventList, IReadOnlyList<IFever> feverList, int slideNoteComboRhythmicUnit)
		{
			_bpmChangeEventList = bpmChangeEventList;
			_barChangeEventList = barChangeEventList;
			_feverList = feverList;
			Dictionary<int, ILineBeginNote> lineNoteBeginDictionary = _lineNoteBeginDictionary;
			_slideNoteComboRhythmicUnit = slideNoteComboRhythmicUnit;
			_currentNoteId = startNoteId;
			_currentLineId = startNoteId;
			_currentGuideLineId = startNoteId;
			lineNoteBeginDictionary.Clear();
			int[] currentNoteLineIndexArray = _currentNoteLineIndexArray;
			int num = currentNoteLineIndexArray.Length;
			long num2 = 0L;
			while (true)
			{
				if ((uint)num == num2)
				{
					throw new IndexOutOfRangeException();
				}
				int[] currentGuideNoteLineIndexArray = _currentGuideNoteLineIndexArray;
				currentNoteLineIndexArray[(nint)num2] = -1;
				currentGuideNoteLineIndexArray[(nint)num2] = -1;
				if (num2 + 1L == 20L)
				{
					break;
				}
				num2++;
			}
		}

		public Result Create(INoteInfoData noteInfo)
		{
			StringBuilder stringBuilder = _logStringBuilder.Clear();
			Result result = _result;
			result.Note = null;
			result.ErrorLog = string.Empty;
			result.IsError = false;
			MusicScorePosition pos = new MusicScorePosition(noteInfo, MusicScoreUtility.GetTimeMsFromBar(noteInfo.Bar, noteInfo.BarProgress, _bpmChangeEventList, _barChangeEventList));
			_currentNoteId++;
			NoteOperateType operateType = noteInfo.OperateType;
			NoteBase noteBase;
			if (operateType > NoteOperateType.SlideConnectionTrace)
			{
				if ((uint)operateType > 82u)
				{
					if (operateType > NoteOperateType.GuideBeginFlick)
					{
						if (operateType <= NoteOperateType.GuideBeginTrace)
						{
							if (operateType != NoteOperateType.GuideEnd)
							{
								if (operateType != NoteOperateType.GuideBeginTrace)
								{
									goto IL_05e3;
								}
								noteBase = CreateGuideBeginTraceNote(pos, noteInfo);
							}
							else
							{
								noteBase = CreateGuideEndNote(pos, noteInfo);
							}
						}
						else if (operateType != NoteOperateType.GuideEndTrace)
						{
							if (operateType != NoteOperateType.Hidden)
							{
								goto IL_05e3;
							}
							noteBase = CreateHiddenNote(pos, noteInfo);
						}
						else
						{
							noteBase = CreateGuideEndTraceNote(pos, noteInfo);
						}
					}
					else if (operateType != NoteOperateType.GuideBegin)
					{
						if (operateType != NoteOperateType.GuideBeginNormal)
						{
							if (operateType != NoteOperateType.GuideBeginFlick)
							{
								goto IL_05e3;
							}
							noteBase = CreateGuideBeginFlickNote(pos, noteInfo);
						}
						else
						{
							noteBase = CreateGuideBeginNormalNote(pos, noteInfo);
						}
					}
					else
					{
						noteBase = CreateGuideBeginNote(pos, noteInfo);
					}
				}
				else if (operateType != NoteOperateType.HiddenSlideBegin)
				{
					if (operateType != NoteOperateType.HiddenSlideEnd)
					{
						goto IL_05e3;
					}
					noteBase = CreateHiddenSlideEndNote(pos, noteInfo);
				}
				else
				{
					noteBase = CreateHiddenSlideBeginNote(pos, noteInfo);
				}
			}
			else if (operateType > NoteOperateType.SlideEnd)
			{
				if (operateType > (NoteOperateType)59)
				{
					if (operateType <= NoteOperateType.SlideBeginTrace)
					{
						if (operateType != NoteOperateType.Trace)
						{
							if (operateType != NoteOperateType.SlideBeginTrace)
							{
								goto IL_05e3;
							}
							noteBase = CreateSlideBeginTraceNote(pos, noteInfo);
						}
						else
						{
							noteBase = CreateTraceNote(pos, noteInfo);
						}
					}
					else if (operateType != NoteOperateType.SlideEndTrace)
					{
						if (operateType != NoteOperateType.SlideConnectionTrace)
						{
							goto IL_05e3;
						}
						noteBase = CreateSlideConnectTraceNote(pos, noteInfo);
					}
					else
					{
						noteBase = CreateSlideEndTraceNote(pos, noteInfo);
					}
				}
				else if (operateType != NoteOperateType.Flick)
				{
					if (operateType != NoteOperateType.SlideBeginFlick)
					{
						if (operateType != NoteOperateType.SlideEndFlick)
						{
							goto IL_05e3;
						}
						noteBase = CreateSlideEndFlickNote(pos, noteInfo);
					}
					else
					{
						noteBase = CreateSlideBeginFlickNote(pos, noteInfo);
					}
				}
				else
				{
					noteBase = CreateFlickNote(pos, noteInfo);
					TryAddHiddenForFlickWithLineIndex(pos, noteInfo);
				}
			}
			else if (operateType <= NoteOperateType.SlideBegin)
			{
				if (operateType != NoteOperateType.Normal)
				{
					if (operateType != NoteOperateType.SlideBegin)
					{
						goto IL_05e3;
					}
					noteBase = CreateSlideBeginNote(pos, noteInfo);
				}
				else
				{
					noteBase = CreateNormalNote(pos, noteInfo);
				}
			}
			else if (operateType != NoteOperateType.SlideConnection)
			{
				if (operateType != NoteOperateType.SlideEnd)
				{
					goto IL_05e3;
				}
				noteBase = CreateSlideEndNote(pos, noteInfo);
			}
			else
			{
				noteBase = CreateSlideConnectionNote(pos, noteInfo);
			}
			goto IL_0686;
			IL_07e1:
			if (noteBase != null && IsFeverTargetNote(noteBase, out var fever))
			{
				noteBase.Fever = fever;
			}
			_result.Note = noteBase;
			StringBuilder logStringBuilder = _logStringBuilder;
			_result.ErrorLog = logStringBuilder.ToString();
			return _result;
			IL_05e3:
			Result result2 = _result;
			int currentNoteId = _currentNoteId;
			StringBuilder logStringBuilder2 = _logStringBuilder;
			result2.IsError = true;
			StringBuilder stringBuilder2 = logStringBuilder2.Append($"対応していない操作タイプのノーツです noteId:{currentNoteId} type:{noteInfo.OperateType}");
			noteBase = null;
			IL_0686:
			NoteOperateType operateType2 = noteInfo.OperateType;
			if (operateType2 > NoteOperateType.SlideBegin)
			{
				if ((uint)operateType2 <= 42u && (((((ulong)(1L << (int)operateType2) >> 22) & 1L) << 22) | ((((ulong)(1L << (int)operateType2) >> 40) & 7L) << 40)) != 0L)
				{
					goto IL_07ba;
				}
			}
			else if (operateType2 == NoteOperateType.Normal || operateType2 == NoteOperateType.SlideBegin)
			{
				goto IL_07ba;
			}
			goto IL_07e1;
			IL_07ba:
			TrySetPairNoteId(noteBase, _pairNoteTmpNote);
			_pairNoteTmpNote = noteBase;
			goto IL_07e1;
		}

		private NoteBase CreateNormalNote(IReadOnlyMusicScorePosition pos, INoteInfoData noteInfo)
		{
			return new NormalNote(offsetType: noteInfo.IsCritical ? JudgementAreaOffsetType.EasyDefault : JudgementAreaOffsetType.Default, id: _currentNoteId, pos: pos, noteInfoData: noteInfo);
		}

		private NoteBase CreateFlickNote(IReadOnlyMusicScorePosition pos, INoteInfoData noteInfo)
		{
			return new FlickNote(_currentNoteId, pos, noteInfo, JudgementAreaOffsetType.Flick);
		}

		private void TryAddHiddenForFlickWithLineIndex(IReadOnlyMusicScorePosition pos, INoteInfoData noteInfo)
		{
			if (noteInfo.LineIndexList.Count < 1)
			{
				return;
			}
			foreach (int lineIndex in noteInfo.LineIndexList)
			{
				if ((uint)lineIndex >> 31 << 31 == 0)
				{
					int num = _currentNoteLineIndexArray[lineIndex];
					if (num >= 1)
					{
						_currentNoteId++;
						int bar = noteInfo.Bar;
						int rhythm = noteInfo.Rhythm;
						int rhythmicUnit = noteInfo.RhythmicUnit;
						float barProgress = noteInfo.BarProgress;
						int musicScoreLaneCount = noteInfo.MusicScoreLaneCount;
						int laneIndex = noteInfo.LaneIndex;
						int width = noteInfo.Width;
						AddHiddenNote(new HiddenNote(noteInfoData: new NoteInfoData(bar, rhythm, rhythmicUnit, barProgress, musicScoreLaneCount, laneIndex, laneIndex, width, width, NoteOperateType.Hidden, slideAlong: false, isCritical: false, NoteDirection.Normal, NoteLineEaseType.Linear, NoteLineEaseType.Linear, lineIndex), id: _currentNoteId, pos: pos, lineIdList: new int[1] { num }), _lineNoteBeginDictionary);
					}
				}
			}
		}

		private NoteBase CreateSlideBeginNote(IReadOnlyMusicScorePosition pos, INoteInfoData noteInfo)
		{
			List<int> list = new List<int>();
			foreach (int lineIndex in noteInfo.LineIndexList)
			{
				int currentLineId = _currentLineId;
				_currentLineId = currentLineId + 1;
				list.Add(currentLineId + 1);
				_currentNoteLineIndexArray[lineIndex] = _currentLineId;
			}
			SlideBeginNote slideBeginNote = new SlideBeginNote(offsetType: (!noteInfo.IsCritical) ? JudgementAreaOffsetType.SlideBegin : JudgementAreaOffsetType.EasySlideBegin, id: _currentNoteId, pos: pos, noteInfoData: noteInfo, lineIdList: list);
			foreach (int item in list)
			{
				_lineNoteBeginDictionary[item] = slideBeginNote;
			}
			return slideBeginNote;
		}

		private NoteBase CreateSlideConnectionNote(IReadOnlyMusicScorePosition pos, INoteInfoData noteInfo)
		{
			int[] array = new int[1];
			int[] currentNoteLineIndexArray = _currentNoteLineIndexArray;
			int num = noteInfo.LineIndexList[0];
			if ((uint)num >= (uint)currentNoteLineIndexArray.Length)
			{
				throw new IndexOutOfRangeException();
			}
			if (array.Length == 0)
			{
				throw new IndexOutOfRangeException();
			}
			array[0] = currentNoteLineIndexArray[num];
			ConnectionNote connectionNote = new ConnectionNote(_currentNoteId, pos, noteInfo, array, JudgementAreaOffsetType.Slide);
			AddConnectionNote(connectionNote, _lineNoteBeginDictionary);
			return connectionNote;
		}

		private NoteBase CreateSlideEndNote(IReadOnlyMusicScorePosition pos, INoteInfoData noteInfo)
		{
			List<int> list = new List<int>();
			foreach (int lineIndex in noteInfo.LineIndexList)
			{
				int[] currentNoteLineIndexArray = _currentNoteLineIndexArray;
				int num = currentNoteLineIndexArray.Length;
				list.Add(currentNoteLineIndexArray[lineIndex]);
				_currentNoteLineIndexArray[lineIndex] = -1;
			}
			SlideEndNote slideEndNote = new SlideEndNote(_currentNoteId, pos, noteInfo, list, JudgementAreaOffsetType.SlideEnd);
			if (TrySetSlideNoteId(_bpmChangeEventList, _barChangeEventList, slideEndNote, _lineNoteBeginDictionary, out var slideBeginNoteList))
			{
				foreach (ILineBeginNote item in slideBeginNoteList)
				{
					item.AddEndNote(slideEndNote);
					slideEndNote.AddBeginNote(item as SlideBeginNote);
				}
			}
			return slideEndNote;
		}

		private NoteBase CreateSlideBeginFlickNote(IReadOnlyMusicScorePosition pos, INoteInfoData noteInfo)
		{
			List<int> list = new List<int>();
			foreach (int lineIndex in noteInfo.LineIndexList)
			{
				int currentLineId = _currentLineId;
				_currentLineId = currentLineId + 1;
				list.Add(currentLineId + 1);
				_currentNoteLineIndexArray[lineIndex] = _currentLineId;
			}
			SlideBeginFlickNote slideBeginFlickNote = new SlideBeginFlickNote(_currentNoteId, pos, noteInfo, list, JudgementAreaOffsetType.Flick);
			foreach (int item in list)
			{
				_lineNoteBeginDictionary[item] = slideBeginFlickNote;
			}
			return slideBeginFlickNote;
		}

		private NoteBase CreateSlideBeginTraceNote(IReadOnlyMusicScorePosition pos, INoteInfoData noteInfo)
		{
			List<int> list = new List<int>();
			foreach (int lineIndex in noteInfo.LineIndexList)
			{
				int currentLineId = _currentLineId;
				_currentLineId = currentLineId + 1;
				list.Add(currentLineId + 1);
				_currentNoteLineIndexArray[lineIndex] = _currentLineId;
			}
			SlideBeginTraceNote slideBeginTraceNote = new SlideBeginTraceNote(_currentNoteId, pos, noteInfo, list, JudgementAreaOffsetType.Trace);
			foreach (int item in list)
			{
				_lineNoteBeginDictionary[item] = slideBeginTraceNote;
			}
			return slideBeginTraceNote;
		}

		private NoteBase CreateSlideEndTraceNote(IReadOnlyMusicScorePosition pos, INoteInfoData noteInfo)
		{
			List<int> list = new List<int>();
			foreach (int lineIndex in noteInfo.LineIndexList)
			{
				int[] currentNoteLineIndexArray = _currentNoteLineIndexArray;
				int num = currentNoteLineIndexArray.Length;
				list.Add(currentNoteLineIndexArray[lineIndex]);
				_currentNoteLineIndexArray[lineIndex] = -1;
			}
			SlideEndTraceNote slideEndTraceNote = new SlideEndTraceNote(_currentNoteId, pos, noteInfo, list, JudgementAreaOffsetType.Trace);
			if (TrySetSlideNoteId(_bpmChangeEventList, _barChangeEventList, slideEndTraceNote, _lineNoteBeginDictionary, out var slideBeginNoteList))
			{
				foreach (ILineBeginNote item in slideBeginNoteList)
				{
					item.AddEndNote(slideEndTraceNote);
					slideEndTraceNote.AddBeginNote(item as SlideBeginNote);
				}
			}
			return slideEndTraceNote;
		}

		private NoteBase CreateSlideConnectTraceNote(IReadOnlyMusicScorePosition pos, INoteInfoData noteInfo)
		{
			int[] array = new int[1];
			int[] currentGuideNoteLineIndexArray = _currentGuideNoteLineIndexArray;
			int num = noteInfo.LineIndexList[0];
			if ((uint)num >= (uint)currentGuideNoteLineIndexArray.Length)
			{
				throw new IndexOutOfRangeException();
			}
			if (array.Length == 0)
			{
				throw new IndexOutOfRangeException();
			}
			array[0] = currentGuideNoteLineIndexArray[num];
			ConnectionTraceNote connectionTraceNote = new ConnectionTraceNote(_currentNoteId, pos, noteInfo, array, JudgementAreaOffsetType.Trace);
			AddConnectionNote(connectionTraceNote, _lineNoteBeginDictionary);
			return connectionTraceNote;
		}

		private NoteBase CreateSlideEndFlickNote(IReadOnlyMusicScorePosition pos, INoteInfoData noteInfo)
		{
			List<int> list = new List<int>();
			foreach (int lineIndex in noteInfo.LineIndexList)
			{
				int[] currentNoteLineIndexArray = _currentNoteLineIndexArray;
				int num = currentNoteLineIndexArray.Length;
				list.Add(currentNoteLineIndexArray[lineIndex]);
				_currentNoteLineIndexArray[lineIndex] = -1;
			}
			SlideEndFlickNote slideEndFlickNote = new SlideEndFlickNote(_currentNoteId, pos, noteInfo, list, JudgementAreaOffsetType.Flick);
			if (TrySetSlideNoteId(_bpmChangeEventList, _barChangeEventList, slideEndFlickNote, _lineNoteBeginDictionary, out var slideBeginNoteList))
			{
				foreach (ILineBeginNote item in slideBeginNoteList)
				{
					item.AddEndNote(slideEndFlickNote);
					slideEndFlickNote.AddBeginNote(item as SlideBeginNote);
				}
			}
			return slideEndFlickNote;
		}

		private NoteBase CreateTraceNote(IReadOnlyMusicScorePosition pos, INoteInfoData noteInfo)
		{
			return new TraceNote(_currentNoteId, pos, noteInfo, JudgementAreaOffsetType.Trace);
		}

		private NoteBase CreateHiddenNote(IReadOnlyMusicScorePosition pos, INoteInfoData noteInfo)
		{
			int num = _currentNoteLineIndexArray[noteInfo.LineIndexList[0]];
			HiddenNote hiddenNote;
			if (num <= 0)
			{
				num = _currentGuideNoteLineIndexArray[noteInfo.LineIndexList[0]];
				if (num <= 0)
				{
					Result result = _result;
					int currentNoteId = _currentNoteId;
					StringBuilder logStringBuilder = _logStringBuilder;
					result.IsError = true;
					StringBuilder stringBuilder = logStringBuilder.Append($"隠しノーツに対応するスライド/ガイドが見つかりません noteId:{currentNoteId} pos:{pos}");
					hiddenNote = null;
					return hiddenNote;
				}
			}
			hiddenNote = new HiddenNote(_currentNoteId, pos, noteInfo, new int[1] { num });
			AddHiddenNote(hiddenNote, _lineNoteBeginDictionary);
			return hiddenNote;
		}

		private NoteBase CreateHiddenSlideBeginNote(IReadOnlyMusicScorePosition pos, INoteInfoData noteInfo)
		{
			List<int> list = new List<int>();
			foreach (int lineIndex in noteInfo.LineIndexList)
			{
				int currentLineId = _currentLineId;
				_currentLineId = currentLineId + 1;
				list.Add(currentLineId + 1);
				_currentNoteLineIndexArray[lineIndex] = _currentLineId;
			}
			HiddenSlideBeginNote hiddenSlideBeginNote = new HiddenSlideBeginNote(_currentNoteId, pos, noteInfo, list, JudgementAreaOffsetType.Trace);
			foreach (int item in list)
			{
				_lineNoteBeginDictionary[item] = hiddenSlideBeginNote;
			}
			return hiddenSlideBeginNote;
		}

		private NoteBase CreateHiddenSlideEndNote(IReadOnlyMusicScorePosition pos, INoteInfoData noteInfo)
		{
			List<int> list = new List<int>();
			foreach (int lineIndex in noteInfo.LineIndexList)
			{
				int[] currentNoteLineIndexArray = _currentNoteLineIndexArray;
				int num = currentNoteLineIndexArray.Length;
				list.Add(currentNoteLineIndexArray[lineIndex]);
				_currentNoteLineIndexArray[lineIndex] = -1;
			}
			HiddenSlideEndNote hiddenSlideEndNote = new HiddenSlideEndNote(_currentNoteId, pos, noteInfo, list, JudgementAreaOffsetType.Trace);
			if (TrySetSlideNoteId(_bpmChangeEventList, _barChangeEventList, hiddenSlideEndNote, _lineNoteBeginDictionary, out var slideBeginNoteList))
			{
				foreach (ILineBeginNote item in slideBeginNoteList)
				{
					item.AddEndNote(hiddenSlideEndNote);
					hiddenSlideEndNote.AddBeginNote(item as SlideBeginNote);
				}
			}
			return hiddenSlideEndNote;
		}

		private NoteBase CreateGuideBeginNote(IReadOnlyMusicScorePosition pos, INoteInfoData noteInfo)
		{
			List<int> list = new List<int>();
			foreach (int lineIndex in noteInfo.LineIndexList)
			{
				int currentGuideLineId = _currentGuideLineId;
				_currentGuideLineId = currentGuideLineId + 1;
				list.Add(currentGuideLineId + 10001);
				_currentGuideNoteLineIndexArray[lineIndex] = currentGuideLineId + 10001;
			}
			GuideBeginNote guideBeginNote = new GuideBeginNote(_currentNoteId, pos, noteInfo, list);
			foreach (int item in list)
			{
				_lineNoteBeginDictionary[item] = guideBeginNote;
			}
			return guideBeginNote;
		}

		private NoteBase CreateGuideBeginNormalNote(IReadOnlyMusicScorePosition pos, INoteInfoData noteInfo)
		{
			List<int> list = new List<int>();
			foreach (int lineIndex in noteInfo.LineIndexList)
			{
				int currentGuideLineId = _currentGuideLineId;
				_currentGuideLineId = currentGuideLineId + 1;
				list.Add(currentGuideLineId + 10001);
				_currentGuideNoteLineIndexArray[lineIndex] = currentGuideLineId + 10001;
			}
			GuideBeginNormalNote guideBeginNormalNote = new GuideBeginNormalNote(_currentNoteId, pos, noteInfo, list);
			foreach (int item in list)
			{
				_lineNoteBeginDictionary[item] = guideBeginNormalNote;
			}
			return guideBeginNormalNote;
		}

		private NoteBase CreateGuideBeginFlickNote(IReadOnlyMusicScorePosition pos, INoteInfoData noteInfo)
		{
			List<int> list = new List<int>();
			foreach (int lineIndex in noteInfo.LineIndexList)
			{
				int currentGuideLineId = _currentGuideLineId;
				_currentGuideLineId = currentGuideLineId + 1;
				list.Add(currentGuideLineId + 10001);
				_currentGuideNoteLineIndexArray[lineIndex] = currentGuideLineId + 10001;
			}
			GuideBeginFlickNote guideBeginFlickNote = new GuideBeginFlickNote(_currentNoteId, pos, noteInfo, list);
			foreach (int item in list)
			{
				_lineNoteBeginDictionary[item] = guideBeginFlickNote;
			}
			return guideBeginFlickNote;
		}

		private NoteBase CreateGuideEndNote(IReadOnlyMusicScorePosition pos, INoteInfoData noteInfo)
		{
			List<int> list = new List<int>();
			foreach (int lineIndex in noteInfo.LineIndexList)
			{
				int[] currentGuideNoteLineIndexArray = _currentGuideNoteLineIndexArray;
				int num = currentGuideNoteLineIndexArray.Length;
				list.Add(currentGuideNoteLineIndexArray[lineIndex]);
				_currentGuideNoteLineIndexArray[lineIndex] = -1;
			}
			GuideEndNote guideEndNote = new GuideEndNote(_currentNoteId, pos, noteInfo, list, JudgementAreaOffsetType.Default);
			if (TrySetSlideNoteId(_bpmChangeEventList, _barChangeEventList, guideEndNote, _lineNoteBeginDictionary, out var slideBeginNoteList))
			{
				foreach (ILineBeginNote item in slideBeginNoteList)
				{
					item.AddEndNote(guideEndNote);
				}
			}
			return guideEndNote;
		}

		private NoteBase CreateGuideBeginTraceNote(IReadOnlyMusicScorePosition pos, INoteInfoData noteInfo)
		{
			List<int> list = new List<int>();
			foreach (int lineIndex in noteInfo.LineIndexList)
			{
				int currentGuideLineId = _currentGuideLineId;
				_currentGuideLineId = currentGuideLineId + 1;
				list.Add(currentGuideLineId + 10001);
				_currentGuideNoteLineIndexArray[lineIndex] = currentGuideLineId + 10001;
			}
			GuideBeginTraceNote guideBeginTraceNote = new GuideBeginTraceNote(_currentNoteId, pos, noteInfo, list, JudgementAreaOffsetType.Trace);
			foreach (int item in list)
			{
				_lineNoteBeginDictionary[item] = guideBeginTraceNote;
			}
			return guideBeginTraceNote;
		}

		private NoteBase CreateGuideEndTraceNote(IReadOnlyMusicScorePosition pos, INoteInfoData noteInfo)
		{
			List<int> list = new List<int>();
			foreach (int lineIndex in noteInfo.LineIndexList)
			{
				int[] currentGuideNoteLineIndexArray = _currentGuideNoteLineIndexArray;
				int num = currentGuideNoteLineIndexArray.Length;
				list.Add(currentGuideNoteLineIndexArray[lineIndex]);
				_currentGuideNoteLineIndexArray[lineIndex] = -1;
			}
			GuideEndTraceNote guideEndTraceNote = new GuideEndTraceNote(_currentNoteId, pos, noteInfo, list, JudgementAreaOffsetType.Trace);
			if (TrySetSlideNoteId(_bpmChangeEventList, _barChangeEventList, guideEndTraceNote, _lineNoteBeginDictionary, out var slideBeginNoteList))
			{
				foreach (ILineBeginNote item in slideBeginNoteList)
				{
					item.AddEndNote(guideEndTraceNote);
				}
			}
			return guideEndTraceNote;
		}

		private static void TrySetPairNoteId(NoteBase note, NoteBase tmpNote)
		{
			if (tmpNote == null || !MusicScoreUtility.EqualMusicInfoPosition(tmpNote.MusicScorePosition, note.MusicScorePosition))
			{
				return;
			}
			int laneStartIndex = note.LaneStartIndex;
			int laneEndIndex = note.LaneEndIndex;
			int laneStartIndex2 = tmpNote.LaneStartIndex;
			int laneEndIndex2 = tmpNote.LaneEndIndex;
			NoteOperateType noteOperateType = note.NoteOperateType;
			NoteOperateType noteOperateType2;
			if (noteOperateType > NoteOperateType.HiddenSlideEnd)
			{
				if (noteOperateType == NoteOperateType.GuideBegin || noteOperateType == NoteOperateType.GuideEnd || (uint)(noteOperateType + -120) <= 2u)
				{
					noteOperateType2 = tmpNote.NoteOperateType;
				}
			}
			else if ((uint)(noteOperateType + -20) <= 62u && (((1L << (int)(noteOperateType + -20)) & 7L) | (long)((((ulong)(1L << (int)(noteOperateType + -20)) >> 60) & 1L) << 60) | (long)((((ulong)(1L << (int)(noteOperateType + -20)) >> 62) & 1L) << 62)) != 0L)
			{
				noteOperateType2 = tmpNote.NoteOperateType;
			}
			int id = tmpNote.Id;
			int id2 = note.Id;
			note.SetPairNoteId(id);
			tmpNote.SetPairNoteId(id2);
		}

		private bool TrySetSlideNoteId(IReadOnlyList<BPMChangeEvent> bpmChangeEventList, IReadOnlyList<BarChangeEvent> barChangeEventList, ILineEndNote slideEndNote, IDictionary<int, ILineBeginNote> tmpSlideNote, out List<ILineBeginNote> slideBeginNoteList)
		{
			slideBeginNoteList = _lineBeginNoteCacheList;
			slideBeginNoteList.Clear();
			using IEnumerator<int> enumerator = slideEndNote.LineIdList.GetEnumerator();
			bool flag;
			while (true)
			{
				flag = enumerator.MoveNext();
				if (!flag)
				{
					return !flag;
				}
				int lineId;
				if (!tmpSlideNote.ContainsKey(lineId = enumerator.Current))
				{
					return !flag;
				}
				if (tmpSlideNote[lineId] == null)
				{
					break;
				}
				ILineBeginNote lineBeginNote = tmpSlideNote[lineId];
				slideBeginNoteList.Add(lineBeginNote);
				List<INote> list = (from x in lineBeginNote.ViewNoteList
					where x.LineIdList.Contains(lineId)
					orderby x.MusicScorePosition.Bar, x.MusicScorePosition.BarProgress
					select x).ToList();
				list.Add(slideEndNote);
				INote note = list.First((INote n) => !n.SlideAlong);
				IReadOnlyMusicScorePosition musicScorePosition = lineBeginNote.MusicScorePosition;
				IReadOnlyMusicScorePosition musicScorePosition2 = slideEndNote.MusicScorePosition;
				List<IReadOnlyMusicScorePosition> list2 = (from x in list.Where((INote x) =>
					{
						if (slideEndNote != x)
						{
							NoteOperateType noteOperateType = x.NoteOperateType;
							if (noteOperateType > NoteOperateType.HiddenSlideEnd)
							{
								switch (noteOperateType)
								{
								case NoteOperateType.GuideBegin:
									return false;
								case NoteOperateType.GuideEnd:
									return false;
								}
								if ((uint)(noteOperateType + -121) < 3u)
								{
									return false;
								}
							}
							else
							{
								switch (noteOperateType)
								{
								case NoteOperateType.None:
									return false;
								case NoteOperateType.HiddenSlideBegin:
									return false;
								case NoteOperateType.HiddenSlideEnd:
									return false;
								}
							}
							return true;
						}
						return false;
					})
					select x.MusicScorePosition).ToList();
				List<IReadOnlyMusicScorePosition> list3 = GetBeatsBetweenNotes(musicScorePosition, musicScorePosition2, list2, bpmChangeEventList, barChangeEventList).ToList();
				if (list3.Count >= 1)
				{
					int num = 0;
					int num2 = 0;
					INote note2 = lineBeginNote;
					while (true)
					{
						IReadOnlyMusicScorePosition pos = list3[num];
						bool flag2;
						if (!list.Any((INote x) =>
						{
							NoteOperateType noteOperateType = x.NoteOperateType;
							if (noteOperateType > NoteOperateType.HiddenSlideEnd)
							{
								if (noteOperateType != NoteOperateType.GuideBegin && noteOperateType != NoteOperateType.GuideEnd && (uint)(noteOperateType + -121) >= 3u)
								{
									return IsSamePosition(x.MusicScorePosition, pos);
								}
							}
							else if (noteOperateType != NoteOperateType.None && noteOperateType != NoteOperateType.HiddenSlideBegin && noteOperateType != NoteOperateType.HiddenSlideEnd)
							{
								return IsSamePosition(x.MusicScorePosition, pos);
							}
							return false;
						}))
						{
							double sixteenthMs = 15000.0 / (double)GetBpmAtTimeMs(pos.TimeMs, bpmChangeEventList);
							flag2 = list2.Any((IReadOnlyMusicScorePosition mp) =>
							{
								int timeMs5 = pos.TimeMs;
								return (double)mp.TimeMs - sixteenthMs <= (double)timeMs5 && pos.TimeMs < mp.TimeMs;
							});
							if (num == 0)
							{
								int timeMs = pos.TimeMs;
								int timeMs2 = musicScorePosition.TimeMs;
								if (sixteenthMs > (double)(timeMs - timeMs2))
								{
									flag2 = true;
									goto IL_0652;
								}
							}
							if (num == list3.Count + -1)
							{
								int timeMs3 = musicScorePosition2.TimeMs;
								int timeMs4 = pos.TimeMs;
								if (sixteenthMs > (double)(timeMs3 - timeMs4))
								{
									flag2 = true;
									goto IL_0652;
								}
							}
							goto IL_0652;
						}
						IL_09fe:
						if (num + 1 >= list3.Count)
						{
							break;
						}
						num++;
						continue;
						IL_0652:
						while (true)
						{
							int bar = note.MusicScorePosition.Bar;
							float barProgress = note.MusicScorePosition.BarProgress;
							int bar2 = pos.Bar;
							if (!(barProgress + (float)bar < pos.BarProgress + (float)bar2))
							{
								break;
							}
							INote note3 = list[num2];
							if (note3.Id == note.Id)
							{
								num2++;
								continue;
							}
							bool slideAlong = note3.SlideAlong;
							INote note4 = ((!slideAlong) ? note3 : note);
							int num3 = num2 + 1;
							note2 = ((!slideAlong) ? note : note2);
							num2 = num3;
							note = note4;
						}
						(float, float) lanePosition = MusicScoreUtility.GetLanePosition(pos, note2, note);
						int num4 = lineId;
						SlideComboNote slideComboNote;
						if (flag2)
						{
							int id = num4 + num * 10000 + 10000;
							int[] array = new int[1];
							if (array.Length == 0)
							{
								throw new IndexOutOfRangeException();
							}
							int num5 = lineId;
							ILineEndNote lineEndNote = slideEndNote;
							array[0] = num5;
							slideComboNote = new SkipSlideComboNote(musicScoreLaneCount: lineEndNote.MusicScoreLaneCount, pos: pos, lineEndNote: slideEndNote, id: id, lineIdList: array, laneStart: lanePosition.Item1, laneEnd: lanePosition.Item2, lineBeginNote: lineBeginNote, offsetType: JudgementAreaOffsetType.Slide);
						}
						else
						{
							int id2 = num4 + num * 10000 + 10000;
							int[] array2 = new int[1];
							if (array2.Length == 0)
							{
								throw new IndexOutOfRangeException();
							}
							int num6 = lineId;
							ILineEndNote lineEndNote2 = slideEndNote;
							array2[0] = num6;
							slideComboNote = new SlideComboNote(musicScoreLaneCount: lineEndNote2.MusicScoreLaneCount, pos: pos, lineEndNote: slideEndNote, id: id2, lineIdList: array2, laneStart: lanePosition.Item1, laneEnd: lanePosition.Item2, lineBeginNote: lineBeginNote, offsetType: JudgementAreaOffsetType.Slide);
						}
						if (IsFeverTargetNote(slideComboNote, out var fever))
						{
							slideComboNote.Fever = fever;
						}
						lineBeginNote.AddCombo(slideComboNote);
						goto IL_09fe;
					}
				}
				tmpSlideNote[lineId] = null;
			}
			return !flag;
		}

		private static IEnumerable<IReadOnlyMusicScorePosition> GetBeatsBetweenNotes(IReadOnlyMusicScorePosition startPos, IReadOnlyMusicScorePosition endPos, IReadOnlyList<IReadOnlyMusicScorePosition> visibleMidpoints, IReadOnlyList<BPMChangeEvent> bpmChangeEventList, IReadOnlyList<BarChangeEvent> barChangeEventList)
		{
			List<IReadOnlyMusicScorePosition> boundaries = new List<IReadOnlyMusicScorePosition>();
			boundaries.Add(startPos);
			boundaries.AddRange(visibleMidpoints);
			boundaries.Add(endPos);
			int s = 0;
			int num = 0;
			while (true)
			{
				List<IReadOnlyMusicScorePosition> list = boundaries;
				if (num >= list.Count + -1)
				{
					break;
				}
				foreach (IReadOnlyMusicScorePosition relativeEighthNotePosition in GetRelativeEighthNotePositions(list[num], boundaries[s + 1], bpmChangeEventList, barChangeEventList))
				{
					yield return relativeEighthNotePosition;
				}
				int num2 = s;
				s = num2 + 1;
				num = num2 + 1;
			}
		}

		[IteratorStateMachine(typeof(_003CGetRelativeEighthNotePositions_003Ed__45))]
		private static IEnumerable<IReadOnlyMusicScorePosition> GetRelativeEighthNotePositions(IReadOnlyMusicScorePosition segStart, IReadOnlyMusicScorePosition segEnd, IReadOnlyList<BPMChangeEvent> bpmChangeEventList, IReadOnlyList<BarChangeEvent> barChangeEventList)
		{
			//yield-return decompiler failed: Unable to find new state assignment for yield return
			_003CGetRelativeEighthNotePositions_003Ed__45 obj = new _003CGetRelativeEighthNotePositions_003Ed__45(-2);
			obj._003C_003E3__segStart = segStart;
			obj._003C_003E3__segEnd = segEnd;
			obj._003C_003E3__bpmChangeEventList = bpmChangeEventList;
			obj._003C_003E3__barChangeEventList = barChangeEventList;
			return obj;
		}

		private static float GetBpmAtTimeMs(int targetMs, IReadOnlyList<BPMChangeEvent> bpmChangeEvents)
		{
			IEnumerator<BPMChangeEvent> enumerator = bpmChangeEvents.GetEnumerator();
			float result = 160f;
			try
			{
				while (enumerator.MoveNext())
				{
					BPMChangeEvent current = enumerator.Current;
					if (current.MusicScorePosition.TimeMs <= targetMs)
					{
						result = current.ChangeBPM;
					}
				}
				return result;
			}
			finally
			{
				enumerator?.Dispose();
			}
		}

		private static void AddConnectionNote(ConnectionNote connectionNote, IDictionary<int, ILineBeginNote> tmpSlideNote)
		{
			int key = connectionNote.LineIdList[0];
			if (tmpSlideNote.ContainsKey(key) && tmpSlideNote[key] != null)
			{
				tmpSlideNote[key].AddConnection(connectionNote);
			}
		}

		private static void AddHiddenNote(HiddenNote hiddenNote, IDictionary<int, ILineBeginNote> tmpSlideNote)
		{
			int key = hiddenNote.LineIdList[0];
			if (tmpSlideNote.ContainsKey(key) && tmpSlideNote[key] != null)
			{
				tmpSlideNote[key].AddHidden(hiddenNote);
			}
		}

		private static bool IsSamePosition(IReadOnlyMusicScorePosition l, IReadOnlyMusicScorePosition r)
		{
			if (l.Bar == r.Bar)
			{
				float barProgress = l.BarProgress;
				float barProgress2 = r.BarProgress;
				float num = ((!(Math.Abs(barProgress) > Math.Abs(barProgress2))) ? Math.Abs(barProgress2) : Math.Abs(barProgress)) * 1E-06f;
				float epsilon = Mathf.Epsilon;
				return Math.Abs(barProgress2 - barProgress) < ((!(num > epsilon * 8f)) ? (epsilon * 8f) : num);
			}
			return false;
		}

		private bool IsFeverTargetNote(INote note, out IFever fever)
		{
			IReadOnlyMusicScorePosition musicScorePosition = note.MusicScorePosition;
			bool result;
			using (IEnumerator<IFever> enumerator = _feverList.GetEnumerator())
			{
				while (true)
				{
					if (enumerator.MoveNext())
					{
						IFever current = enumerator.Current;
						IReadOnlyMusicScorePosition startPosition = current.StartPosition;
						IReadOnlyMusicScorePosition endPosition = current.EndPosition;
						if (startPosition.TimeMs > musicScorePosition.TimeMs || musicScorePosition.TimeMs > endPosition.TimeMs)
						{
							continue;
						}
						fever = current;
						result = true;
						break;
					}
					result = false;
					goto end_IL_002a;
				}
				goto IL_0169;
				end_IL_002a:;
			}
			fever = null;
			result = false;
			IL_0169:
			return result;
		}
	}
}
