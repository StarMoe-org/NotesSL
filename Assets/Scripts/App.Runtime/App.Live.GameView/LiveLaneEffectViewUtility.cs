using App.LiveBase;
using App.LiveLogic.Gekisou;
using FTLiveSimulator;

namespace App.Live.GameView
{
	public static class LiveLaneEffectViewUtility
	{
		public static LiveLaneEffectViewType ConvertToLiveNoteEffectViewType(INoteSimulateResult noteResult, ILiveNoteParameter noteParameter, IGekisouNoteParameter gekisouNoteParameter, bool isJudgementGekisou, bool isJustCountGekisou)
		{
			INote note = noteResult.Note;
			NoteOperateType noteOperateType = note.NoteOperateType;
			bool flag;
			int num;
			if (noteOperateType > NoteOperateType.SlideEndFlick)
			{
				if ((uint)noteOperateType > 80u)
				{
					if ((uint)(noteOperateType + -82) <= 23u)
					{
						if ((((1 << (int)(noteOperateType + -82)) & 1) | (int)((((uint)(1 << (int)(noteOperateType + -82)) >> 18) & 1) << 18) | (int)((((uint)(1 << (int)(noteOperateType + -82)) >> 21) & 7) << 21)) != 0)
						{
							return LiveLaneEffectViewType.None;
						}
						if (noteOperateType + -82 == (NoteOperateType)19)
						{
							goto IL_03aa;
						}
						if (noteOperateType + -82 == NoteOperateType.SlideBegin)
						{
							goto IL_02ec;
						}
					}
					if ((uint)(noteOperateType + -123) >= 4294967293u)
					{
						return LiveLaneEffectViewType.None;
					}
				}
				else
				{
					if (noteOperateType == NoteOperateType.HiddenSlideBegin)
					{
						return LiveLaneEffectViewType.None;
					}
					if ((((uint)noteOperateType >> 2) & 0x1F) << 2 == 60)
					{
						return LiveLaneEffectViewType.None;
					}
				}
			}
			else
			{
				if (noteOperateType > NoteOperateType.Normal)
				{
					if (noteOperateType != NoteOperateType.SlideBegin)
					{
						if (noteOperateType == NoteOperateType.SlideConnection)
						{
							return LiveLaneEffectViewType.None;
						}
						if (noteOperateType != NoteOperateType.SlideEnd)
						{
							if ((uint)noteOperateType < 40u)
							{
								goto IL_041c;
							}
							goto IL_02ec;
						}
					}
					flag = CheckGekisou(noteResult, noteParameter, gekisouNoteParameter, isJudgementGekisou, isJustCountGekisou);
					num = 20;
					return (!flag) ? ((LiveLaneEffectViewType)num) : LiveLaneEffectViewType.Gekisou;
				}
				if (noteOperateType == NoteOperateType.None)
				{
					return LiveLaneEffectViewType.None;
				}
				if (noteOperateType == NoteOperateType.Normal)
				{
					goto IL_03aa;
				}
			}
			goto IL_041c;
			IL_03aa:
			flag = CheckGekisou(noteResult, noteParameter, gekisouNoteParameter, isJudgementGekisou, isJustCountGekisou);
			num = 10;
			return (!flag) ? ((LiveLaneEffectViewType)num) : LiveLaneEffectViewType.Gekisou;
			IL_02ec:
			if (CheckGekisou(noteResult, noteParameter, gekisouNoteParameter, isJudgementGekisou, isJustCountGekisou))
			{
				return LiveLaneEffectViewType.Gekisou;
			}
			return FlickLaneConvertToLiveNoteEffectViewType(note);
			IL_041c:
			Debug.LogError($"未定義なので表示を定義してください {note.NoteOperateType}");
			return LiveLaneEffectViewType.Undefined;
		}

		private static LiveLaneEffectViewType FlickLaneConvertToLiveNoteEffectViewType(INote note)
		{
			return note.Direction switch
			{
				NoteDirection.Right => LiveLaneEffectViewType.FlickRight, 
				NoteDirection.Left => LiveLaneEffectViewType.FlickLeft, 
				_ => LiveLaneEffectViewType.Flick, 
			};
		}

		private static bool CheckGekisou(INoteSimulateResult noteResult, ILiveNoteParameter noteParameter, IGekisouNoteParameter gekisouNoteParameter, bool isJudgementGekisou, bool isJustCountGekisou)
		{
			if (gekisouNoteParameter != null)
			{
				if (!gekisouNoteParameter.IsGekisou)
				{
					return false;
				}
				if (noteResult.JudgementResult.JudgementDiffTimeMs != 0 || !isJudgementGekisou)
				{
					if (!isJustCountGekisou)
					{
						return false;
					}
					if (noteResult.JudgementResult.Judgement == NoteSimulateJudgement.Just)
					{
						return true;
					}
					return false;
				}
				return true;
			}
			return false;
		}
	}
}
