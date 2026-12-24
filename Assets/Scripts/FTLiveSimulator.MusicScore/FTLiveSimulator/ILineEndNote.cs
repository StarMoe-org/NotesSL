using System;
using System.Collections.Generic;

namespace FTLiveSimulator
{
	public interface ILineEndNote : INote, IEquatable<INote>
	{
		new IReadOnlyList<int> LineIdList { get; }
	}
}
