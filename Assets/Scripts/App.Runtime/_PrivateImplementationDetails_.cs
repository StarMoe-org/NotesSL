using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

[CompilerGenerated]
internal sealed class _003CPrivateImplementationDetails_003E
{
	internal static uint ComputeStringHash(string s)
	{
		if (s != null)
		{
			if (s.Length < 1)
			{
				return 2166136261u;
			}
			int num = 0;
			int num2 = -2128831035;
			char c;
			while (true)
			{
				c = s[num];
				if (num + 1 >= s.Length)
				{
					break;
				}
				num++;
				num2 = (num2 ^ c) * 16777619;
			}
			return (uint)((num2 ^ c) * 16777619);
		}
		return 0u;
	}
}
