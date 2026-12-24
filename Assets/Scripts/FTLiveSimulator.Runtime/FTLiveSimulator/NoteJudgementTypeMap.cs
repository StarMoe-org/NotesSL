using System;

namespace FTLiveSimulator
{
	public static class NoteJudgementTypeMap
	{
		public static NoteJudgementType ConvertJudgementType(NoteOperateType operateType, bool isCritical = false)
		{
			if (operateType > NoteOperateType.SlideEndFlick)
			{
				if ((uint)operateType > 80u)
				{
					if (operateType <= NoteOperateType.GuideEnd)
					{
						if (operateType <= NoteOperateType.GuideBeginNormal)
						{
							if ((uint)(operateType + -100) < 2u)
							{
								return NoteJudgementType.Normal;
							}
							if (operateType == NoteOperateType.HiddenSlideEnd)
							{
								return NoteJudgementType.Normal;
							}
						}
						else
						{
							if (operateType == NoteOperateType.GuideBeginFlick)
							{
								return NoteJudgementType.Flick;
							}
							if (operateType == NoteOperateType.GuideEnd)
							{
								return NoteJudgementType.Normal;
							}
						}
					}
					else if (operateType <= NoteOperateType.Combo)
					{
						if (operateType == NoteOperateType.GuideBeginTrace || operateType == NoteOperateType.GuideEndTrace || operateType == NoteOperateType.Combo)
						{
							return NoteJudgementType.Trace;
						}
					}
					else if ((uint)(operateType + -121) < 2u)
					{
						return NoteJudgementType.Normal;
					}
				}
				else if (operateType <= NoteOperateType.SlideEndTrace)
				{
					if ((uint)(operateType + -60) < 2u)
					{
						return NoteJudgementType.Trace;
					}
					if (operateType == NoteOperateType.SlideEndTrace)
					{
						return NoteJudgementType.SlideEndTrace;
					}
				}
				else
				{
					if (operateType == NoteOperateType.HiddenSlideBegin)
					{
						return NoteJudgementType.Normal;
					}
					if (operateType == NoteOperateType.SlideConnectionTrace)
					{
						return NoteJudgementType.Trace;
					}
				}
				throw new ArgumentOutOfRangeException("operateType", operateType, null);
			}
			if (operateType > NoteOperateType.Normal)
			{
				if (operateType == NoteOperateType.SlideBegin)
				{
					return (!isCritical) ? NoteJudgementType.SlideBegin : NoteJudgementType.SlideBeginEasy;
				}
				if (operateType != NoteOperateType.SlideConnection)
				{
					if (operateType == NoteOperateType.SlideEnd)
					{
						return NoteJudgementType.SlideEnd;
					}
					if ((uint)(operateType + -40) >= 3u)
					{
						throw new ArgumentOutOfRangeException("operateType", operateType, null);
					}
					return NoteJudgementType.Flick;
				}
			}
			else if (operateType != NoteOperateType.None)
			{
				if (operateType != NoteOperateType.Normal)
				{
					throw new ArgumentOutOfRangeException("operateType", operateType, null);
				}
				return (!isCritical) ? NoteJudgementType.Normal : NoteJudgementType.EasyNormal;
			}
			return (NoteJudgementType)operateType;
		}
	}
}
