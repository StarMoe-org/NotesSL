namespace FTLiveSimulator
{
	public static class NoteOperateTypeUtility
	{
		public static bool CanAsyncJudgement(NoteOperateType noteOperateType)
		{
			if (noteOperateType > NoteOperateType.SlideConnectionTrace)
			{
				if ((uint)(noteOperateType + -104) < 17u)
				{
					return ((65539u >> (int)(noteOperateType + -104)) & 1) != 0;
				}
			}
			else
			{
				switch (noteOperateType)
				{
				case NoteOperateType.SlideConnection:
					return true;
				case NoteOperateType.SlideEnd:
					return true;
				}
				if ((uint)noteOperateType >> 2 << 2 == 60)
				{
					return true;
				}
			}
			return false;
		}

		public static bool IsFlickType(NoteOperateType noteOperateType)
		{
			return (byte)(sbyte)((byte)((((uint)(noteOperateType + -40) < 63u) ? 1 : 0) & 1) & (byte)((4611686018427387911uL >> (int)(noteOperateType + -40)) & 0xFFL)) != 0;
		}

		public static bool IsJudgementNote(NoteOperateType operateType)
		{
			if (operateType > NoteOperateType.HiddenSlideEnd)
			{
				if (operateType != NoteOperateType.GuideBegin && operateType != NoteOperateType.GuideEnd)
				{
					if ((uint)(operateType + -121) >= 3u)
					{
						return true;
					}
					return false;
				}
			}
			else if (operateType != NoteOperateType.None && operateType != NoteOperateType.HiddenSlideBegin && operateType != NoteOperateType.HiddenSlideEnd)
			{
				return true;
			}
			return false;
		}
	}
}
