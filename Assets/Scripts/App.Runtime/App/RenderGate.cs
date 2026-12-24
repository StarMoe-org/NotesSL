using System;

namespace App
{
	public struct RenderGate
	{
		[Flags]
		public enum BlockReason
		{
			None = 0,
			Inactive = 1,
			Presentation = 2,
			FrameThrottle = 4,
			OffScreen = 8
		}

		internal BlockReason _blocked;

		public BlockReason BlockedBy
		{
			get
			{
				RenderGate renderGate = this;
				return renderGate._blocked;
			}
		}

		public bool IsBlocked(BlockReason reasons)
		{
			RenderGate renderGate = this;
			return (renderGate._blocked & reasons) != 0;
		}
	}
}
