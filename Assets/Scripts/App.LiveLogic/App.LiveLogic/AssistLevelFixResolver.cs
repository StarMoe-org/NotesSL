using App.LiveBase;

namespace App.LiveLogic
{
	public static class AssistLevelFixResolver
	{
		public readonly struct Result
		{
			public bool IsFixAssistLevel { get; }

			public int FixedAssistLevel { get; }

			public int InitAssistLevel { get; }

			public int InitAssistPoint { get; }

			public bool IsFixedMaxByOption { get; }

			public bool ShouldSaveAssistProgress => !IsFixedMaxByOption;

			public Result(bool isFixAssistLevel, int fixedAssistLevel, int initAssistLevel, int initAssistPoint, bool isFixedMaxByOption)
			{
				IsFixAssistLevel = isFixAssistLevel;
				FixedAssistLevel = fixedAssistLevel;
				InitAssistLevel = initAssistLevel;
				InitAssistPoint = initAssistPoint;
				IsFixedMaxByOption = isFixedMaxByOption;
			}
		}

		public static Result Resolve(bool isEnableAssistLive, AssistLevelMode assistLevelMode, bool isDebugFixAssistLevel, int debugFixedAssistLevel, int assistLevelMax, int savedAssistLevel, int savedAssistPoint)
		{
			if (assistLevelMode == AssistLevelMode.FixedMax && isEnableAssistLive && !isDebugFixAssistLevel)
			{
				return new Result(isFixAssistLevel: true, assistLevelMax, assistLevelMax, 0, isFixedMaxByOption: true);
			}
			return new Result(isDebugFixAssistLevel, debugFixedAssistLevel, (!isDebugFixAssistLevel) ? savedAssistLevel : debugFixedAssistLevel, savedAssistPoint, isFixedMaxByOption: false);
		}
	}
}
