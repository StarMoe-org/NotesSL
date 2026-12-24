namespace App.LiveBase
{
	public interface IGekisouComboProtectHandle
	{
		int EnableComboProtect(int timeMs);

		int EnableComboProtect(int timeMs, int effectLimitCount)
		{
			return EnableComboProtect(timeMs);
		}

		int EnableComboProtect(int timeMs, int effectLimitCount, byte targetJudgementMask)
		{
			return EnableComboProtect(timeMs, effectLimitCount);
		}

		void DisableComboProtect(int timeMs, int id);

		bool IsComboProtectActive(int id)
		{
			return true;
		}

		int GetLastConsumedTimeMs(int id)
		{
			return -1;
		}
	}
}
