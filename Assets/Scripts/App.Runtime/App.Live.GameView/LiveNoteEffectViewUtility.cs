using App.LiveBase;
using App.LiveLogic.Gekisou;
using FTLiveSimulator;

namespace App.Live.GameView
{
	public class LiveNoteEffectViewUtility
	{
		public static LiveNoteEffectViewType ConvertToLiveNoteEffectViewType(INoteSimulateResult noteResult, ILiveNoteParameter noteParameter, IGekisouNoteParameter gekisouNoteParameter, bool isLuckGekisou, bool isJustCountGekisou)
		{
			INote note = noteResult.Note;
			NoteOperateType noteOperateType = note.NoteOperateType;
			if (noteOperateType > NoteOperateType.SlideEndFlick)
			{
				if ((uint)noteOperateType > 80u)
				{
					if (noteOperateType <= NoteOperateType.GuideBeginNormal)
					{
						if (noteOperateType == NoteOperateType.HiddenSlideEnd)
						{
							return LiveNoteEffectViewType.None;
						}
						if (noteOperateType == NoteOperateType.GuideBegin)
						{
							return LiveNoteEffectViewType.None;
						}
						if (noteOperateType == NoteOperateType.GuideBeginNormal)
						{
							goto IL_0332;
						}
					}
					else
					{
						if ((uint)(noteOperateType + -104) < 2u)
						{
							return LiveNoteEffectViewType.SlideConnect;
						}
						switch (noteOperateType)
						{
						case NoteOperateType.GuideBeginFlick:
							return FlickNoteConvertToLiveNoteEffectViewType(note);
						case NoteOperateType.GuideEnd:
							return LiveNoteEffectViewType.None;
						}
					}
					if ((uint)(noteOperateType + -123) >= 4294967293u)
					{
						return LiveNoteEffectViewType.None;
					}
				}
				else
				{
					if ((((uint)noteOperateType >> 2) & 0x1F) << 2 == 60)
					{
						return LiveNoteEffectViewType.SlideConnect;
					}
					if (noteOperateType == NoteOperateType.HiddenSlideBegin)
					{
						return LiveNoteEffectViewType.None;
					}
				}
			}
			else if (noteOperateType > NoteOperateType.Normal)
			{
				if ((uint)(noteOperateType + -20) < 3u)
				{
					return (noteOperateType + -20 == NoteOperateType.None) ? LiveNoteEffectViewType.Slide : ((noteOperateType + -20 != NoteOperateType.Normal) ? LiveNoteEffectViewType.Slide : LiveNoteEffectViewType.SlideConnect);
				}
				if ((uint)noteOperateType >= 40u)
				{
					return FlickNoteConvertToLiveNoteEffectViewType(note);
				}
			}
			else
			{
				if (noteOperateType == NoteOperateType.None)
				{
					return LiveNoteEffectViewType.None;
				}
				if (noteOperateType == NoteOperateType.Normal)
				{
					goto IL_0332;
				}
			}
			Debug.LogError($"未定義なので表示を定義してください {note.NoteOperateType}");
			return LiveNoteEffectViewType.Undefined;
			IL_0332:
			return (!CheckGekisou(noteResult, noteParameter, gekisouNoteParameter, isLuckGekisou, isJustCountGekisou)) ? LiveNoteEffectViewType.Normal : LiveNoteEffectViewType.Performance;
		}

		private static LiveNoteEffectViewType FlickNoteConvertToLiveNoteEffectViewType(INote note)
		{
			return note.Direction switch
			{
				NoteDirection.Right => LiveNoteEffectViewType.FlickRight, 
				NoteDirection.Left => LiveNoteEffectViewType.FlickLeft, 
				_ => LiveNoteEffectViewType.Flick, 
			};
		}

		private static bool CheckGekisou(INoteSimulateResult noteResult, ILiveNoteParameter noteParameter, IGekisouNoteParameter gekisouNoteParameter, bool isLuckGekisou, bool isJustCountGekisou)
		{
			if (gekisouNoteParameter != null)
			{
				if (!gekisouNoteParameter.IsGekisou)
				{
					return false;
				}
				if (noteResult.JudgementResult.JudgementDiffTimeMs != 0 || !isLuckGekisou)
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
