using System;
using System.IO;

namespace Fwk.Utility
{
	public static class LongPathUtility
	{
		public static string ToExtendedPathIfNeeded(string path)
		{
			if (string.IsNullOrEmpty(path))
			{
				return path;
			}
			if (Path.DirectorySeparatorChar != '\\')
			{
				return path;
			}
			if (path.StartsWith("\\\\", StringComparison.Ordinal))
			{
				return path;
			}
			string fullPath = Path.GetFullPath(path);
			if (fullPath.Length < 260)
			{
				return fullPath;
			}
			return "\\\\?\\" + fullPath;
		}
	}
}
