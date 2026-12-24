using System.Collections.Generic;

namespace FTLiveSimulator
{
	public sealed class SsNote
	{
		public SsNoteType Type;

		public int T;

		public float Pos;

		public bool PosAuto;

		public float Size = 6f;

		public bool Crit;

		public SsFlickDir Dir;

		public SsEase EaseL;

		public SsEase EaseR;

		public bool Visible = true;

		public SsFadeType Alpha;

		public List<SsNote> Node;
	}
}
