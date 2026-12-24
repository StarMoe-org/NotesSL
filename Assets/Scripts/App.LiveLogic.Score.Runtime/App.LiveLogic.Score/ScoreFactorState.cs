using System;
using UnityEngine;

namespace App.LiveLogic.Score
{
	[Serializable]
	public struct ScoreFactorState
	{
		[SerializeField]
		public int BandTotalPower;

		[SerializeField]
		public float ComboScoreUpFactor;

		[SerializeField]
		public float NoteScoreUpFactor;

		[SerializeField]
		public float JustJudgementFactor;

		[SerializeField]
		public float PerfectJudgementFactor;

		[SerializeField]
		public float GreatJudgementFactor;

		[SerializeField]
		public float GoodJudgementFactor;

		[SerializeField]
		public int AddedLuckBonus;

		[SerializeField]
		public int GekisouRankBonusScore;

		public void UndoDiff(in FrameFactorDiff diff)
		{
			float comboScoreUpFactor = ComboScoreUpFactor;
			float noteScoreUpFactor = NoteScoreUpFactor;
			float justJudgementFactor = JustJudgementFactor;
			float perfectJudgementFactor = PerfectJudgementFactor;
			float comboScoreUp = diff.ComboScoreUp;
			float noteScoreUp = diff.NoteScoreUp;
			float justJudgement = diff.JustJudgement;
			float perfectJudgement = diff.PerfectJudgement;
			int bandTotalPower = BandTotalPower;
			int bandTotalPower2 = diff.BandTotalPower;
			int luckBonus = diff.LuckBonus;
			int addedLuckBonus = AddedLuckBonus;
			BandTotalPower = bandTotalPower - bandTotalPower2;
			ComboScoreUpFactor = comboScoreUpFactor - comboScoreUp;
			NoteScoreUpFactor = noteScoreUpFactor - noteScoreUp;
			JustJudgementFactor = justJudgementFactor - justJudgement;
			PerfectJudgementFactor = perfectJudgementFactor - perfectJudgement;
			float greatJudgementFactor = GreatJudgementFactor;
			float goodJudgementFactor = GoodJudgementFactor;
			float greatJudgement = diff.GreatJudgement;
			float goodJudgement = diff.GoodJudgement;
			AddedLuckBonus = addedLuckBonus - luckBonus;
			GreatJudgementFactor = greatJudgementFactor - greatJudgement;
			GoodJudgementFactor = goodJudgementFactor - goodJudgement;
		}
	}
}
