using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace FTLiveSimulator
{
	public sealed class SsMusicScoreConverter : IMusicScoreConverter
	{
		private sealed class LineIndexAssigner
		{
			private readonly List<(int LineIdx, int EndTick)> _inUse = new List<(int, int)>();

			private readonly int _maxLines;

			public LineIndexAssigner(int maxLines)
			{
				_maxLines = maxLines;
			}

			public int Acquire(int startTick)
			{
				int num = _inUse.Count;
				HashSet<int> hashSet;
				List<(int, int)>.Enumerator enumerator;
				if (num + -1 >= 0)
				{
					while (true)
					{
						if (_inUse[num + -1].EndTick < startTick)
						{
							_inUse.RemoveAt(num + -1);
						}
						if (num + -1 <= 0)
						{
							break;
						}
						num += -1;
					}
					hashSet = new HashSet<int>();
					enumerator = _inUse.GetEnumerator();
				}
				else
				{
					hashSet = new HashSet<int>();
					enumerator = _inUse.GetEnumerator();
				}
				try
				{
					while (enumerator.MoveNext())
					{
						bool flag = hashSet.Add(enumerator.Current.Item1);
					}
				}
				finally
				{
					enumerator.Dispose();
				}
				int maxLines = _maxLines;
				if (maxLines >= 1)
				{
					int num2 = 0;
					while (true)
					{
						if (hashSet.Contains(num2))
						{
							maxLines = _maxLines;
							if (num2 + 1 >= maxLines)
							{
								break;
							}
							num2++;
							continue;
						}
						return num2;
					}
				}
				throw new InvalidOperationException($".ss: lineIndex 枯渇 (最大 {maxLines}). startTick={startTick}");
			}

			public void Register(int lineIdx, int endTick)
			{
				List<(int, int)> inUse = _inUse;
				(int, int) tuple = default;
				inUse.Add((lineIdx, endTick));
			}
		}

		private readonly MusicScoreNoteCreator _noteCreator = new MusicScoreNoteCreator();

		private readonly StringBuilder _logBuilder = new StringBuilder(256);

		public IMusicScoreConverter.Result Load(int startNoteId, byte[] jsonBytes, int slideNoteComboRhythmicUnit, bool isMirror = false)
		{
			StringBuilder stringBuilder = _logBuilder.Clear();
			SsRoot ssRoot;
			string log;
			try
			{
				ssRoot = SsRootDeserializer.Deserialize(jsonBytes);
			}
			catch (Exception ex)
			{
				log = ".ss デシリアライズ失敗: " + ex.Message;
				return Error(log);
			}
			if (ssRoot != null)
			{
				SsScore score = ssRoot.Score;
				if (score != null)
				{
					SsEvents events = score.Events;
					SsTickConverter ssTickConverter = new SsTickConverter(bpms: events.Bpm, sigs: events.Sig);
					List<NoteInfoData> list = new List<NoteInfoData>();
					BuildNoteInfoList(ssRoot.Score.Notes, ssTickConverter, isMirror, list);
					IReadOnlyList<BPMChangeEvent> bpmChangeEventList = BuildBpmEvents(ssRoot.Score.Events.Bpm, ssTickConverter);
					IReadOnlyList<BarChangeEvent> barChangeEventList = BuildBarEvents(ssRoot.Score.Events.Sig, ssTickConverter);
					IReadOnlyList<IFever> readOnlyList = BuildFeverList(ssRoot.Score.Events.Fever, ssTickConverter);
					IReadOnlyList<SkillEvent> skillEventList = BuildSkillList(ssRoot.Score.Events.Skill, ssTickConverter);
					IReadOnlyList<CallChangeEvent> callChangeEventList = BuildCallList(ssRoot.Score.Events.Call, ssTickConverter);
					int num;
					bool flag;
					if (list.Count != 0)
					{
						num = list.Max((NoteInfoData n) => n.Bar);
						flag = (uint)num >> 31 != 0;
					}
					else
					{
						num = 0;
						flag = false;
					}
					List<int> list2 = new List<int>(num + 1);
					if (!flag)
					{
						int num2 = 0;
						while (true)
						{
							list2.Add(ssTickConverter.TickToTimeMs(ssTickConverter.BarHeadTick(num2)));
							if (num2 + 1 > num)
							{
								break;
							}
							num2++;
						}
					}
					IReadOnlyDictionary<float, Dictionary<int, List<INoteInfoData>>> noteInfoDict = BuildNoteInfoDictionary(list);
					_noteCreator.Initialize(startNoteId, bpmChangeEventList, barChangeEventList, readOnlyList, slideNoteComboRhythmicUnit);
					IReadOnlyDictionary<float, List<INote>> readOnlyDictionary = CreateNoteDictionary(noteInfoDict);
					IReadOnlyDictionary<int, INoteLine> noteLineList = MusicScoreNoteLineCreator.CreateNoteLineDictionary(readOnlyDictionary);
					MusicScore musicScore = new MusicScore();
					musicScore.SetLaneCount(24);
					musicScore.SetNoteList(readOnlyDictionary);
					musicScore.SetNoteLineList(noteLineList);
					musicScore.SetBpmChangeEventList(bpmChangeEventList);
					musicScore.SetBarChangeEventList(barChangeEventList);
					musicScore.SetFeverEventList(readOnlyList);
					musicScore.SetSkillEventList(skillEventList);
					musicScore.SetCallChangeEventList(callChangeEventList);
					musicScore.SetBarLineTimeMsList(list2);
					return new IMusicScoreConverter.Result(musicScore, _logBuilder.ToString(), isError: false);
				}
				log = ".ss: score セクションが見つかりません";
			}
			else
			{
				log = ".ss: score セクションが見つかりません";
			}
			return Error(log);
		}

		private IMusicScoreConverter.Result Error(string log)
		{
			StringBuilder stringBuilder = _logBuilder.AppendLine(log);
			return new IMusicScoreConverter.Result(null, _logBuilder.ToString(), isError: true);
		}

		private void BuildNoteInfoList(List<SsNote> notes, SsTickConverter tickConv, bool isMirror, List<NoteInfoData> outList)
		{
			HashSet<(int, int, int)> hashSet = new HashSet<(int, int, int)>();
			foreach (SsNote note in notes)
			{
				if (note.Type != SsNoteType.Guide)
				{
					continue;
				}
				List<SsNote> node = note.Node;
				if (node != null && node.Count != 0)
				{
					SsNote ssNote = node[0];
					if (!ssNote.PosAuto)
					{
						bool flag = hashSet.Add(MakeOverlapKey(ssNote.T, ssNote.Pos, ssNote.Size));
					}
				}
			}
			Dictionary<(int, int, int), SsNote> dictionary = new Dictionary<(int, int, int), SsNote>();
			HashSet<int> hashSet2 = new HashSet<int>();
			if (notes.Count >= 1)
			{
				int num = 0;
				int count;
				while (true)
				{
					SsNote ssNote2 = notes[num];
					if (ssNote2.Type <= SsNoteType.Trace)
					{
						(int, int, int) tuple = MakeOverlapKey(ssNote2.T, ssNote2.Pos, ssNote2.Size);
						if (hashSet.Contains(tuple) && !dictionary.ContainsKey(tuple))
						{
							dictionary[tuple] = ssNote2;
							bool flag2 = hashSet2.Add(num);
						}
					}
					count = notes.Count;
					if (num + 1 >= count)
					{
						break;
					}
					num++;
				}
				if (count >= 1)
				{
					int num2 = 0;
					while (true)
					{
						if (!hashSet2.Contains(num2))
						{
							SsNote ssNote3 = notes[num2];
							if (ssNote3.Type <= SsNoteType.Trace)
							{
								outList.Add(this.BuildSingleNoteInfo(ssNote3, tickConv, isMirror));
							}
						}
						if (num2 + 1 >= notes.Count)
						{
							break;
						}
						num2++;
					}
				}
			}
			List<(int, SsNote)> list = new List<(int, SsNote)>();
			if (notes.Count >= 1)
			{
				int num3 = 0;
				while (true)
				{
					if (notes[num3].Type == SsNoteType.Long && notes[num3].Node != null && notes[num3].Node.Count >= 2)
					{
						SsNote item = notes[num3];
						(int, SsNote) tuple2 = default;
						list.Add((num3, item));
					}
					if (num3 + 1 >= notes.Count)
					{
						break;
					}
					num3++;
				}
			}
			list.Sort(((int OrderIdx, SsNote Note) a, (int OrderIdx, SsNote Note) b) =>
			{
				SsNote ssNote4 = a.Note.Node[0];
				if (ssNote4 == null)
				{
					throw new NullReferenceException();
				}
				int t = b.Note.Node[0].T;
				int num5 = ssNote4.T.CompareTo(t);
				if (num5 == 0)
				{
					num5 = ((int)a.OrderIdx).CompareTo(b.OrderIdx);
				}
				return num5;
			});
			LineIndexAssigner assigner = new LineIndexAssigner(20);
			BuildLongOrGuideNoteInfos(list, isLong: true, tickConv, isMirror, outList, null, assigner);
			List<(int, SsNote)> list2 = new List<(int, SsNote)>();
			if (notes.Count >= 1)
			{
				int num4 = 0;
				while (true)
				{
					if (notes[num4].Type == SsNoteType.Guide && notes[num4].Node != null && notes[num4].Node.Count >= 2)
					{
						SsNote item2 = notes[num4];
						(int, SsNote) tuple3 = default;
						list2.Add((num4, item2));
					}
					if (num4 + 1 >= notes.Count)
					{
						break;
					}
					num4++;
				}
			}
			list2.Sort(((int OrderIdx, SsNote Note) a, (int OrderIdx, SsNote Note) b) =>
			{
				SsNote ssNote4 = a.Note.Node[0];
				if (ssNote4 == null)
				{
					throw new NullReferenceException();
				}
				int t = b.Note.Node[0].T;
				int num5 = ssNote4.T.CompareTo(t);
				if (num5 == 0)
				{
					num5 = ((int)a.OrderIdx).CompareTo(b.OrderIdx);
				}
				return num5;
			});
			BuildLongOrGuideNoteInfos(list2, isLong: false, tickConv, isMirror, outList, dictionary, assigner);
		}

		private NoteInfoData BuildSingleNoteInfo(SsNote n, SsTickConverter tickConv, bool isMirror)
		{
			SsTickConverter.BarPosition barPosition = tickConv.TickToBarPosition(n.T);
			float pos = n.Pos;
			float size = n.Size;
			float num = 24f - (pos + 0f) - size;
			double num4;
			if (!(((!isMirror) ? (pos + 0f) : num) >= 0f))
			{
				if ((((double)((!isMirror) ? (pos + 0f) : num) != Math.Truncate((!isMirror) ? (pos + 0f) : num)) ? ((double)((!isMirror) ? (pos + 0f) : num) - Math.Truncate((!isMirror) ? (pos + 0f) : num)) : (((double)((!isMirror) ? (pos + 0f) : num) == 0.0) ? ((double)((!isMirror) ? (pos + 0f) : num)) : ((!((double)((!isMirror) ? (pos + 0f) : num) < 0.0)) ? 0.0 : -0.0))) == -0.5)
				{
					double num2 = -1.0;
					double num3 = Math.Truncate((!isMirror) ? (pos + 0f) : num);
					num4 = (((((num3 != num3) ? 0L : ((!(num3 < 9.223372036854776E+18)) ? long.MaxValue : ((num3 > -9.223372036854776E+18) ? ((long)num3) : long.MinValue))) & 1L) != 0L) ? (Math.Truncate((!isMirror) ? (pos + 0f) : num) + num2) : Math.Truncate((!isMirror) ? (pos + 0f) : num));
				}
				else
				{
					num4 = Math.Ceiling((double)((!isMirror) ? (pos + 0f) : num) + -0.5);
				}
			}
			else if ((((double)((!isMirror) ? (pos + 0f) : num) != Math.Truncate((!isMirror) ? (pos + 0f) : num)) ? ((double)((!isMirror) ? (pos + 0f) : num) - Math.Truncate((!isMirror) ? (pos + 0f) : num)) : (((double)((!isMirror) ? (pos + 0f) : num) == 0.0) ? ((double)((!isMirror) ? (pos + 0f) : num)) : ((!((double)((!isMirror) ? (pos + 0f) : num) < 0.0)) ? 0.0 : -0.0))) == 0.5)
			{
				double num2 = 1.0;
				double num5 = Math.Truncate((!isMirror) ? (pos + 0f) : num);
				num4 = (((((num5 != num5) ? 0L : ((!(num5 < 9.223372036854776E+18)) ? long.MaxValue : ((num5 > -9.223372036854776E+18) ? ((long)num5) : long.MinValue))) & 1L) != 0L) ? (Math.Truncate((!isMirror) ? (pos + 0f) : num) + num2) : Math.Truncate((!isMirror) ? (pos + 0f) : num));
			}
			else
			{
				num4 = Math.Floor((double)((!isMirror) ? (pos + 0f) : num) + 0.5);
			}
			float size2 = n.Size;
			double num9;
			if (!(size2 >= 0f))
			{
				double num6 = Math.Truncate(size2);
				if ((((double)size2 != num6) ? ((double)size2 - num6) : (((double)size2 == 0.0) ? ((double)size2) : ((!((double)size2 < 0.0)) ? 0.0 : -0.0))) == -0.5)
				{
					double num7 = -1.0;
					double num8 = num6;
					num9 = (((((num8 != num8) ? 0L : ((!(num8 < 9.223372036854776E+18)) ? long.MaxValue : ((num8 > -9.223372036854776E+18) ? ((long)num8) : long.MinValue))) & 1L) != 0L) ? (num6 + num7) : num6);
				}
				else
				{
					num9 = Math.Ceiling((double)size2 + -0.5);
				}
			}
			else
			{
				double num10 = Math.Truncate(size2);
				if ((((double)size2 != num10) ? ((double)size2 - num10) : (((double)size2 == 0.0) ? ((double)size2) : ((!((double)size2 < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num7 = 1.0;
					double num11 = num10;
					num9 = (((((num11 != num11) ? 0L : ((!(num11 < 9.223372036854776E+18)) ? long.MaxValue : ((num11 > -9.223372036854776E+18) ? ((long)num11) : long.MinValue))) & 1L) != 0L) ? (num10 + num7) : num10);
				}
				else
				{
					num9 = Math.Floor((double)size2 + 0.5);
				}
			}
			int val;
			if (num9 == double.PositiveInfinity)
			{
				val = int.MinValue;
			}
			else
			{
				double num12 = num9;
				val = ((num12 == num12) ? ((!(num12 < 2147483648.0)) ? int.MaxValue : ((num12 > -2147483648.0) ? ((int)num12) : int.MinValue)) : 0);
			}
			int width = Math.Max(1, val);
			SsNoteType type = n.Type;
			NoteDirection noteDirection;
			NoteOperateType noteOperateType;
			if (type == SsNoteType.Flick)
			{
				SsFlickDir dir = n.Dir;
				noteDirection = ((dir != SsFlickDir.Left) ? ((NoteDirection)((((dir == SsFlickDir.Right) ? 1 : 0) & 1) << 1)) : ((NoteDirection)dir));
				noteOperateType = NoteOperateType.Flick;
			}
			else
			{
				noteOperateType = NoteOperateType.Normal;
				noteDirection = NoteDirection.Normal;
			}
			float num13 = 24f - (pos + 0f) - size;
			float size3 = n.Size;
			bool crit = n.Crit;
			int bar = barPosition.Bar;
			int rhythm = barPosition.Rhythm;
			int rhythmicUnit = barPosition.RhythmicUnit;
			float barProgress = barPosition.BarProgress;
			int laneIndex;
			if (num4 == double.PositiveInfinity)
			{
				laneIndex = int.MinValue;
			}
			else
			{
				double num14 = num4;
				laneIndex = ((num14 == num14) ? ((!(num14 < 2147483648.0)) ? int.MaxValue : ((num14 > -2147483648.0) ? ((int)num14) : int.MinValue)) : 0);
			}
			return new NoteInfoData(bar, rhythm, rhythmicUnit, barProgress, 24, laneIndex, (!isMirror) ? (pos + 0f) : num13, width, size3, (type != SsNoteType.Trace) ? noteOperateType : NoteOperateType.Trace, slideAlong: false, crit, (!isMirror) ? noteDirection : ((noteDirection != NoteDirection.Left) ? ((NoteDirection)(((noteDirection == NoteDirection.Right) ? 1 : 0) & 1)) : NoteDirection.Right));
		}

		private void BuildLongOrGuideNoteInfos(List<(int OrderIdx, SsNote Note)> sorted, bool isLong, SsTickConverter tickConv, bool isMirror, List<NoteInfoData> outList, Dictionary<(int t, int pos, int size), SsNote> guideStartKeyToNote, LineIndexAssigner assigner)
		{
			foreach (var item in sorted)
			{
				SsNote ssNote = item.Note.Node[0];
				List<SsNote> node = item.Note.Node;
				int count = node.Count;
				int t = ssNote.T;
				int t2 = node[count + -1].T;
				int num = assigner.Acquire(t);
				List<SsNote> node2 = item.Note.Node;
				int count2 = node2.Count;
				if (0 < node2.Count)
				{
					int num2 = 0;
					int num3 = 1;
					while (true)
					{
						SsNote ssNote2 = node2[num2];
						List<SsNote> node3 = item.Note.Node;
						NoteOperateType operateType = ((!isLong) ? ResolveGuideNodeOperateType(node3, num2, guideStartKeyToNote) : ResolveLongNodeOperateType(node3, num2));
						float num6;
						float num7;
						if (ssNote2.PosAuto)
						{
							if (num2 != 0 && num2 < count2 + -1)
							{
								int num4 = num2;
								int index;
								while (true)
								{
									if (num4 >= 2)
									{
										if (item.Note.Node[num4 + -1].PosAuto)
										{
											num4 += -1;
											continue;
										}
										index = num4 + -1;
										break;
									}
									index = 0;
									break;
								}
								int num5 = num3;
								while (num5 < count2 + -1 && item.Note.Node[num5].PosAuto)
								{
									num5++;
								}
								SsNote ssNote3 = item.Note.Node[index];
								SsNote ssNote4 = item.Note.Node[num5];
								int t3 = ssNote4.T;
								int t4 = ssNote3.T;
								float t5 = ((t3 - t4 <= 0) ? 0f : ((float)(ssNote2.T - t4) / (float)(t3 - t4)));
								SsEase easeL = ssNote3.EaseL;
								float noteLineTypeEasing = LiveCalculator.GetNoteLineTypeEasing(t5, (easeL != SsEase.EaseIn) ? ((NoteLineEaseType)(((easeL == SsEase.EaseOut) ? 1 : 0) & 1)) : NoteLineEaseType.EaseOut);
								SsEase easeR = ssNote3.EaseR;
								float noteLineTypeEasing2 = LiveCalculator.GetNoteLineTypeEasing(t5, (easeR != SsEase.EaseIn) ? ((NoteLineEaseType)(((easeR == SsEase.EaseOut) ? 1 : 0) & 1)) : NoteLineEaseType.EaseOut);
								float pos = ssNote3.Pos;
								float size = ssNote3.Size;
								float pos2 = ssNote4.Pos;
								num6 = pos + noteLineTypeEasing * (pos2 - pos);
								num7 = pos + size + noteLineTypeEasing2 * (pos2 + ssNote4.Size - (pos + size)) - num6;
							}
							else
							{
								SsNote ssNote5 = item.Note.Node[0];
								List<SsNote> node4 = item.Note.Node;
								num6 = ssNote5.Pos;
								num7 = node4[0].Size;
							}
						}
						else
						{
							num6 = ssNote2.Pos;
							num7 = ssNote2.Size;
						}
						float num8 = 24f - (num6 + 0f) - num7;
						SsTickConverter.BarPosition barPosition = tickConv.TickToBarPosition(ssNote2.T);
						double num9;
						double num10;
						if (!(((!isMirror) ? (num6 + 0f) : num8) >= 0f))
						{
							if ((((double)((!isMirror) ? (num6 + 0f) : num8) != Math.Truncate((!isMirror) ? (num6 + 0f) : num8)) ? ((double)((!isMirror) ? (num6 + 0f) : num8) - Math.Truncate((!isMirror) ? (num6 + 0f) : num8)) : (((double)((!isMirror) ? (num6 + 0f) : num8) == 0.0) ? ((double)((!isMirror) ? (num6 + 0f) : num8)) : ((!((double)((!isMirror) ? (num6 + 0f) : num8) < 0.0)) ? 0.0 : -0.0))) == -0.5)
							{
								num9 = Math.Truncate((!isMirror) ? (num6 + 0f) : num8) + -1.0;
								goto IL_09d9;
							}
							num10 = Math.Ceiling((double)((!isMirror) ? (num6 + 0f) : num8) + -0.5);
						}
						else
						{
							if ((((double)((!isMirror) ? (num6 + 0f) : num8) != Math.Truncate((!isMirror) ? (num6 + 0f) : num8)) ? ((double)((!isMirror) ? (num6 + 0f) : num8) - Math.Truncate((!isMirror) ? (num6 + 0f) : num8)) : (((double)((!isMirror) ? (num6 + 0f) : num8) == 0.0) ? ((double)((!isMirror) ? (num6 + 0f) : num8)) : ((!((double)((!isMirror) ? (num6 + 0f) : num8) < 0.0)) ? 0.0 : -0.0))) == 0.5)
							{
								num9 = Math.Truncate((!isMirror) ? (num6 + 0f) : num8) + 1.0;
								goto IL_09d9;
							}
							num10 = Math.Floor((double)((!isMirror) ? (num6 + 0f) : num8) + 0.5);
						}
						goto IL_0b21;
						IL_09d9:
						float num11 = 24f - (num6 + 0f) - num7;
						double num12 = Math.Truncate((!isMirror) ? (num6 + 0f) : num11);
						num10 = (((((num12 != num12) ? 0L : ((!(num12 < 9.223372036854776E+18)) ? long.MaxValue : ((num12 > -9.223372036854776E+18) ? ((long)num12) : long.MinValue))) & 1L) != 0L) ? num9 : Math.Truncate((!isMirror) ? (num6 + 0f) : num11));
						IL_0b21:
						double num14;
						double num15;
						if (!(num7 >= 0f))
						{
							double num13 = Math.Truncate(num7);
							if ((((double)num7 != num13) ? ((double)num7 - num13) : (((double)num7 == 0.0) ? ((double)num7) : ((!((double)num7 < 0.0)) ? 0.0 : -0.0))) == -0.5)
							{
								num14 = num13 + -1.0;
								goto IL_0cdd;
							}
							num15 = Math.Ceiling((double)num7 + -0.5);
						}
						else
						{
							double num16 = Math.Truncate(num7);
							if ((((double)num7 != num16) ? ((double)num7 - num16) : (((double)num7 == 0.0) ? ((double)num7) : ((!((double)num7 < 0.0)) ? 0.0 : -0.0))) == 0.5)
							{
								num14 = num16 + 1.0;
								goto IL_0cdd;
							}
							num15 = Math.Floor((double)num7 + 0.5);
						}
						IL_0dba:
						int val;
						if (num15 == double.PositiveInfinity)
						{
							val = int.MinValue;
						}
						else
						{
							double num17 = num15;
							val = ((num17 == num17) ? ((!(num17 < 2147483648.0)) ? int.MaxValue : ((num17 > -2147483648.0) ? ((int)num17) : int.MinValue)) : 0);
						}
						int width = Math.Max(1, val);
						SsNote ssNote6 = ((guideStartKeyToNote != null) ? ((num2 == 0) ? ((!isLong) ? ((!ssNote2.PosAuto) ? (guideStartKeyToNote.TryGetValue(MakeOverlapKey(ssNote2.T, ssNote2.Pos, ssNote2.Size), out var value) ? value : ssNote2) : ssNote2) : ssNote2) : ssNote2) : ssNote2);
						NoteDirection noteDirection;
						if (ssNote6.Type == SsNoteType.Flick)
						{
							SsFlickDir dir = ssNote6.Dir;
							noteDirection = ((dir == SsFlickDir.Left) ? NoteDirection.Left : ((NoteDirection)((((dir == SsFlickDir.Right) ? 1 : 0) & 1) << 1)));
						}
						else
						{
							noteDirection = NoteDirection.Normal;
						}
						float num18 = 24f - (num6 + 0f) - num7;
						bool posAuto = ssNote2.PosAuto;
						bool crit = ssNote2.Crit;
						SsEase easeL2 = ssNote2.EaseL;
						SsEase easeR2 = ssNote2.EaseR;
						int bar = barPosition.Bar;
						int rhythm = barPosition.Rhythm;
						int rhythmicUnit = barPosition.RhythmicUnit;
						float barProgress = barPosition.BarProgress;
						int laneIndex;
						if (num10 == double.PositiveInfinity)
						{
							laneIndex = int.MinValue;
						}
						else
						{
							double num19 = num10;
							laneIndex = ((num19 == num19) ? ((!(num19 < 2147483648.0)) ? int.MaxValue : ((num19 > -2147483648.0) ? ((int)num19) : int.MinValue)) : 0);
						}
						outList.Add(new NoteInfoData(bar, rhythm, rhythmicUnit, barProgress, 24, laneIndex, (!isMirror) ? (num6 + 0f) : num18, width, num7, operateType, posAuto, crit, (!isMirror) ? noteDirection : ((noteDirection != NoteDirection.Left) ? ((NoteDirection)(((noteDirection == NoteDirection.Right) ? 1 : 0) & 1)) : NoteDirection.Right), (easeL2 != SsEase.EaseIn) ? ((NoteLineEaseType)(((easeL2 == SsEase.EaseOut) ? 1 : 0) & 1)) : NoteLineEaseType.EaseOut, (easeR2 != SsEase.EaseIn) ? ((NoteLineEaseType)(((easeR2 == SsEase.EaseOut) ? 1 : 0) & 1)) : NoteLineEaseType.EaseOut, num));
						node2 = item.Note.Node;
						if (num2 + 1 < node2.Count)
						{
							num2++;
							num3++;
							continue;
						}
						break;
						IL_0cdd:
						double num20 = Math.Truncate(num7);
						double num21 = num20;
						num15 = (((((num21 != num21) ? 0L : ((!(num21 < 9.223372036854776E+18)) ? long.MaxValue : ((num21 > -9.223372036854776E+18) ? ((long)num21) : long.MinValue))) & 1L) != 0L) ? num14 : num20);
						goto IL_0dba;
					}
				}
				assigner.Register(num, t2);
			}
		}

		private static NoteOperateType ResolveLongNodeOperateType(List<SsNote> nodes, int i)
		{
			SsNote ssNote = nodes[i];
			if (i != 0)
			{
				if (nodes.Count + -1 == i)
				{
					if (ssNote.Visible)
					{
						SsNoteType type = ssNote.Type;
						if (type == SsNoteType.Flick)
						{
							return NoteOperateType.SlideEndFlick;
						}
						bool flag = type == SsNoteType.Trace;
						int num = 22;
						int num2 = 62;
						return (NoteOperateType)((!flag) ? num : num2);
					}
					return NoteOperateType.HiddenSlideEnd;
				}
				if (ssNote.PosAuto)
				{
					return NoteOperateType.SlideConnection;
				}
				if (ssNote.Visible)
				{
					bool flag2 = ssNote.Type == SsNoteType.Trace;
					int num = 21;
					int num2 = 63;
					return (NoteOperateType)((!flag2) ? num : num2);
				}
				return NoteOperateType.Hidden;
			}
			if (ssNote.Visible)
			{
				SsNoteType type2 = ssNote.Type;
				if (type2 == SsNoteType.Flick)
				{
					return NoteOperateType.SlideBeginFlick;
				}
				bool flag3 = type2 == SsNoteType.Trace;
				int num = 20;
				int num2 = 61;
				return (NoteOperateType)((!flag3) ? num : num2);
			}
			return NoteOperateType.HiddenSlideBegin;
		}

		private static NoteOperateType ResolveGuideNodeOperateType(List<SsNote> nodes, int i, Dictionary<(int t, int pos, int size), SsNote> guideStartKeyToNote)
		{
			SsNote ssNote = nodes[i];
			if (i != 0)
			{
				int num;
				int num2;
				if (nodes.Count + -1 == i)
				{
					if (!ssNote.Visible)
					{
						return NoteOperateType.GuideEnd;
					}
					bool flag = ssNote.Type == SsNoteType.Trace;
					num = 103;
					num2 = 105;
					return (NoteOperateType)((!flag) ? num : num2);
				}
				if (ssNote.PosAuto)
				{
					return NoteOperateType.SlideConnectionTrace;
				}
				bool flag2 = !ssNote.Visible;
				num = 63;
				num2 = 122;
				return (NoteOperateType)((!flag2) ? num : num2);
			}
			if (guideStartKeyToNote != null)
			{
				if (ssNote.PosAuto)
				{
					return NoteOperateType.GuideBegin;
				}
				if (!guideStartKeyToNote.TryGetValue(MakeOverlapKey(ssNote.T, ssNote.Pos, ssNote.Size), out var value))
				{
					return NoteOperateType.GuideBegin;
				}
				SsNoteType type = value.Type;
				if ((ulong)type >= 3uL)
				{
					return NoteOperateType.GuideBegin;
				}
				return ((ulong)type == 0uL) ? NoteOperateType.GuideBeginNormal : (((ulong)type != 1uL) ? NoteOperateType.GuideBeginTrace : NoteOperateType.GuideBeginFlick);
			}
			return NoteOperateType.GuideBegin;
		}

		private static (int t, int pos, int size) MakeOverlapKey(int t, float pos, float size)
		{
			double num4;
			if (!(pos >= 0f))
			{
				double num = Math.Truncate(pos);
				if ((((double)pos != num) ? ((double)pos - num) : (((double)pos == 0.0) ? ((double)pos) : ((!((double)pos < 0.0)) ? 0.0 : -0.0))) == -0.5)
				{
					double num2 = -1.0;
					double num3 = num;
					num4 = (((((num3 != num3) ? 0L : ((!(num3 < 9.223372036854776E+18)) ? long.MaxValue : ((num3 > -9.223372036854776E+18) ? ((long)num3) : long.MinValue))) & 1L) != 0L) ? (num + num2) : num);
				}
				else
				{
					num4 = Math.Ceiling((double)pos + -0.5);
				}
			}
			else
			{
				double num5 = Math.Truncate(pos);
				if ((((double)pos != num5) ? ((double)pos - num5) : (((double)pos == 0.0) ? ((double)pos) : ((!((double)pos < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num2 = 1.0;
					double num6 = num5;
					num4 = (((((num6 != num6) ? 0L : ((!(num6 < 9.223372036854776E+18)) ? long.MaxValue : ((num6 > -9.223372036854776E+18) ? ((long)num6) : long.MinValue))) & 1L) != 0L) ? (num5 + num2) : num5);
				}
				else
				{
					num4 = Math.Floor((double)pos + 0.5);
				}
			}
			double num10;
			if (!(size >= 0f))
			{
				double num7 = Math.Truncate(size);
				if ((((double)size != num7) ? ((double)size - num7) : (((double)size == 0.0) ? ((double)size) : ((!((double)size < 0.0)) ? 0.0 : -0.0))) == -0.5)
				{
					double num8 = -1.0;
					double num9 = num7;
					num10 = (((((num9 != num9) ? 0L : ((!(num9 < 9.223372036854776E+18)) ? long.MaxValue : ((num9 > -9.223372036854776E+18) ? ((long)num9) : long.MinValue))) & 1L) != 0L) ? (num7 + num8) : num7);
				}
				else
				{
					num10 = Math.Ceiling((double)size + -0.5);
				}
			}
			else
			{
				double num11 = Math.Truncate(size);
				if ((((double)size != num11) ? ((double)size - num11) : (((double)size == 0.0) ? ((double)size) : ((!((double)size < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num8 = 1.0;
					double num12 = num11;
					num10 = (((((num12 != num12) ? 0L : ((!(num12 < 9.223372036854776E+18)) ? long.MaxValue : ((num12 > -9.223372036854776E+18) ? ((long)num12) : long.MinValue))) & 1L) != 0L) ? (num11 + num8) : num11);
				}
				else
				{
					num10 = Math.Floor((double)size + 0.5);
				}
			}
			(int, int, int) result = default;
			int item;
			if (num4 == double.PositiveInfinity)
			{
				item = int.MinValue;
			}
			else
			{
				double num13 = num4;
				item = ((num13 == num13) ? ((!(num13 < 2147483648.0)) ? int.MaxValue : ((num13 > -2147483648.0) ? ((int)num13) : int.MinValue)) : 0);
			}
			int item2;
			if (num10 == double.PositiveInfinity)
			{
				item2 = int.MinValue;
			}
			else
			{
				double num14 = num10;
				item2 = ((num14 == num14) ? ((!(num14 < 2147483648.0)) ? int.MaxValue : ((num14 > -2147483648.0) ? ((int)num14) : int.MinValue)) : 0);
			}
			result = (t, item, item2);
			return result;
		}

		private IReadOnlyDictionary<float, Dictionary<int, List<INoteInfoData>>> BuildNoteInfoDictionary(List<NoteInfoData> noteInfoList)
		{
			Dictionary<float, Dictionary<int, List<INoteInfoData>>> dictionary = new Dictionary<float, Dictionary<int, List<INoteInfoData>>>();
			foreach (NoteInfoData noteInfo in noteInfoList)
			{
				int bar = noteInfo.Bar;
				float barProgress = noteInfo.BarProgress;
				Dictionary<int, List<INoteInfoData>> dictionary2 = ((!dictionary.TryGetValue(barProgress + (float)bar, out var value)) ? (dictionary[barProgress + (float)bar] = new Dictionary<int, List<INoteInfoData>>()) : value);
				List<INoteInfoData> list;
				if (dictionary2.TryGetValue(noteInfo.LaneIndex, out var value2))
				{
					list = value2;
				}
				else
				{
					list = new List<INoteInfoData>(3);
					dictionary2[noteInfo.LaneIndex] = list;
				}
				if (TryMergeSlideEndpoint(list, noteInfo))
				{
					continue;
				}
				NoteOperateType operateType = noteInfo.OperateType;
				if (operateType > NoteOperateType.HiddenSlideEnd)
				{
					if (operateType != NoteOperateType.GuideBegin && operateType != NoteOperateType.GuideEnd && (uint)(operateType + -121) >= 3u)
					{
						goto IL_024f;
					}
				}
				else if (operateType != NoteOperateType.None && operateType != NoteOperateType.HiddenSlideBegin && operateType != NoteOperateType.HiddenSlideEnd)
				{
					goto IL_024f;
				}
				IL_073b:
				list.Add(noteInfo);
				continue;
				IL_024f:
				int num2;
				if (0 < list.Count)
				{
					int num = 0;
					num2 = 0;
					while (true)
					{
						NoteOperateType operateType2 = list[num].OperateType;
						if (operateType2 > NoteOperateType.HiddenSlideEnd)
						{
							if (operateType2 != NoteOperateType.GuideBegin && operateType2 != NoteOperateType.GuideEnd && (uint)(operateType2 + -121) >= 3u)
							{
								num2++;
							}
						}
						else if (operateType2 != NoteOperateType.None && operateType2 != NoteOperateType.HiddenSlideBegin && operateType2 != NoteOperateType.HiddenSlideEnd)
						{
							num2++;
						}
						if (num + 1 < list.Count)
						{
							num++;
							continue;
						}
						break;
					}
				}
				else
				{
					num2 = 0;
				}
				if (num2 < 3)
				{
					goto IL_073b;
				}
				StringBuilder logBuilder = _logBuilder;
				object[] array = new object[5] { 3, null, null, null, null };
				object obj = noteInfo.Bar;
				if (obj != null && !(obj is object))
				{
					throw new ArrayTypeMismatchException();
				}
				if ((uint)array.Length >> 1 << 1 == 0)
				{
					throw new IndexOutOfRangeException();
				}
				array[1] = obj;
				array[2] = noteInfo.BarProgress;
				object obj2 = noteInfo.LaneIndex;
				if (obj2 != null && !(obj2 is object))
				{
					throw new ArrayTypeMismatchException();
				}
				if ((uint)array.Length >> 2 << 2 == 0)
				{
					throw new IndexOutOfRangeException();
				}
				array[3] = obj2;
				array[4] = noteInfo.OperateType;
				StringBuilder stringBuilder = logBuilder.AppendLine(string.Format("同タイミング同レーンに判定ノーツが {0} 個を超えています: bar={1} barProgress={2} lane={3} op={4}", array));
			}
			return dictionary;
		}

		private static bool TryMergeSlideEndpoint(List<INoteInfoData> list, NoteInfoData n)
		{
			if (IsMergeableSlideEndpoint(n.OperateType))
			{
				int count = ((IReadOnlyCollection<int>)(List<int>)n.LineIndexList).Count;
				if (count == 0)
				{
					return (byte)(count & 0xFF) != 0;
				}
				if (list.Count < 1)
				{
					return false;
				}
				int num = 0;
				while (true)
				{
					INoteInfoData noteInfoData = list[num];
					if (noteInfoData != null && noteInfoData is NoteInfoData)
					{
						NoteInfoData noteInfoData2 = noteInfoData as NoteInfoData;
						if (noteInfoData2.OperateType == n.OperateType && noteInfoData2.Width == n.Width && noteInfoData2.IsCritical == n.IsCritical && noteInfoData2.NoteDirection == n.NoteDirection && noteInfoData2.NoteLineEaseType == n.NoteLineEaseType && noteInfoData2.NoteLineEaseTypeR == n.NoteLineEaseTypeR)
						{
							IEnumerator<int> enumerator = ((IEnumerable<int>)(List<int>)n.LineIndexList).GetEnumerator();
							Exception ex;
							try
							{
								while (enumerator.MoveNext())
								{
									noteInfoData2.Update(lineIndex: enumerator.Current, operateType: noteInfoData2.OperateType, slideAlong: false, isCritical: false, noteLineEaseType: NoteLineEaseType.Linear, noteDirection: NoteDirection.Normal);
								}
								ex = null;
							}
							catch (Exception ex2)
							{
								ex = ex2;
							}
							enumerator?.Dispose();
							if (ex == null)
							{
								return true;
							}
							throw ex;
						}
					}
					if (num + 1 >= list.Count)
					{
						break;
					}
					num++;
				}
				return false;
			}
			return false;
		}

		private static bool IsMergeableSlideEndpoint(NoteOperateType op)
		{
			if (op > NoteOperateType.SlideEndFlick)
			{
				uint num;
				NoteOperateType noteOperateType;
				if ((uint)op > 80u)
				{
					if ((uint)(op + -82) < 24u)
					{
						num = 16515073u;
						noteOperateType = op + -82;
						return ((num >> (int)noteOperateType) & 1) != 0;
					}
				}
				else if ((uint)(op + -61) < 20u)
				{
					num = 524291u;
					noteOperateType = op + -61;
					return ((num >> (int)noteOperateType) & 1) != 0;
				}
			}
			else if ((op | (NoteOperateType)2) == NoteOperateType.SlideEnd || (uint)(op + -43) >= 4294967294u)
			{
				return true;
			}
			return false;
		}

		private IReadOnlyDictionary<float, List<INote>> CreateNoteDictionary(IReadOnlyDictionary<float, Dictionary<int, List<INoteInfoData>>> noteInfoDict)
		{
			Dictionary<float, List<INote>> dictionary = new Dictionary<float, List<INote>>(noteInfoDict.Count);
			float[] array = noteInfoDict.Keys.OrderBy((float x) => x).ToArray();
			if (array.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					INoteInfoData[] array2 = noteInfoDict[array[(nint)num]].Values.SelectMany((List<INoteInfoData> n) => (global::System.Collections.Generic.IEnumerable<global::FTLiveSimulator.INoteInfoData>)n).OrderBy((INoteInfoData n) =>
					{
						NoteOperateType operateType = n.OperateType;
						if (operateType > NoteOperateType.SlideBeginTrace)
						{
							if ((uint)operateType > 102u)
							{
								return operateType switch
								{
									NoteOperateType.GuideBeginTrace => 8, 
									NoteOperateType.Hidden => 9, 
									_ => 10, 
								};
							}
							if ((uint)(operateType + -80) <= 22u && (((1 << (int)(operateType + -80)) & 1) | (int)((((uint)(1 << (int)(operateType + -80)) >> 20) & 7) << 20)) != 0)
							{
								return 8;
							}
						}
						else if ((uint)operateType <= 61u && (((((ulong)(1L << (int)operateType) >> 20) & 1L) << 20) | ((((ulong)(1L << (int)operateType) >> 41) & 1L) << 41) | ((((ulong)(1L << (int)operateType) >> 61) & 1L) << 61)) != 0L)
						{
							return 8;
						}
						return 10;
					}).ToArray();
					int num2 = array2.Length;
					if (num2 >= 1)
					{
						long num3 = 0L;
						uint num4 = (uint)num2;
						while (true)
						{
							if ((uint)num3 >= num4)
							{
								throw new IndexOutOfRangeException();
							}
							MusicScoreNoteCreator noteCreator = _noteCreator;
							if (noteCreator == null)
							{
								throw new NullReferenceException();
							}
							MusicScoreNoteCreator.Result result = noteCreator.Create(array2[(nint)num3]);
							if (result.IsError)
							{
								StringBuilder stringBuilder = _logBuilder.AppendLine(result.ErrorLog);
							}
							else
							{
								INote note = result.Note;
								int bar = note.MusicScorePosition.Bar;
								float barProgress = note.MusicScorePosition.BarProgress;
								if (!dictionary.ContainsKey(barProgress + (float)bar))
								{
									dictionary[barProgress + (float)bar] = new List<INote>();
								}
								dictionary[barProgress + (float)bar].Add(note);
								if (note is ISlideNoteEnd { ComboNoteList: var comboNoteList } slideNoteEnd && comboNoteList.Count >= 1)
								{
									foreach (INote comboNote in slideNoteEnd.ComboNoteList)
									{
										IReadOnlyMusicScorePosition musicScorePosition = comboNote.MusicScorePosition;
										int bar2 = musicScorePosition.Bar;
										float barProgress2 = musicScorePosition.BarProgress;
										if (!dictionary.ContainsKey(barProgress2 + (float)bar2))
										{
											dictionary[barProgress2 + (float)bar2] = new List<INote>();
										}
										if (!dictionary[barProgress2 + (float)bar2].Contains(comboNote))
										{
											dictionary[barProgress2 + (float)bar2].Add(comboNote);
										}
									}
								}
							}
							int num5 = array2.Length;
							if (num3 + 1L >= num5)
							{
								break;
							}
							num3++;
							num4 = (uint)num5;
						}
					}
					if (num + 1L >= array.Length)
					{
						break;
					}
					num++;
				}
				return dictionary;
			}
			return dictionary;
		}

		private IReadOnlyList<BPMChangeEvent> BuildBpmEvents(List<SsBpm> bpms, SsTickConverter tickConv)
		{
			List<BPMChangeEvent> list = new List<BPMChangeEvent>(bpms.Count);
			foreach (SsBpm item in bpms.OrderBy((SsBpm x) => x.T))
			{
				SsTickConverter.BarPosition barPosition = tickConv.TickToBarPosition(item.T);
				list.Add(new BPMChangeEvent(new BpmInfoData(item.Bpm, barPosition.Bar, barPosition.Rhythm, barPosition.RhythmicUnit, barPosition.BarProgress), tickConv.TickToTimeMs(item.T)));
			}
			return list;
		}

		private IReadOnlyList<BarChangeEvent> BuildBarEvents(List<SsSig> sigs, SsTickConverter tickConv)
		{
			List<BarChangeEvent> list = new List<BarChangeEvent>(sigs.Count);
			foreach (SsSig item in sigs.OrderBy((SsSig x) => x.T))
			{
				SsTickConverter.BarPosition barPosition = tickConv.TickToBarPosition(item.T);
				list.Add(new BarChangeEvent(new BarChangeInfoData((float)item.Numerator * 4f / (float)item.Denominator, barPosition.Bar, barPosition.Rhythm, barPosition.RhythmicUnit, barPosition.BarProgress), tickConv.TickToTimeMs(item.T)));
			}
			return list;
		}

		private IReadOnlyList<IFever> BuildFeverList(List<int[]> fevers, SsTickConverter tickConv)
		{
			List<IFever> list = new List<IFever>(fevers.Count);
			List<int[]> list2 = new List<int[]>(fevers);
			list2.Sort((int[] a, int[] b) =>
			{
				if (a == null)
				{
					throw new NullReferenceException();
				}
				if (b.Length == 0)
				{
					throw new IndexOutOfRangeException();
				}
				if (a.Length == 0)
				{
					throw new IndexOutOfRangeException();
				}
				int value = b[0];
				return a[0].CompareTo(value);
			});
			List<int[]>.Enumerator enumerator = list2.GetEnumerator();
			int num = 0;
			try
			{
				while (enumerator.MoveNext())
				{
					int[] current = enumerator.Current;
					MusicScorePosition startPosition = MakePosition(current[0], tickConv);
					if ((uint)current.Length >> 1 << 1 == 0)
					{
						throw new IndexOutOfRangeException();
					}
					list.Add(new Fever(num, startPosition, MakePosition(current[1], tickConv)));
					num++;
				}
				return list;
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		private IReadOnlyList<SkillEvent> BuildSkillList(List<int> skills, SsTickConverter tickConv)
		{
			List<SkillEvent> list = new List<SkillEvent>(skills.Count);
			if (skills.Count >= 1)
			{
				int num = 0;
				while (true)
				{
					MusicScorePosition musicScorePosition = MakePosition(skills[num], tickConv);
					SkillEvent skillEvent = new SkillEvent(num, musicScorePosition);
					((MusicScorePosition)skillEvent.MusicScorePosition).TimeMs = musicScorePosition.TimeMs;
					list.Add(skillEvent);
					if (num + 1 >= skills.Count)
					{
						break;
					}
					num++;
				}
				return list;
			}
			return list;
		}

		private IReadOnlyList<CallChangeEvent> BuildCallList(List<SsCall> calls, SsTickConverter tickConv)
		{
			List<CallChangeEvent> list = new List<CallChangeEvent>(calls.Count);
			foreach (SsCall item in calls.OrderBy((SsCall x) => x.T))
			{
				MusicScorePosition musicScorePosition = MakePosition(item.T, tickConv);
				int num = item.Timing?.Length ?? 0;
				List<float> list2 = new List<float>(num);
				if (num >= 1)
				{
					long num2 = 0L;
					int num3 = 0;
					while (true)
					{
						if (item.Timing[(nint)num2] == 1)
						{
							list2.Add(((float)num3 + 1f) / (float)num);
						}
						if ((uint)num == num2 + 1L)
						{
							break;
						}
						num2++;
						num3++;
					}
				}
				CallChangeEvent callChangeEvent = new CallChangeEvent(musicScorePosition, list2.ToArray());
				((MusicScorePosition)callChangeEvent.MusicScorePosition).TimeMs = musicScorePosition.TimeMs;
				list.Add(callChangeEvent);
			}
			return list;
		}

		private static MusicScorePosition MakePosition(int tick, SsTickConverter tickConv)
		{
			SsTickConverter.BarPosition barPosition = tickConv.TickToBarPosition(tick);
			int timeMillSeconds = tickConv.TickToTimeMs(tick);
			MusicScorePosition musicScorePosition = new MusicScorePosition();
			musicScorePosition.Apply(barPosition.Bar, barPosition.Rhythm, barPosition.RhythmicUnit, barPosition.BarProgress, timeMillSeconds);
			return musicScorePosition;
		}
	}
}
