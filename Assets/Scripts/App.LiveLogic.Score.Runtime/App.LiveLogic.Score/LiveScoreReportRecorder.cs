using System;
using System.Collections.Generic;
using FTLiveSimulator;

namespace App.LiveLogic.Score
{
	public class LiveScoreReportRecorder
	{
		private int _checkpointJudgedNoteCount;

		private int _nextCheckpointNoteCount = 64;

		private readonly List<int> _scoreCheckpoints = new List<int>(32);

		private int _touchBeganCount;

		private int _touchEndedCount;

		private int _flickCount;

		private int _autoJudgedNoteCount;

		private bool _isAutoJudgementFrame;

		public void CountInput(ILiveSimulateInput input)
		{
			_isAutoJudgementFrame = input.AutoInput != null && input.AutoInput.IsAutoJudgement;
			if (_isAutoJudgementFrame)
			{
				return;
			}
			LiveSimulateInputUnit[] inputStateArray = input.InputStateArray;
			int num = inputStateArray.Length;
			if (num >= 1)
			{
				int num2 = 0;
				long num3 = 0L;
				while (true)
				{
					if (num == num2)
					{
						throw new IndexOutOfRangeException();
					}
					switch (inputStateArray[(nint)num3].InputState)
					{
					case InputState.PressEnter:
						_touchBeganCount++;
						break;
					case InputState.PressExit:
						_touchEndedCount++;
						break;
					}
					if ((num & ~((int)((uint)num >> 31 << 31) >> 31)) == num2 + 1)
					{
						break;
					}
					num3 = (uint)(num2 + 1);
					num2++;
				}
			}
			LiveSimulateFlickInputUnit[] currentFrameFlickStateArray = input.CurrentFrameFlickStateArray;
			int num4 = currentFrameFlickStateArray.Length;
			if (num4 < 1)
			{
				return;
			}
			int num5 = 0;
			long num6 = 0L;
			while (true)
			{
				if (num4 == num5)
				{
					throw new IndexOutOfRangeException();
				}
				if (currentFrameFlickStateArray[(nint)num6].IsFlickedCurrentFrame)
				{
					_flickCount++;
				}
				if ((num4 & ~((int)((uint)num4 >> 31 << 31) >> 31)) == num5 + 1)
				{
					break;
				}
				num6 = (uint)(num5 + 1);
				num5++;
			}
		}

		public void AddJudgedNoteCount(int judgedNoteCountThisFrame)
		{
			int checkpointJudgedNoteCount = _checkpointJudgedNoteCount;
			bool isAutoJudgementFrame = _isAutoJudgementFrame;
			_checkpointJudgedNoteCount = checkpointJudgedNoteCount + judgedNoteCountThisFrame;
			if (isAutoJudgementFrame)
			{
				_autoJudgedNoteCount += judgedNoteCountThisFrame;
			}
		}

		public void RecordScoreCheckpointsIfReached(int frameFinalScore)
		{
			if (_checkpointJudgedNoteCount >= _nextCheckpointNoteCount)
			{
				int checkpointJudgedNoteCount;
				int nextCheckpointNoteCount;
				do
				{
					_scoreCheckpoints.Add(frameFinalScore);
					checkpointJudgedNoteCount = _checkpointJudgedNoteCount;
					nextCheckpointNoteCount = _nextCheckpointNoteCount;
					_nextCheckpointNoteCount = nextCheckpointNoteCount + 64;
				}
				while (checkpointJudgedNoteCount >= nextCheckpointNoteCount + 64);
			}
		}
	}
}
