using System;
using System.Collections.Generic;
using App.LiveBase;
using App.LiveLogic.Gekisou;
using App.Network;
using FTLiveSimulator;

namespace App.LiveLogic.Skill
{
	public interface IReadOnlySkillInput
	{
		int TimeMs { get; }

		IReadOnlyGekisouFrameResult GekisouFrameResult { get; }

		bool PrevFrameGekisouRankConfirmed { get; }

		int PrevFrameConfirmedMyGekisouRank { get; }

		int PrevFrameLuckLotTimeMs { get; }

		bool IsLiveFinished { get; }

		int MusicLengthMs { get; }

		ReadOnlySpan<SkillExecuteEvent> GetCurrentFrameExecuteLiveSkillEventList();

		ReadOnlySpan<ChanceNoteLotResult> GetPrevFrameLuckLotResultList();
	}
}
