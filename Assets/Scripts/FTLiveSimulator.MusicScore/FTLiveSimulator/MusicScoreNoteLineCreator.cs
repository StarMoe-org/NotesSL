using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace FTLiveSimulator
{
	public class MusicScoreNoteLineCreator
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		internal struct _003C_003Ec__DisplayClass0_0
		{
			public Dictionary<int, NoteLine> dictionary;
		}

		public static IReadOnlyDictionary<int, INoteLine> CreateNoteLineDictionary(IReadOnlyDictionary<float, List<INote>> noteDictionary)
		{
			_003C_003Ec__DisplayClass0_0 obj = new _003C_003Ec__DisplayClass0_0
			{
				dictionary = new Dictionary<int, NoteLine>(100)
			};
			foreach (KeyValuePair<float, List<INote>> item in noteDictionary)
			{
				item.Deconstruct(out var _, out var value);
				int count = value.Count;
				if (count < 1)
				{
					continue;
				}
				int num = 0;
				while (true)
				{
					INote note = value[num];
					NoteOperateType noteOperateType = note.NoteOperateType;
					if (noteOperateType > NoteOperateType.SlideConnectionTrace)
					{
						if ((uint)noteOperateType > 82u)
						{
							if ((uint)(noteOperateType + -106) > 4294967289u)
							{
								goto IL_02ba;
							}
							if ((uint)(noteOperateType + -120) <= 2u)
							{
								goto IL_0284;
							}
						}
						else if ((noteOperateType | (NoteOperateType)2) == NoteOperateType.HiddenSlideEnd)
						{
							goto IL_02ba;
						}
					}
					else
					{
						if (noteOperateType > NoteOperateType.SlideEndFlick)
						{
							if ((uint)(noteOperateType + -63) <= 4294967293u)
							{
								if (noteOperateType != NoteOperateType.SlideConnectionTrace)
								{
									goto IL_0352;
								}
								goto IL_0284;
							}
						}
						else if (noteOperateType != NoteOperateType.SlideBegin)
						{
							if (noteOperateType == NoteOperateType.SlideConnection)
							{
								goto IL_0284;
							}
							if (noteOperateType != NoteOperateType.SlideEnd && (uint)(noteOperateType + -43) < 4294967294u)
							{
								goto IL_0352;
							}
						}
						goto IL_02ba;
					}
					IL_0352:
					if (num + 1 == count)
					{
						break;
					}
					num++;
					continue;
					IL_0284:
					_003CCreateNoteLineDictionary_003Eg__TryAddSlideNoteLine_007C0_2(note.LineIdList[0], note, ref obj);
					goto IL_0352;
					IL_02ba:
					foreach (int lineId in note.LineIdList)
					{
						_003CCreateNoteLineDictionary_003Eg__TryAddSlideNoteLine_007C0_2(lineId, note, ref obj);
					}
					goto IL_0352;
				}
			}
			_003C_003Ec__DisplayClass0_0 obj2 = obj;
			foreach (KeyValuePair<int, NoteLine> item2 in obj2.dictionary)
			{
				item2.Value.Setup();
			}
			_003C_003Ec__DisplayClass0_0 obj3 = obj;
			SetupSkipConnectNoteLanePosition(noteDictionary, obj3.dictionary);
			_003C_003Ec__DisplayClass0_0 obj4 = obj;
			return obj4.dictionary.ToDictionary(_003C_003Ec._003C_003E9._003CCreateNoteLineDictionary_003Eb__0_0, _003C_003Ec._003C_003E9._003CCreateNoteLineDictionary_003Eb__0_1);
		}

		private static void SetupSkipConnectNoteLanePosition(IReadOnlyDictionary<float, List<INote>> noteDictionary, IReadOnlyDictionary<int, NoteLine> longNoteLineDictionary)
		{
			foreach (KeyValuePair<float, List<INote>> item in noteDictionary)
			{
				item.Deconstruct(out var _, out var value);
				int count = value.Count;
				if (count < 1)
				{
					continue;
				}
				int num = 0;
				while (true)
				{
					INote note = value[num];
					NoteOperateType noteOperateType = note.NoteOperateType;
					if ((noteOperateType == NoteOperateType.SlideConnection || noteOperateType == NoteOperateType.SlideConnectionTrace) && note.SlideAlong)
					{
						ConnectionNote connectionNote = note as ConnectionNote;
						foreach (INoteLineConnectUnit lineConnectUnitSorted in longNoteLineDictionary[connectionNote.LineIdList[0]].LineConnectUnitSortedList)
						{
							if (lineConnectUnitSorted.StartNote.MusicScorePosition.TimeMs > connectionNote.MusicScorePosition.TimeMs || connectionNote.MusicScorePosition.TimeMs > lineConnectUnitSorted.EndNote.MusicScorePosition.TimeMs)
							{
								continue;
							}
							(float, float) lanePosition = MusicScoreUtility.GetLanePosition(connectionNote.MusicScorePosition, lineConnectUnitSorted.StartNote, lineConnectUnitSorted.EndNote);
							connectionNote.UpdateLane(lanePosition.Item1, lanePosition.Item2);
							break;
						}
					}
					if (num + 1 == count)
					{
						break;
					}
					num++;
				}
			}
		}

		[CompilerGenerated]
		private static void _003CCreateNoteLineDictionary_003Eg__TryAddSlideNoteLine_007C0_2(int lineId, INote note, ref _003C_003Ec__DisplayClass0_0 P_2)
		{
			if (!P_2.dictionary.ContainsKey(lineId))
			{
				P_2.dictionary.Add(lineId, new NoteLine(lineId));
			}
			P_2.dictionary[lineId].AddNote(note);
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class _003C_003Ec
		{
			public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

			internal int _003CCreateNoteLineDictionary_003Eb__0_0(KeyValuePair<int, NoteLine> _)
			{
				return _.Key;
			}

			internal INoteLine _003CCreateNoteLineDictionary_003Eb__0_1(KeyValuePair<int, NoteLine> _)
			{
				return _.Value;
			}
		}
	}
}
