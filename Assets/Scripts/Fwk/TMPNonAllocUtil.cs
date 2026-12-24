using TMPro;
using UnityEngine;

public static class TMPNonAllocUtil
{
	private static char[] s_chars = new char[20];

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void ReloadDomain()
	{
		s_chars = new char[20];
	}

	public static void SetCharNonAlloc(this TMP_Text text, int number, string unit = null)
	{
		int num = number.ToCharsNonAlloc(s_chars);
		if (!string.IsNullOrEmpty(unit))
		{
			s_chars[num] = unit[0];
			num++;
		}
		text.SetCharArray(s_chars, 0, num);
	}
}
