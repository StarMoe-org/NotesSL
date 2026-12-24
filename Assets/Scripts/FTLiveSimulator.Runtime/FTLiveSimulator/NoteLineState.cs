using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace FTLiveSimulator
{
	[Serializable]
	public class NoteLineState : INoteLineState
	{
		[SerializeField]
		private INoteLine _line;

		[SerializeField]
		private NoteLineSimulateState _state;

		[SerializeField]
		private bool _enabled;

		[SerializeField]
		private bool _missed;

		[SerializeReference]
		private INoteSimulateResult[] _noteSimulateResults;

		private bool _isEdit;

		private List<INoteLineConnectUnit> _connectUnits;

		private List<INote> _noteList = new List<INote>(2);

		public int LineId => _line.LineId;

		public INoteLine Line => _line;

		public NoteLineSimulateState State
		{
			get
			{
				return _state;
			}
			set
			{
				_state = value;
			}
		}

		public bool Enabled
		{
			get
			{
				return _enabled;
			}
			set
			{
				_enabled = value;
			}
		}

		public bool Missed
		{
			get
			{
				return _missed;
			}
			set
			{
				_missed = value;
			}
		}

		public IReadOnlyDictionary<int, INoteSimulateResult> NoteResultDictionary { get; }

		public IReadOnlyList<INote> NoteSortedList
		{
			get
			{
				if (_isEdit)
				{
					return _noteList;
				}
				return _line.NoteSortedList;
			}
		}

		public IReadOnlyList<INoteLineConnectUnit> LineConnectUnitSortedList
		{
			get
			{
				if (_isEdit)
				{
					return _connectUnits;
				}
				return _line.LineConnectUnitSortedList;
			}
		}

		public bool IsPressed(int currentTimeMs)
		{
			if (_enabled)
			{
				return _line.StartPosition.TimeMs < currentTimeMs;
			}
			return false;
		}

		public NoteLineState(INoteLine line, IReadOnlyDictionary<int, INoteSimulateResult> dictionary)
		{
			_line = line;
			NoteResultDictionary = dictionary;
			_noteSimulateResults = dictionary.Values.ToArray();
			_connectUnits = new List<INoteLineConnectUnit>(line.LineConnectUnitSortedList.Count);
			_noteList = line.NoteSortedList.ToList();
		}
	}
}
