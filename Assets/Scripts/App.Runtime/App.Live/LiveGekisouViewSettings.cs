using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace App.Live
{
	public record LiveGekisouViewSettings : IReadOnlyLiveGekisouViewSettings
	{
		public bool IsGekisouDisplayPositionChanged { get; }

		public bool IsGekisouSmallDisplay { get; }

		public float GekisouLaneViewScale => _GekisouLaneViewScale;

		public GekisouEffectMode GekisouEffectMode { get; }

		private float _GekisouLaneViewScale;

		public LiveGekisouViewSettings(bool IsGekisouDisplayPositionChanged, bool IsGekisouSmallDisplay, GekisouEffectMode GekisouEffectMode)
		{
			this.IsGekisouDisplayPositionChanged = IsGekisouDisplayPositionChanged;
			this.IsGekisouSmallDisplay = IsGekisouSmallDisplay;
			this.GekisouEffectMode = GekisouEffectMode;
			_GekisouLaneViewScale = ((!IsGekisouSmallDisplay) ? 1f : 0.8f);
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = stringBuilder.Append("LiveGekisouViewSettings");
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
			StringBuilder stringBuilder = builder.Append("IsGekisouDisplayPositionChanged = ");
			StringBuilder stringBuilder2 = builder.Append(IsGekisouDisplayPositionChanged.ToString());
			StringBuilder stringBuilder3 = builder.Append(", IsGekisouSmallDisplay = ");
			StringBuilder stringBuilder4 = builder.Append(IsGekisouSmallDisplay.ToString());
			StringBuilder stringBuilder5 = builder.Append(", GekisouLaneViewScale = ");
			StringBuilder stringBuilder6 = builder.Append(((float)_GekisouLaneViewScale).ToString());
			StringBuilder stringBuilder7 = builder.Append(", GekisouEffectMode = ");
			StringBuilder stringBuilder8 = builder.Append(GekisouEffectMode.ToString());
			return true;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			int hashCode = EqualityComparer<Type>.Default.GetHashCode(EqualityContract);
			int hashCode2 = EqualityComparer<bool>.Default.GetHashCode(IsGekisouDisplayPositionChanged);
			int hashCode3 = EqualityComparer<bool>.Default.GetHashCode(IsGekisouSmallDisplay);
			int hashCode4 = EqualityComparer<float>.Default.GetHashCode(_GekisouLaneViewScale);
			return EqualityComparer<GekisouEffectMode>.Default.GetHashCode(GekisouEffectMode) + (hashCode4 + (hashCode3 + (hashCode2 + hashCode * -1521134295) * -1521134295) * -1521134295) * -1521134295;
		}

		[CompilerGenerated]
		public virtual bool Equals(LiveGekisouViewSettings? other)
		{
			if ((object)this != other)
			{
				if (other is not null)
				{
					if (!(EqualityContract == other.EqualityContract))
					{
						return false;
					}
					if (!EqualityComparer<bool>.Default.Equals(y: other.IsGekisouDisplayPositionChanged, x: IsGekisouDisplayPositionChanged))
					{
						return false;
					}
					if (!EqualityComparer<bool>.Default.Equals(y: other.IsGekisouSmallDisplay, x: IsGekisouSmallDisplay))
					{
						return false;
					}
					if (EqualityComparer<float>.Default.Equals(x: _GekisouLaneViewScale, y: other._GekisouLaneViewScale))
					{
						return EqualityComparer<GekisouEffectMode>.Default.Equals(y: other.GekisouEffectMode, x: GekisouEffectMode);
					}
					return false;
				}
				return false;
			}
			return true;
		}
	}
}
