using System;
using FTLiveSimulator;

namespace App.LiveBase
{
	public interface INoteJudgementConvertHandle
	{
		int RegisterConvertJudgementFunc(Func<int, INoteSimulateJudgementResult, NoteSimulateJudgement> onJudgementFunc, bool insertAtHead, bool isGekisouSkill = false);

		void UnregisterConvertJudgementFunc(int funcId);
	}
}
