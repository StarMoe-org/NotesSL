using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;

namespace FTLiveSimulator
{
	[Serializable]
	public class NoteSimulateJudgementResult : INoteSimulateJudgementResult, IEquatable<NoteSimulateJudgementResult>
	{
		[SerializeField]
		private NoteJudgementType _judgementType;

		[SerializeField]
		private NoteSimulateJudgement _originJudgement;

		[SerializeField]
		private NoteSimulateJudgement _convertedJudgement;

		[SerializeField]
		private NoteSimulateJudgementTiming _timing;

		[SerializeField]
		private bool _directionMissMatch;

		[SerializeField]
		private int _judgementTimeMs;

		private int _judgementDiffMs;

		private int _convertedJudgementDiffMs;

		private bool _isEasyFlickJudgement;

		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(NoteSimulateJudgementResult);
			}
		}

		public INote Note { get; }

		public NoteJudgementType JudgementType => _judgementType;

		public NoteSimulateJudgement OriginJudgement => _originJudgement;

		public NoteSimulateJudgement Judgement => _convertedJudgement;

		public NoteSimulateJudgementTiming Timing => _timing;

		public int JudgementTimeMs => _judgementTimeMs;

		public bool DirectionMissMatch => _directionMissMatch;

		public bool IsEasyFlickJudgement => _isEasyFlickJudgement;

		public int JudgementDiffTimeMs => _convertedJudgementDiffMs;

		public int OriginJudgementDiffTimeMs => _judgementDiffMs;

		public void SetOriginJudgement(NoteSimulateJudgement judgement)
		{
			_originJudgement = judgement;
			_convertedJudgement = judgement;
		}

		public void SetEasyFlickJudgement(bool value)
		{
			_isEasyFlickJudgement = value;
		}

		public void ConvertJudgement(NoteSimulateJudgement judgement)
		{
			_convertedJudgement = judgement;
		}

		public void SetConvertedJudgementDiffMs(int diffMs)
		{
			_convertedJudgementDiffMs = diffMs;
		}

		public NoteSimulateJudgementResult(INote note, NoteJudgementType judgementType, NoteSimulateJudgement judgement, int judgementTimeMs, NoteSimulateJudgementTiming timing, int judgementDiffMs = int.MaxValue)
		{
			Note = note;
			_judgementType = judgementType;
			_originJudgement = judgement;
			_convertedJudgement = judgement;
			_timing = timing;
			_judgementTimeMs = judgementTimeMs;
			_judgementDiffMs = judgementDiffMs;
			_convertedJudgementDiffMs = judgementDiffMs;
			_directionMissMatch = false;
		}

		public void SetInfo(NoteJudgementType judgementType, NoteSimulateJudgement judgement, int judgementTimeMs, NoteSimulateJudgementTiming timing, int judgementDiffMs = int.MaxValue)
		{
			_judgementType = judgementType;
			_originJudgement = judgement;
			_convertedJudgement = judgement;
			_timing = timing;
			_judgementTimeMs = judgementTimeMs;
			_judgementDiffMs = judgementDiffMs;
			_convertedJudgementDiffMs = judgementDiffMs;
			_directionMissMatch = false;
			_isEasyFlickJudgement = false;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = stringBuilder.Append("NoteSimulateJudgementResult");
			StringBuilder stringBuilder3 = stringBuilder.Append(" { ");
			if (PrintMembers(stringBuilder))
			{
				StringBuilder stringBuilder4 = stringBuilder.Append(' ');
			}
			StringBuilder stringBuilder5 = stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			StringBuilder stringBuilder = builder.Append("Note = ");
			StringBuilder stringBuilder2 = builder.Append(Note);
			StringBuilder stringBuilder3 = builder.Append(", JudgementType = ");
			StringBuilder stringBuilder4 = builder.Append(_judgementType.ToString());
			StringBuilder stringBuilder5 = builder.Append(", OriginJudgement = ");
			StringBuilder stringBuilder6 = builder.Append(_originJudgement.ToString());
			StringBuilder stringBuilder7 = builder.Append(", Judgement = ");
			StringBuilder stringBuilder8 = builder.Append(_convertedJudgement.ToString());
			StringBuilder stringBuilder9 = builder.Append(", Timing = ");
			StringBuilder stringBuilder10 = builder.Append(_timing.ToString());
			StringBuilder stringBuilder11 = builder.Append(", JudgementTimeMs = ");
			StringBuilder stringBuilder12 = builder.Append(((int)_judgementTimeMs).ToString());
			StringBuilder stringBuilder13 = builder.Append(", DirectionMissMatch = ");
			StringBuilder stringBuilder14 = builder.Append(((bool)_directionMissMatch).ToString());
			StringBuilder stringBuilder15 = builder.Append(", IsEasyFlickJudgement = ");
			StringBuilder stringBuilder16 = builder.Append(((bool)_isEasyFlickJudgement).ToString());
			StringBuilder stringBuilder17 = builder.Append(", JudgementDiffTimeMs = ");
			StringBuilder stringBuilder18 = builder.Append(((int)_convertedJudgementDiffMs).ToString());
			StringBuilder stringBuilder19 = builder.Append(", OriginJudgementDiffTimeMs = ");
			StringBuilder stringBuilder20 = builder.Append(((int)_judgementDiffMs).ToString());
			return true;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			int hashCode = EqualityComparer<Type>.Default.GetHashCode(EqualityContract);
			int hashCode2 = EqualityComparer<NoteJudgementType>.Default.GetHashCode(_judgementType);
			int hashCode3 = EqualityComparer<NoteSimulateJudgement>.Default.GetHashCode(_originJudgement);
			int hashCode4 = EqualityComparer<NoteSimulateJudgement>.Default.GetHashCode(_convertedJudgement);
			int hashCode5 = EqualityComparer<NoteSimulateJudgementTiming>.Default.GetHashCode(_timing);
			int hashCode6 = EqualityComparer<bool>.Default.GetHashCode(_directionMissMatch);
			int hashCode7 = EqualityComparer<int>.Default.GetHashCode(_judgementTimeMs);
			int hashCode8 = EqualityComparer<int>.Default.GetHashCode(_judgementDiffMs);
			int hashCode9 = EqualityComparer<int>.Default.GetHashCode(_convertedJudgementDiffMs);
			int hashCode10 = EqualityComparer<bool>.Default.GetHashCode(_isEasyFlickJudgement);
			return EqualityComparer<INote>.Default.GetHashCode(Note) + (hashCode10 + (hashCode9 + (hashCode8 + (hashCode7 + (hashCode6 + (hashCode5 + (hashCode4 + (hashCode3 + (hashCode2 + hashCode * -1521134295) * -1521134295) * -1521134295) * -1521134295) * -1521134295) * -1521134295) * -1521134295) * -1521134295) * -1521134295) * -1521134295;
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals((obj == null) ? null : (obj as NoteSimulateJudgementResult));
		}

		[CompilerGenerated]
		public virtual bool Equals(NoteSimulateJudgementResult? other)
		{
			if (this != other)
			{
				if (other != null && EqualityContract == other.EqualityContract && EqualityComparer<NoteJudgementType>.Default.Equals(x: _judgementType, y: other._judgementType) && EqualityComparer<NoteSimulateJudgement>.Default.Equals(x: _originJudgement, y: other._originJudgement) && EqualityComparer<NoteSimulateJudgement>.Default.Equals(x: _convertedJudgement, y: other._convertedJudgement) && EqualityComparer<NoteSimulateJudgementTiming>.Default.Equals(x: _timing, y: other._timing) && EqualityComparer<bool>.Default.Equals(x: _directionMissMatch, y: other._directionMissMatch) && EqualityComparer<int>.Default.Equals(x: _judgementTimeMs, y: other._judgementTimeMs) && EqualityComparer<int>.Default.Equals(x: _judgementDiffMs, y: other._judgementDiffMs) && EqualityComparer<int>.Default.Equals(x: _convertedJudgementDiffMs, y: other._convertedJudgementDiffMs) && EqualityComparer<bool>.Default.Equals(x: _isEasyFlickJudgement, y: other._isEasyFlickJudgement))
				{
					return EqualityComparer<INote>.Default.Equals(y: other.Note, x: Note);
				}
				return false;
			}
			return true;
		}
	}
}
