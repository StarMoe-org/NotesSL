using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace App.Live
{
	public record LiveJudgementViewSettings : IReadOnlyLiveJudgementViewSettings
	{
		public bool IsFastSlowDisplay { get; }

		public bool IsPerfectFastSlowDisplay { get; }

		public bool IsJudgeOffsetMsDisplay { get; }

		public JudgeResultPositionType JudgeResultPositionType { get; }

		public JudgeDisplayPositionPattern JudgeDisplayPositionPattern { get; }

		public int NoteOverlapLaneBuffer { get; }

		public bool IsAlwaysShowFastSlow { get; }

		public LiveJudgementViewSettings(bool IsFastSlowDisplay, bool IsPerfectFastSlowDisplay, bool IsJudgeOffsetMsDisplay, JudgeResultPositionType JudgeResultPositionType, JudgeDisplayPositionPattern JudgeDisplayPositionPattern, int NoteOverlapLaneBuffer, bool IsAlwaysShowFastSlow = false)
		{
			this.IsPerfectFastSlowDisplay = IsPerfectFastSlowDisplay;
			this.IsFastSlowDisplay = IsFastSlowDisplay;
			this.IsJudgeOffsetMsDisplay = IsJudgeOffsetMsDisplay;
			this.JudgeResultPositionType = JudgeResultPositionType;
			this.JudgeDisplayPositionPattern = JudgeDisplayPositionPattern;
			this.NoteOverlapLaneBuffer = NoteOverlapLaneBuffer;
			this.IsAlwaysShowFastSlow = IsAlwaysShowFastSlow;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = stringBuilder.Append("LiveJudgementViewSettings");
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
			StringBuilder stringBuilder = builder.Append("IsFastSlowDisplay = ");
			StringBuilder stringBuilder2 = builder.Append(IsFastSlowDisplay.ToString());
			StringBuilder stringBuilder3 = builder.Append(", IsPerfectFastSlowDisplay = ");
			StringBuilder stringBuilder4 = builder.Append(IsPerfectFastSlowDisplay.ToString());
			StringBuilder stringBuilder5 = builder.Append(", IsJudgeOffsetMsDisplay = ");
			StringBuilder stringBuilder6 = builder.Append(IsJudgeOffsetMsDisplay.ToString());
			StringBuilder stringBuilder7 = builder.Append(", JudgeResultPositionType = ");
			StringBuilder stringBuilder8 = builder.Append(JudgeResultPositionType.ToString());
			StringBuilder stringBuilder9 = builder.Append(", JudgeDisplayPositionPattern = ");
			StringBuilder stringBuilder10 = builder.Append(JudgeDisplayPositionPattern.ToString());
			StringBuilder stringBuilder11 = builder.Append(", NoteOverlapLaneBuffer = ");
			StringBuilder stringBuilder12 = builder.Append(NoteOverlapLaneBuffer.ToString());
			StringBuilder stringBuilder13 = builder.Append(", IsAlwaysShowFastSlow = ");
			StringBuilder stringBuilder14 = builder.Append(IsAlwaysShowFastSlow.ToString());
			return true;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			int hashCode = EqualityComparer<Type>.Default.GetHashCode(EqualityContract);
			int hashCode2 = EqualityComparer<bool>.Default.GetHashCode(IsFastSlowDisplay);
			int hashCode3 = EqualityComparer<bool>.Default.GetHashCode(IsPerfectFastSlowDisplay);
			int hashCode4 = EqualityComparer<bool>.Default.GetHashCode(IsJudgeOffsetMsDisplay);
			int hashCode5 = EqualityComparer<JudgeResultPositionType>.Default.GetHashCode(JudgeResultPositionType);
			int hashCode6 = EqualityComparer<JudgeDisplayPositionPattern>.Default.GetHashCode(JudgeDisplayPositionPattern);
			int hashCode7 = EqualityComparer<int>.Default.GetHashCode(NoteOverlapLaneBuffer);
			return EqualityComparer<bool>.Default.GetHashCode(IsAlwaysShowFastSlow) + (hashCode7 + (hashCode6 + (hashCode5 + (hashCode4 + (hashCode3 + (hashCode2 + hashCode * -1521134295) * -1521134295) * -1521134295) * -1521134295) * -1521134295) * -1521134295) * -1521134295;
		}

		[CompilerGenerated]
		public virtual bool Equals(LiveJudgementViewSettings? other)
		{
			if ((object)this != other)
			{
				if (other is not null && EqualityContract == other.EqualityContract && EqualityComparer<bool>.Default.Equals(y: other.IsFastSlowDisplay, x: IsFastSlowDisplay) && EqualityComparer<bool>.Default.Equals(y: other.IsPerfectFastSlowDisplay, x: IsPerfectFastSlowDisplay) && EqualityComparer<bool>.Default.Equals(y: other.IsJudgeOffsetMsDisplay, x: IsJudgeOffsetMsDisplay) && EqualityComparer<JudgeResultPositionType>.Default.Equals(y: other.JudgeResultPositionType, x: JudgeResultPositionType) && EqualityComparer<JudgeDisplayPositionPattern>.Default.Equals(y: other.JudgeDisplayPositionPattern, x: JudgeDisplayPositionPattern) && EqualityComparer<int>.Default.Equals(y: other.NoteOverlapLaneBuffer, x: NoteOverlapLaneBuffer))
				{
					return EqualityComparer<bool>.Default.Equals(y: other.IsAlwaysShowFastSlow, x: IsAlwaysShowFastSlow);
				}
				return false;
			}
			return true;
		}
	}
}
