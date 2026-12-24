using System.Collections.Generic;

namespace FTLiveSimulator
{
	public sealed class SsEvents
	{
		public List<SsBpm> Bpm = new List<SsBpm>();

		public List<SsSig> Sig = new List<SsSig>();

		public List<int> Skill = new List<int>();

		public List<int[]> Fever = new List<int[]>();

		public List<SsCall> Call = new List<SsCall>();
	}
}
