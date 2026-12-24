using System;
using System.Collections.Generic;
using UnityEngine;

namespace FTLiveSimulator
{
	[Serializable]
	public abstract class NoteBase : INote, IEquatable<INote>
	{
		[SerializeField]
		protected int _id;

		[SerializeField]
		protected MusicScorePosition _musicScorePosition;

		[SerializeField]
		internal int _laneStartIndex;

		[SerializeField]
		internal int _laneEndIndex;

		[SerializeField]
		protected float _laneStartFloat;

		[SerializeField]
		protected float _laneEndFloat;

		[SerializeField]
		protected float _width;

		[SerializeField]
		protected NoteOperateType _noteOperateType;

		[SerializeField]
		protected bool _slideAlong;

		[SerializeField]
		protected bool _isCritical;

		[SerializeField]
		protected NoteDirection _direction;

		protected IReadOnlyList<int> _lineIds;

		[SerializeField]
		protected NoteLineEaseType _lineEaseType;

		[SerializeField]
		protected NoteLineEaseType _lineEaseTypeR;

		[SerializeField]
		protected int _pairNoteId = -1;

		public int Id => _id;

		public virtual IReadOnlyMusicScorePosition MusicScorePosition => _musicScorePosition;

		public int MusicScoreLaneCount { get; }

		public virtual int LaneStartIndex => _laneStartIndex;

		public virtual int LaneEndIndex => _laneEndIndex;

		public virtual float LaneStartFloat => _laneStartFloat;

		public virtual float LaneEndFloat => _laneEndFloat;

		public virtual float Width => _width;

		public virtual NoteOperateType NoteOperateType => _noteOperateType;

		public virtual bool SlideAlong => _slideAlong;

		public virtual bool IsCritical => _isCritical;

		public IFever Fever { get; set; }

		public virtual NoteDirection Direction => _direction;

		public IReadOnlyList<int> LineIdList => _lineIds;

		public virtual NoteLineEaseType LineEaseType => _lineEaseType;

		public virtual NoteLineEaseType LineEaseTypeR => _lineEaseTypeR;

		public int PairNoteId
		{
			get
			{
				return _pairNoteId;
			}
			protected set
			{
				_pairNoteId = value;
			}
		}

		public bool ContainsPairNote => (uint)_pairNoteId >> 31 == 0;

		public JudgementAreaOffsetType JudgementAreaOffsetType { get; }

		protected NoteBase(int id, IReadOnlyMusicScorePosition pos, int musicScoreLaneCount, int laneStart, int laneEnd, float laneStartFloat, float laneEndFloat, float width, NoteOperateType noteOperateType, bool slideAlong, bool isCritical, NoteDirection direction, IReadOnlyList<int> lineIdList, NoteLineEaseType lineEaseType, NoteLineEaseType lineEaseTypeR, JudgementAreaOffsetType offsetType)
		{
			_id = id;
			_musicScorePosition = new MusicScorePosition();
			if (pos != null)
			{
				_musicScorePosition.Copy(pos);
			}
			_lineIds = lineIdList;
			_laneStartIndex = laneStart;
			_laneEndIndex = laneEnd;
			_noteOperateType = noteOperateType;
			MusicScoreLaneCount = musicScoreLaneCount;
			_laneStartFloat = laneStartFloat;
			_laneEndFloat = laneEndFloat;
			_width = width;
			_slideAlong = slideAlong;
			_isCritical = isCritical;
			_direction = direction;
			_lineEaseType = lineEaseType;
			_lineEaseTypeR = lineEaseTypeR;
			JudgementAreaOffsetType = offsetType;
		}

		public NoteBase(int id, IReadOnlyMusicScorePosition pos, INoteInfoData noteInfoData, IReadOnlyList<int> lineIdList, JudgementAreaOffsetType offsetType)
			: this(id, pos, noteInfoData.MusicScoreLaneCount, noteInfoData.LaneIndex, noteInfoData.LaneIndex + noteInfoData.Width + -1, noteInfoData.LaneIndexFloat, noteInfoData.LaneIndexFloat + noteInfoData.WidthFloat + -1f, noteInfoData.WidthFloat, noteInfoData.OperateType, noteInfoData.SlideAlong, noteInfoData.IsCritical, noteInfoData.NoteDirection, lineIdList, noteInfoData.NoteLineEaseType, noteInfoData.NoteLineEaseTypeR, offsetType)
		{
		}

		public void SetPairNoteId(int pairNoteId)
		{
			_pairNoteId = pairNoteId;
		}

		public override bool Equals(object obj)
		{
			if (obj != null)
			{
				if (this != obj)
				{
					if (obj.GetType() != GetType())
					{
						return false;
					}
					if (!(obj is NoteBase))
					{
						throw new InvalidCastException();
					}
					return Equals(obj as NoteBase);
				}
				return true;
			}
			return false;
		}

		public override int GetHashCode()
		{
			int id = _id;
			HashCode hashCode = default;
			hashCode.Add(id);
			hashCode.Add(_musicScorePosition);
			hashCode.Add(_laneStartIndex);
			hashCode.Add(_laneEndIndex);
			hashCode.Add(_laneStartFloat);
			hashCode.Add(_laneEndFloat);
			hashCode.Add(_width);
			hashCode.Add((int)_noteOperateType);
			hashCode.Add(_slideAlong);
			hashCode.Add(_isCritical);
			hashCode.Add((int)_direction);
			hashCode.Add(_lineIds);
			hashCode.Add((int)_lineEaseType);
			hashCode.Add((int)_lineEaseTypeR);
			hashCode.Add(_pairNoteId);
			hashCode.Add(MusicScoreLaneCount);
			hashCode.Add(Fever);
			return hashCode.ToHashCode();
		}
	}
}
