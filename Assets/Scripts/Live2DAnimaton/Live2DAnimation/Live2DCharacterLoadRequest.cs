using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Live2DAnimation
{
	public record Live2DCharacterLoadRequest
	{
		public string AssetName { get; }

		public Live2DMaterialType MaterialType { get; }

		public Live2DCharacterLoadRequest(string AssetName, Live2DMaterialType MaterialType)
		{
			this.AssetName = AssetName;
			this.MaterialType = MaterialType;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = stringBuilder.Append("Live2DCharacterLoadRequest");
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
			StringBuilder stringBuilder = builder.Append("AssetName = ");
			StringBuilder stringBuilder2 = builder.Append((object)AssetName);
			StringBuilder stringBuilder3 = builder.Append(", MaterialType = ");
			StringBuilder stringBuilder4 = builder.Append(MaterialType.ToString());
			return true;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			int hashCode = EqualityComparer<Type>.Default.GetHashCode(EqualityContract);
			int hashCode2 = EqualityComparer<string>.Default.GetHashCode(AssetName);
			return EqualityComparer<Live2DMaterialType>.Default.GetHashCode(MaterialType) + (hashCode2 + hashCode * -1521134295) * -1521134295;
		}

		[CompilerGenerated]
		public virtual bool Equals(Live2DCharacterLoadRequest? other)
		{
			if ((object)this != other)
			{
				if (other is not null)
				{
					if (!(EqualityContract == other.EqualityContract))
					{
						return false;
					}
					if (EqualityComparer<string>.Default.Equals(y: other.AssetName, x: AssetName))
					{
						return EqualityComparer<Live2DMaterialType>.Default.Equals(y: other.MaterialType, x: MaterialType);
					}
					return false;
				}
				return false;
			}
			return true;
		}
	}
}
