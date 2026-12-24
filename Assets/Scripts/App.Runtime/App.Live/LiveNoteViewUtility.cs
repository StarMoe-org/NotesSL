using App.Local;
using FTLiveSimulator;
using Fwk.Generic;

namespace App.Live
{
	public static class LiveNoteViewUtility
	{
		public static int LastDrawOrderRank => LiveOrderInLayerUtility.GetOrderInLayer(LiveOrderInLayer.LiveNoteEnd) - LiveOrderInLayerUtility.GetOrderInLayer(LiveOrderInLayer.LiveNoteStart);

		public static bool IsEnableViewNoteViewType(LiveNoteViewType liveNoteViewType)
		{
			if (liveNoteViewType > LiveNoteViewType.Tap)
			{
				if ((uint)(liveNoteViewType + -20) >= 31u || ((1074797795u >> (int)(liveNoteViewType + -20)) & 1) == 0)
				{
					goto IL_00c7;
				}
			}
			else
			{
				if ((uint)liveNoteViewType < 2u)
				{
					return false;
				}
				if (liveNoteViewType != LiveNoteViewType.Tap)
				{
					goto IL_00c7;
				}
			}
			return true;
			IL_00c7:
			Debug.LogError($"未定義なので表示を定義してください {liveNoteViewType}");
			return false;
		}

		public static LiveNoteViewType ConvertToLiveNoteViewType(INote note)
		{
			NoteOperateType noteOperateType = note.NoteOperateType;
			if (noteOperateType > NoteOperateType.SlideEndFlick)
			{
				if ((uint)noteOperateType <= 80u)
				{
					if ((((uint)noteOperateType >> 2) & 0x1F) << 2 == 60)
					{
						return LiveNoteViewType.Trace;
					}
					if (noteOperateType != NoteOperateType.HiddenSlideBegin)
					{
						return LiveNoteViewType.Undefined;
					}
					return LiveNoteViewType.Guide;
				}
				if (noteOperateType > NoteOperateType.GuideEnd)
				{
					bool isShowComboNote;
					int num;
					if (noteOperateType <= NoteOperateType.Combo)
					{
						if ((uint)(noteOperateType + -104) < 2u)
						{
							return LiveNoteViewType.Trace;
						}
						if (noteOperateType != NoteOperateType.Combo)
						{
							return LiveNoteViewType.Undefined;
						}
						isShowComboNote = SingletonBase<LocalData>.Instance.Cache.IsShowComboNote;
						num = 25;
					}
					else
					{
						switch (noteOperateType)
						{
						default:
							return LiveNoteViewType.Undefined;
						case NoteOperateType.Hidden:
							return LiveNoteViewType.None;
						case NoteOperateType.ComboSkip:
							break;
						}
						isShowComboNote = SingletonBase<LocalData>.Instance.Cache.IsShowComboNote;
						num = 26;
					}
					return (!isShowComboNote) ? LiveNoteViewType.None : ((LiveNoteViewType)num);
				}
				if (noteOperateType <= NoteOperateType.GuideBegin)
				{
					return noteOperateType switch
					{
						NoteOperateType.HiddenSlideEnd => LiveNoteViewType.Guide, 
						NoteOperateType.GuideBegin => LiveNoteViewType.Guide, 
						_ => LiveNoteViewType.Undefined, 
					};
				}
				switch (noteOperateType)
				{
				case NoteOperateType.GuideEnd:
					return LiveNoteViewType.Guide;
				case NoteOperateType.GuideBeginNormal:
					return LiveNoteViewType.Tap;
				default:
					return LiveNoteViewType.Undefined;
				case NoteOperateType.GuideBeginFlick:
					break;
				}
			}
			else
			{
				if (noteOperateType <= NoteOperateType.Normal)
				{
					bool flag = noteOperateType != NoteOperateType.None;
					int num = ((noteOperateType == NoteOperateType.Normal) ? 10 : 0);
					return (!flag) ? LiveNoteViewType.None : ((LiveNoteViewType)num);
				}
				if ((uint)(noteOperateType + -20) < 3u)
				{
					return (noteOperateType + -20 == NoteOperateType.None) ? LiveNoteViewType.Slide : ((noteOperateType + -20 != NoteOperateType.Normal) ? LiveNoteViewType.SlideEnd : LiveNoteViewType.Connection);
				}
				if ((uint)noteOperateType < 40u)
				{
					return LiveNoteViewType.Undefined;
				}
			}
			return FlickNoteConvertToLiveNoteViewType(note);
		}

		public static (float lanePoint, float width) ClampLaneAndWidth(float lanePoint, float width, float laneMinPointX, float laneMaxPointX)
		{
			float num = width * 0.5f;
			float num2 = num + lanePoint;
			float num3 = num2 - laneMaxPointX;
			float num4 = lanePoint - num;
			float num5 = laneMinPointX - num4;
			(float, float) result = default;
			result = (((!(num4 < laneMinPointX)) ? -0f : (num5 * 0.5f)) + lanePoint - ((!(num2 > laneMaxPointX)) ? 0f : (num3 * 0.5f)), width - ((!(num4 < laneMinPointX)) ? 0f : num5) - ((!(num2 > laneMaxPointX)) ? 0f : num3));
			return result;
		}

		public static int GetSortingOrderFromDrawOrderRank(int rank)
		{
			int orderInLayer = LiveOrderInLayerUtility.GetOrderInLayer(LiveOrderInLayer.LiveNoteStart);
			int orderInLayer2 = LiveOrderInLayerUtility.GetOrderInLayer(LiveOrderInLayer.LiveNoteEnd);
			return (orderInLayer <= orderInLayer2 - rank) ? (orderInLayer2 - rank) : orderInLayer;
		}

		public static int CompareDrawOrder(int leftTimeMs, float leftLaneCenter, int rightTimeMs, float rightLaneCenter)
		{
			int num = ((int)leftTimeMs).CompareTo(rightTimeMs);
			if (num == 0)
			{
				num = ((float)rightLaneCenter).CompareTo(leftLaneCenter);
			}
			return num;
		}

		private static LiveNoteViewType FlickNoteConvertToLiveNoteViewType(INote note)
		{
			return note.Direction switch
			{
				NoteDirection.Right => LiveNoteViewType.FlickRight, 
				NoteDirection.Left => LiveNoteViewType.FlickLeft, 
				_ => LiveNoteViewType.Flick, 
			};
		}
	}
}
