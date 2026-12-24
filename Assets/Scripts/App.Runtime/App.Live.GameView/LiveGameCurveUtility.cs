using Cpp2CS;

namespace App.Live.GameView
{
	public static class LiveGameCurveUtility
	{
		public static float ConvertNoteViewProgress(float progress)
		{
			return NativeImports.powf(1.065f, (progress + -1f) * 45f);
		}
	}
}
