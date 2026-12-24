using System;
using System.Collections.Generic;
using FTLiveSimulator;
using UnityEngine;

namespace App.LiveLogic
{
	[Serializable]
	public class LiveAssistLevelAdjuster
	{
		public interface IResult
		{
			int AssistLevel { get; }

			int AssistPoint { get; }

			int PerfectContinueCount { get; }
		}

		private class Result : IResult
		{
			public int AssistLevel { get; set; }

			public int AssistPoint { get; set; }

			public int PerfectContinueCount { get; set; }
		}

		[SerializeField]
		private int _assistLevel;

		[SerializeField]
		private int _assistPoint;

		[SerializeField]
		private int _perfectContinueCount;

		private readonly int _assistGaugeMax;

		private readonly int _assistLevelMax;

		private readonly int _assistLevelDownCount;

		private readonly IReadOnlyDictionary<NoteSimulateJudgement, int> _assistPointDictionary;

		private readonly bool _isFixAssistLevel;

		private readonly int _fixedAssistLevel;

		private readonly Result _result;

		public void OverrideState(int assistLevel, int assistPoint)
		{
			_assistLevel = assistLevel;
			_assistPoint = assistPoint;
			_perfectContinueCount = 0;
		}

		public IResult Update(IReadOnlyLiveExecutorFrameResult frameResult)
		{
			int num;
			Result result;
			int assistPoint;
			int num2;
			if (_isFixAssistLevel)
			{
				num = _fixedAssistLevel;
				result = _result;
				_assistPoint = 0;
				_perfectContinueCount = 0;
				_assistLevel = num;
				assistPoint = 0;
				num2 = 0;
			}
			else
			{
				num2 = _perfectContinueCount;
				int assistLevel = _assistLevel;
				int num3 = _assistPoint;
				ReadOnlySpan<int> currentFrameJudgementNoteIdList = frameResult.GetCurrentFrameJudgementNoteIdList();
				if (currentFrameJudgementNoteIdList.Length < 1)
				{
					num = assistLevel;
				}
				else
				{
					long num4 = 0L;
					num = assistLevel;
					while (true)
					{
						INoteSimulateResult noteState = frameResult.GetNoteState(currentFrameJudgementNoteIdList[(int)num4]);
						NoteSimulateJudgement judgement = noteState.JudgementResult.Judgement;
						if ((uint)(judgement + -5) <= 4294967291u)
						{
							if ((uint)(judgement + -7) >= 4294967294u)
							{
								NoteOperateType noteOperateType = noteState.GetNoteOperateType();
								if (noteOperateType > NoteOperateType.SlideConnectionTrace)
								{
									if (noteOperateType != NoteOperateType.Combo && (((uint)noteOperateType >> 1) & 0x3FFFFFFF) << 1 != 104)
									{
										goto IL_0261;
									}
								}
								else if (noteOperateType != NoteOperateType.SlideConnection && (uint)noteOperateType >> 2 << 2 != 60)
								{
									goto IL_0261;
								}
							}
						}
						else
						{
							int num5 = _assistPointDictionary[judgement];
							num2 = 0;
							num3 = num5 + num3;
						}
						IL_034c:
						if (num4 + 1L == (uint)currentFrameJudgementNoteIdList.Length)
						{
							break;
						}
						num4++;
						continue;
						IL_0261:
						if (_assistLevelDownCount > num2 + 1)
						{
							num2++;
						}
						else
						{
							int assistLevelMax = _assistLevelMax;
							num = ((num + -1 >= 0) ? ((num + -1 >= assistLevelMax) ? assistLevelMax : (num + -1)) : 0);
							num2 = 0;
						}
						goto IL_034c;
					}
				}
				int num20;
				if (num3 >= 1)
				{
					int assistGaugeMax = _assistGaugeMax;
					int assistLevelMax2 = _assistLevelMax;
					int num6 = num3;
					int num7 = assistGaugeMax;
					int num8 = num6;
					int num9;
					if (num7 switch
					{
						0 => 0, 
						-1 => -num8, 
						_ => num8 / num7, 
					} + num < 0)
					{
						num9 = 0;
					}
					else
					{
						int num10 = num3;
						int num11 = assistGaugeMax;
						int num12 = num10;
						if (num11 switch
						{
							0 => 0, 
							-1 => -num12, 
							_ => num12 / num11, 
						} + num < assistLevelMax2)
						{
							int num13 = num3;
							int num14 = assistGaugeMax;
							int num15 = num13;
							num9 = num14 switch
							{
								0 => 0, 
								-1 => -num15, 
								_ => num15 / num14, 
							} + num;
						}
						else
						{
							num9 = assistLevelMax2;
						}
					}
					int num16 = num3;
					int num17 = num3;
					int num18 = assistGaugeMax;
					int num19 = num17;
					num20 = num16 - num18 switch
					{
						0 => 0, 
						-1 => -num19, 
						_ => num19 / num18, 
					} * assistGaugeMax;
					num = num9;
				}
				else
				{
					num20 = 0;
				}
				result = _result;
				_perfectContinueCount = num2;
				_assistLevel = num;
				_assistPoint = ((num == assistLevel) ? num20 : 0);
				assistPoint = ((num == assistLevel) ? num20 : 0);
			}
			result.AssistLevel = num;
			result.AssistPoint = assistPoint;
			result.PerfectContinueCount = num2;
			return result;
		}
	}
}
