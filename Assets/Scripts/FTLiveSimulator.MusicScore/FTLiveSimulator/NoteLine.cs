using System;
using System.Collections.Generic;
using System.Linq;

namespace FTLiveSimulator
{
	public class NoteLine : INoteLine
	{
		private List<INote> _noteList = new List<INote>(2);

		private List<INote> _viewList = new List<INote>(2);

		public int LineId { get; }

		public NoteLineType LineType { get; private set; }

		public int LaneStart { get; private set; }

		public int LaneEnd { get; private set; }

		public ILineBeginNote StartNote { get; private set; }

		public ILineEndNote EndNote { get; private set; }

		public IReadOnlyMusicScorePosition StartPosition { get; private set; }

		public IReadOnlyMusicScorePosition EndPosition { get; private set; }

		public IReadOnlyList<INote> NoteSortedList => _noteList;

		public IReadOnlyList<INote> ViewNoteSortedList => _viewList;

		public IReadOnlyList<INoteLineConnectUnit> LineConnectUnitSortedList { get; private set; }

		public NoteLine(int lineId, NoteLineType lineType = NoteLineType.None)
		{
			LineId = lineId;
			LineType = lineType;
		}

		public void AddNote(INote note)
		{
			if ((uint)note.NoteOperateType >> 1 << 1 != 120 && !_viewList.Contains(note))
			{
				_viewList.Add(note);
			}
			if (!_noteList.Contains(note))
			{
				_noteList.Add(note);
			}
			int num = LaneStart;
			if (num != 0)
			{
				if (num > note.LaneStartIndex)
				{
					LaneStart = note.LaneStartIndex;
				}
			}
			else
			{
				LaneStart = note.LaneStartIndex;
			}
			int num2 = LaneEnd;
			if (num2 != 0)
			{
				if (num2 < note.LaneEndIndex)
				{
					LaneEnd = note.LaneEndIndex;
				}
			}
			else
			{
				LaneEnd = note.LaneEndIndex;
			}
			if (StartPosition != null)
			{
				if (note.MusicScorePosition.TimeMs < StartPosition.TimeMs)
				{
					StartPosition = note.MusicScorePosition;
				}
			}
			else
			{
				StartPosition = note.MusicScorePosition;
			}
			IReadOnlyMusicScorePosition readOnlyMusicScorePosition = EndPosition;
			if (readOnlyMusicScorePosition != null)
			{
				if (readOnlyMusicScorePosition.TimeMs < note.MusicScorePosition.TimeMs)
				{
					EndPosition = note.MusicScorePosition;
				}
			}
			else
			{
				EndPosition = note.MusicScorePosition;
			}
		}

		public void Setup()
		{
			_viewList = _viewList.OrderBy((INote n) =>
			{
				int bar = n.MusicScorePosition.Bar;
				return n.MusicScorePosition.BarProgress + (float)bar;
			}).ToList();
			_noteList = _noteList.OrderBy((INote n) =>
			{
				int bar = n.MusicScorePosition.Bar;
				return n.MusicScorePosition.BarProgress + (float)bar;
			}).ToList();
			List<INote> list = _viewList.Where((INote n) => !n.SlideAlong).ToList();
			int count = list.Count;
			List<INoteLineConnectUnit> list2 = new List<INoteLineConnectUnit>(count + -1);
			if (count + -1 >= 1)
			{
				int num = 1;
				while (true)
				{
					list2.Add(new NoteLineConnectUnit(list[num + -1], list[num]));
					if (count == num + 1)
					{
						break;
					}
					num++;
				}
			}
			LineConnectUnitSortedList = list2;
			INote note = _viewList.FirstOrDefault((INote n) =>
			{
				NoteOperateType noteOperateType = n.NoteOperateType;
				if (noteOperateType > NoteOperateType.SlideEndTrace)
				{
					if ((uint)(noteOperateType + -82) < 24u)
					{
						return ((10485761u >> (int)(noteOperateType + -82)) & 1) != 0;
					}
				}
				else if ((uint)noteOperateType < 63u)
				{
					return ((4611690416478093312uL >> (int)noteOperateType) & 1L) != 0L;
				}
				return false;
			});
			EndNote = note as ILineEndNote;
			INote note2 = _viewList.FirstOrDefault((INote n) =>
			{
				NoteOperateType noteOperateType = n.NoteOperateType;
				return (((noteOperateType <= NoteOperateType.SlideBeginFlick) ? (((noteOperateType == NoteOperateType.SlideBegin || noteOperateType == NoteOperateType.SlideBeginFlick) ? 1 : 0) & 1) : ((int)(((uint)(noteOperateType + -61) <= 43u) ? ((12644384243713uL >> (int)(noteOperateType + -61)) & 1L) : 0))) & 0xFF) != 0;
			});
			StartNote = note2 as ILineBeginNote;
			if (note != null || note2 != null)
			{
				IReadOnlyMusicScorePosition musicScorePosition;
				object arg;
				if (note2 != null)
				{
					if (note != null)
					{
						LineType = ConvertNoteOperateTypeToNoteLineType(StartNote.NoteOperateType);
						return;
					}
					musicScorePosition = note2.MusicScorePosition;
					arg = note2.NoteOperateType;
				}
				else
				{
					musicScorePosition = note.MusicScorePosition;
					arg = note.NoteOperateType;
				}
				throw new Exception($"{musicScorePosition} のノーツが関係するライン系ノーツで問題が起きています operateType:{arg}");
			}
			throw new Exception("意味わからん問題");
		}

		private static NoteLineType ConvertNoteOperateTypeToNoteLineType(NoteOperateType noteOperateType)
		{
			if (noteOperateType > NoteOperateType.SlideBeginTrace)
			{
				if ((uint)noteOperateType <= 80u)
				{
					return (noteOperateType != NoteOperateType.SlideConnectionTrace) ? ((NoteLineType)(((noteOperateType == NoteOperateType.HiddenSlideBegin) ? 1 : 0) & 1)) : NoteLineType.Guide;
				}
				if (noteOperateType == NoteOperateType.HiddenSlideEnd)
				{
					return NoteLineType.Long;
				}
				if ((uint)(noteOperateType + -100) < 6u)
				{
					return NoteLineType.Guide;
				}
			}
			else
			{
				if (noteOperateType > NoteOperateType.SlideBeginFlick)
				{
					return (NoteLineType)(((noteOperateType == NoteOperateType.SlideEndFlick || noteOperateType == NoteOperateType.SlideBeginTrace) ? 1 : 0) & 1);
				}
				if ((uint)noteOperateType <= 41u && (((((ulong)(1L << (int)noteOperateType) >> 20) & 7L) << 20) | ((((ulong)(1L << (int)noteOperateType) >> 41) & 1L) << 41)) != 0L)
				{
					return NoteLineType.Long;
				}
			}
			return NoteLineType.None;
		}
	}
}
